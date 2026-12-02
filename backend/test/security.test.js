const test = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs/promises');
const os = require('node:os');
const path = require('node:path');

const { createApp } = require('../src/app');
const { createLocalSessionStore } = require('../src/storage/localSessionStore');
const {
  DEFAULT_PORT,
  DEFAULT_RATE_LIMIT_WINDOW_MS,
  DEFAULT_RATE_LIMIT_MAX,
  DEFAULT_TRUST_PROXY_HOPS,
  resolveRuntimeConfig
} = require('../src/config/runtimeConfig');

const QA_TOKEN = 'qa-token-alpha-9f8e7d6c5b4a3210';

async function withConfiguredServer(appOptions, fn) {
  const tempDir = await fs.mkdtemp(path.join(os.tmpdir(), 'lotba-security-test-'));
  const store = createLocalSessionStore(tempDir);
  const app = createApp({
    sessionStore: store,
    apiToken: QA_TOKEN,
    ...appOptions
  });

  const server = await new Promise((resolve) => {
    const s = app.listen(0, '127.0.0.1', () => resolve(s));
  });

  const { port } = server.address();
  const baseUrl = `http://127.0.0.1:${port}`;

  try {
    await fn({ baseUrl, tempDir, store });
  } finally {
    await new Promise((resolve, reject) => server.close((err) => (err ? reject(err) : resolve())));
    await fs.rm(tempDir, { recursive: true, force: true });
  }
}

function makeMinimalSessionReport(runId = 'run_sec_001', schemaVersion = 20) {
  return {
    metadata: {
      reportVersion: '1.0',
      schemaVersion,
      runId,
      gameVersion: '0.5.1',
      platform: 'Android',
      startedAtUtc: '2026-12-01T14:00:00.0000000Z',
      finishedAtUtc: '2026-12-01T14:00:45.0000000Z',
      route: 'Route_ReservaToPalermo',
      seed: 42,
      routeDistanceMetres: 1800
    },
    summary: {
      ending: 'brake',
      timeSeconds: 42.5,
      distanceMetres: 510,
      peakSpeedKmh: 64.8,
      score: 3200,
      gems: 28,
      collisions: 1
    },
    events: [
      { sequence: 1, type: 'run_started', timeSeconds: 0 },
      { sequence: 2, type: 'run_finished', detail: 'brake', timeSeconds: 42.5 }
    ]
  };
}

test('Bearer auth: rejects missing Authorization header with HTTP 401 before persisting or parsing payload', async () => {
  await withConfiguredServer({}, async ({ baseUrl, tempDir }) => {
    const res = await fetch(`${baseUrl}/api/v1/sessions`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: '{ malformed json should not even be parsed without auth'
    });

    assert.equal(res.status, 401);
    assert.match(res.headers.get('www-authenticate') || '', /^Bearer\b/i);
    assert.deepEqual(await res.json(), { error: 'unauthorized' });

    const files = await fs.readdir(tempDir);
    assert.deepEqual(files, []);
  });
});

test('Bearer auth: rejects wrong token, different-length tokens, and malformed schemes without leaking secrets in logs', async () => {
  const capturedLogs = [];
  const origLog = console.log;
  const origWarn = console.warn;
  const origError = console.error;

  console.log = (...args) => capturedLogs.push(args.join(' '));
  console.warn = (...args) => capturedLogs.push(args.join(' '));
  console.error = (...args) => capturedLogs.push(args.join(' '));

  try {
    await withConfiguredServer({}, async ({ baseUrl, tempDir }) => {
      const sentinelCandidate = 'candidate-secret-should-never-appear-in-logs';
      const invalidHeaders = [
        `Bearer ${sentinelCandidate}`,
        'Bearer x', // much shorter than QA_TOKEN
        `Bearer ${'z'.repeat(512)}`, // much longer than QA_TOKEN
        `Basic ${Buffer.from(`user:${QA_TOKEN}`).toString('base64')}`,
        QA_TOKEN, // missing Bearer scheme
        'Bearer',
        'Bearer   ',
        `Bearer ${QA_TOKEN} extra-segment`
      ];

      for (const authorization of invalidHeaders) {
        const res = await fetch(`${baseUrl}/api/v1/sessions`, {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json',
            Authorization: authorization
          },
          body: JSON.stringify(makeMinimalSessionReport('run_should_not_store'))
        });

        assert.equal(res.status, 401, `Expected 401 for header format: ${authorization.slice(0, 12)}`);
        assert.deepEqual(await res.json(), { error: 'unauthorized' });
      }

      // Case-insensitive "bearer" scheme with exact token succeeds
      const okRes = await fetch(`${baseUrl}/api/v1/sessions`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          Authorization: `bearer ${QA_TOKEN}`
        },
        body: JSON.stringify(makeMinimalSessionReport('run_valid_token_01'))
      });
      assert.equal(okRes.status, 201);
      assert.deepEqual(await okRes.json(), { status: 'created', runId: 'run_valid_token_01' });

      const files = await fs.readdir(tempDir);
      assert.deepEqual(files, ['session_run_valid_token_01.json']);
    });

    const combinedLogs = capturedLogs.join('\n');
    assert.ok(!combinedLogs.includes(QA_TOKEN), 'Expected token must never be logged');
    assert.ok(
      !combinedLogs.includes('candidate-secret-should-never-appear-in-logs'),
      'Provided invalid token must never be logged'
    );
  } finally {
    console.log = origLog;
    console.warn = origWarn;
    console.error = origError;
  }
});

test('Rate limiting: enforces limit with HTTP 429 + Retry-After, keeps /api/health exempt, and prevents X-Forwarded-For spoofing', async () => {
  await withConfiguredServer(
    {
      rateLimitWindowMs: 40_000,
      rateLimitMax: 3,
      trustProxyHops: 1
    },
    async ({ baseUrl }) => {
      // Simulate client A (203.0.113.10) behind Render's single reverse proxy hop,
      // attempting to spoof changing leftmost X-Forwarded-For values on each request.
      for (let i = 1; i <= 3; i++) {
        const res = await fetch(`${baseUrl}/api/v1/sessions`, {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json',
            Authorization: `Bearer ${QA_TOKEN}`,
            'X-Forwarded-For': `198.51.100.${i}, 203.0.113.10`
          },
          body: JSON.stringify(makeMinimalSessionReport(`run_rl_${i}`))
        });
        assert.equal(res.status, 201);
      }

      // 4th request from same proxy-verified client IP (despite forged leftmost IP) -> 429
      const throttled = await fetch(`${baseUrl}/api/v1/sessions`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          Authorization: `Bearer ${QA_TOKEN}`,
          'X-Forwarded-For': '198.51.100.99, 203.0.113.10'
        },
        body: JSON.stringify(makeMinimalSessionReport('run_rl_4'))
      });
      assert.equal(throttled.status, 429);
      const retryAfterHeader = throttled.headers.get('retry-after');
      assert.ok(retryAfterHeader, 'Expected Retry-After header on HTTP 429');
      const retryAfterSeconds = Number(retryAfterHeader);
      assert.ok(
        Number.isInteger(retryAfterSeconds) && retryAfterSeconds >= 1 && retryAfterSeconds <= 40,
        `Expected positive integer Retry-After <= 40, got ${retryAfterHeader}`
      );
      const throttledBody = await throttled.json();
      assert.equal(throttledBody.error, 'rate_limit_exceeded');
      assert.equal(throttledBody.retryAfterSeconds, retryAfterSeconds);

      // GET /api/health remains unauthenticated and unthrottled even for the throttled IP
      const healthRes = await fetch(`${baseUrl}/api/health`, {
        headers: { 'X-Forwarded-For': '203.0.113.10' }
      });
      assert.equal(healthRes.status, 200);
      assert.deepEqual(await healthRes.json(), { status: 'ok' });

      // Client B (203.0.113.11) has an independent bucket and is not blocked by Client A
      const otherClient = await fetch(`${baseUrl}/api/v1/sessions`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          Authorization: `Bearer ${QA_TOKEN}`,
          'X-Forwarded-For': '203.0.113.11'
        },
        body: JSON.stringify(makeMinimalSessionReport('run_other_client_1'))
      });
      assert.equal(otherClient.status, 201);
    }
  );
});

test('Runtime configuration: fails fast in cloud when token or Supabase credentials are missing', () => {
  // Missing TELEMETRY_API_TOKEN in production
  assert.throws(
    () =>
      resolveRuntimeConfig({
        NODE_ENV: 'production',
        SUPABASE_URL: 'https://example.supabase.co',
        SUPABASE_SECRET_KEY: 'dummy_service_role_key_for_unit_test'
      }),
    /TELEMETRY_API_TOKEN/
  );

  // Missing Supabase credentials on Render even if NODE_ENV was omitted
  assert.throws(
    () =>
      resolveRuntimeConfig({
        RENDER: 'true',
        TELEMETRY_API_TOKEN: QA_TOKEN
      }),
    /Supabase configuration/
  );

  // Partial Supabase credentials anywhere
  assert.throws(
    () =>
      resolveRuntimeConfig({
        NODE_ENV: 'development',
        SUPABASE_URL: 'https://example.supabase.co',
        TELEMETRY_API_TOKEN: QA_TOKEN
      }),
    /Incomplete Supabase configuration/
  );

  // ALLOW_UNAUTHENTICATED_LOCAL forbidden in cloud
  assert.throws(
    () =>
      resolveRuntimeConfig({
        NODE_ENV: 'production',
        SUPABASE_URL: 'https://example.supabase.co',
        SUPABASE_SECRET_KEY: 'dummy_service_role_key_for_unit_test',
        ALLOW_UNAUTHENTICATED_LOCAL: 'true'
      }),
    /ALLOW_UNAUTHENTICATED_LOCAL/
  );

  // Local mode without token and without explicit opt-in fails safely
  assert.throws(() => resolveRuntimeConfig({ NODE_ENV: 'development' }), /Missing TELEMETRY_API_TOKEN/);

  // createApp without apiToken and without allowUnauthenticated fails safely
  assert.throws(() => createApp({}), /requires a non-empty apiToken/);

  // Valid Render cloud config succeeds with safe defaults
  const prodConfig = resolveRuntimeConfig({
    NODE_ENV: 'production',
    PORT: '10000',
    SUPABASE_URL: 'https://example.supabase.co',
    SUPABASE_SECRET_KEY: 'dummy_service_role_key_for_unit_test',
    TELEMETRY_API_TOKEN: QA_TOKEN
  });
  assert.equal(prodConfig.isCloudDeployment, true);
  assert.equal(prodConfig.port, 10000);
  assert.equal(prodConfig.host, '0.0.0.0');
  assert.equal(prodConfig.storageMode, 'supabase');
  assert.equal(prodConfig.apiToken, QA_TOKEN);
  assert.equal(prodConfig.allowUnauthenticated, false);
  assert.equal(prodConfig.rateLimitWindowMs, DEFAULT_RATE_LIMIT_WINDOW_MS);
  assert.equal(prodConfig.rateLimitMax, DEFAULT_RATE_LIMIT_MAX);
  assert.equal(prodConfig.trustProxyHops, DEFAULT_TRUST_PROXY_HOPS);

  // Explicit unauthenticated local opt-in works only outside cloud
  const localOptIn = resolveRuntimeConfig({
    NODE_ENV: 'development',
    ALLOW_UNAUTHENTICATED_LOCAL: 'true'
  });
  assert.equal(localOptIn.isCloudDeployment, false);
  assert.equal(localOptIn.port, DEFAULT_PORT);
  assert.equal(localOptIn.storageMode, 'local');
  assert.equal(localOptIn.apiToken, null);
  assert.equal(localOptIn.allowUnauthenticated, true);
});

test('Pending report recovery: HTTP 401 preserves pending report without spamming, then delivers 201/200 once QA token is configured', async () => {
  await withConfiguredServer({ rateLimitMax: 2, rateLimitWindowMs: 2_000 }, async ({ baseUrl, tempDir }) => {
    const report = makeMinimalSessionReport('run_qa_pending_recovery_01', 20);
    const delivery = {
      destination: baseUrl,
      status: 'pending',
      attempts: 0,
      deliveredAtUtc: '',
      lastError: ''
    };
    const authPausedDestinations = new Set();
    const destinationRetryAfter = new Map();
    let currentToken = ''; // Tester initially forgot to configure Token QA
    let nowSeconds = 10;

    const resolveRetryCooldownSeconds = (code, retryAfterHeader) => {
      if (code === 429 && retryAfterHeader) {
        const parsed = Number.parseInt(retryAfterHeader, 10);
        if (Number.isInteger(parsed) && parsed > 0) {
          return Math.min(Math.max(parsed, 45), 300);
        }
      }
      return 45;
    };

    const isBlocked = (dest) =>
      authPausedDestinations.has(dest) ||
      (destinationRetryAfter.has(dest) && nowSeconds < destinationRetryAfter.get(dest));

    async function attemptUpload() {
      if (isBlocked(delivery.destination) || delivery.status !== 'pending') {
        return { skipped: true };
      }
      delivery.attempts += 1;
      const headers = { 'Content-Type': 'application/json' };
      if (currentToken) {
        headers.Authorization = `Bearer ${currentToken}`;
      }
      const res = await fetch(`${delivery.destination}/api/v1/sessions`, {
        method: 'POST',
        headers,
        body: JSON.stringify(report)
      });
      let body = null;
      try {
        body = await res.json();
      } catch {
        body = null;
      }

      const confirmed =
        body &&
        body.runId === report.metadata.runId &&
        ((res.status === 201 && body.status === 'created') ||
          (res.status === 200 && body.status === 'already_exists'));

      if (confirmed) {
        delivery.status = 'delivered';
        delivery.deliveredAtUtc = new Date().toISOString();
        delivery.lastError = '';
        authPausedDestinations.delete(delivery.destination);
        destinationRetryAfter.delete(delivery.destination);
      } else if (res.status === 401 || res.status === 403) {
        delivery.status = 'pending';
        delivery.lastError = `HTTP ${res.status}: Token QA ausente o inválido.`;
        authPausedDestinations.add(delivery.destination);
      } else {
        const transient = res.status === 0 || res.status === 408 || res.status === 429 || res.status >= 500;
        delivery.status = transient ? 'pending' : 'rejected';
        delivery.lastError = `HTTP ${res.status}`;
        if (transient) {
          const cooldown = resolveRetryCooldownSeconds(res.status, res.headers.get('retry-after'));
          destinationRetryAfter.set(delivery.destination, nowSeconds + cooldown);
        }
      }
      return { skipped: false, status: res.status };
    }

    // 1. Initial upload with missing token -> HTTP 401, report stays pending (NOT rejected) and pauses auth retries
    const firstTry = await attemptUpload();
    assert.equal(firstTry.status, 401);
    assert.equal(delivery.status, 'pending');
    assert.equal(delivery.attempts, 1);
    assert.equal(authPausedDestinations.has(baseUrl), true);

    // 2. Background 15s tick does NOT spam server while token is unchanged
    nowSeconds += 15;
    const backgroundTick = await attemptUpload();
    assert.equal(backgroundTick.skipped, true);
    assert.equal(delivery.attempts, 1);

    // 3. QA updates token in DevelopmentToolsPanel -> clears auth pause and retries immediately -> 201 created
    currentToken = QA_TOKEN;
    authPausedDestinations.clear();
    const recoveredTry = await attemptUpload();
    assert.equal(recoveredTry.status, 201);
    assert.equal(delivery.status, 'delivered');
    assert.equal(delivery.attempts, 2);

    // 4. Verify payload stored once and idempotent resend returns 200 already_exists
    const duplicateRes = await fetch(`${baseUrl}/api/v1/sessions`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        Authorization: `Bearer ${QA_TOKEN}`,
        'X-Forwarded-For': '198.51.100.77'
      },
      body: JSON.stringify(report)
    });
    assert.equal(duplicateRes.status, 200);
    assert.deepEqual(await duplicateRes.json(), {
      status: 'already_exists',
      runId: 'run_qa_pending_recovery_01'
    });

    const files = await fs.readdir(tempDir);
    assert.deepEqual(files, ['session_run_qa_pending_recovery_01.json']);
  });
});
