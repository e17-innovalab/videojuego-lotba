const test = require('node:test');
const assert = require('node:assert/strict');
const crypto = require('node:crypto');
const fs = require('node:fs/promises');
const http = require('node:http');
const os = require('node:os');
const path = require('node:path');
const { performance } = require('node:perf_hooks');

const { createApp } = require('../src/app');
const { createLocalSessionStore } = require('../src/storage/localSessionStore');
const {
  DEFAULT_MAX_PAYLOAD_BYTES,
  parsePayloadLimitBytes,
  resolveRuntimeConfig
} = require('../src/config/runtimeConfig');

const TEST_TOKEN = 'qa-payload-opt-token-9876543210';
const TEN_MIB = 10 * 1024 * 1024; // 10,485,760 bytes

/**
 * Exact JavaScript reference port of SessionReportTransport.CompactJsonUtf8(byte[] utf8Json)
 * used to verify lossless byte-level RFC 8259 JSON compaction.
 */
function compactJsonUtf8(buf) {
  if (!buf || buf.length === 0) return Buffer.alloc(0);
  const hasBom = buf.length >= 3 && buf[0] === 0xef && buf[1] === 0xbb && buf[2] === 0xbf;
  const start = hasBom ? 3 : 0;
  const isWs = (b) => b === 0x20 || b === 0x09 || b === 0x0d || b === 0x0a;

  let count = 0;
  let inString = false;
  let escaped = false;
  for (let i = start; i < buf.length; i += 1) {
    const b = buf[i];
    if (inString) {
      count += 1;
      if (escaped) escaped = false;
      else if (b === 0x5c) escaped = true;
      else if (b === 0x22) inString = false;
    } else if (!isWs(b)) {
      count += 1;
      if (b === 0x22) inString = true;
    }
  }

  if (count === buf.length && !hasBom) {
    return buf;
  }

  const out = Buffer.allocUnsafe(count);
  let writeIdx = 0;
  inString = false;
  escaped = false;
  for (let i = start; i < buf.length; i += 1) {
    const b = buf[i];
    if (inString) {
      out[writeIdx++] = b;
      if (escaped) escaped = false;
      else if (b === 0x5c) escaped = true;
      else if (b === 0x22) inString = false;
    } else if (!isWs(b)) {
      out[writeIdx++] = b;
      if (b === 0x22) inString = true;
    }
  }
  return out;
}

function makeEmptyTurbo() {
  return {
    lifetimeMode: '',
    durationSeconds: 0,
    speedBonusMetresPerSecond: 0,
    gemMultiplier: 0,
    pointMultiplier: 0
  };
}

function makeEmptyRecovery() {
  return {
    offerId: '',
    attemptId: '',
    outcome: '',
    cause: '',
    section: 0,
    decisionNumber: 0,
    accepted: false,
    eligibleLossSequences: [],
    eligiblePoints: 0,
    offeredPoints: 0,
    returnedPoints: 0,
    eligibleGems: 0,
    offeredGems: 0,
    returnedGems: 0,
    offerDistanceMetres: 0,
    startDistanceMetres: 0,
    endDistanceMetres: 0,
    challengeMetres: 0,
    startTimeSeconds: 0,
    endTimeSeconds: 0,
    fogLocalZ: 0,
    pointLossFraction: 0,
    gemLossFraction: 0,
    minimumPointLoss: 0,
    turbo: makeEmptyTurbo()
  };
}

function buildRealisticV20Report(runId, eventCount = 2087) {
  const events = [];
  for (let i = 1; i <= eventCount; i += 1) {
    const isFirst = i === 1;
    const isLast = i === eventCount;
    events.push({
      sequence: i,
      type: isFirst ? 'run_started' : isLast ? 'run_finished' : i % 5 === 0 ? 'lane_changed' : 'gem_collected',
      zone: i < eventCount / 2 ? 'Reserva Ecológica' : 'Obelisco · Av. 9 de Julio',
      detail: isLast ? 'brake' : i % 17 === 0 ? 'texto con "comillas", barra \\ y espacios   internos' : '',
      timeSeconds: Number(((i - 1) * 0.3635).toFixed(4)),
      distanceMetres: Number(((i - 1) * 4.25).toFixed(3)),
      speedKmh: isLast ? 0 : 112.4,
      lane: i % 3,
      score: i * 10,
      scoreDelta: isFirst || isLast ? 0 : 10,
      gemsCollected: i,
      gemBalance: i,
      gemDelta: isFirst || isLast ? 0 : 1,
      duringBoost: false,
      decisionNumber: 0,
      pinkGemStreak: 0,
      scoreMultiplier: 1,
      pinkGemStreakBefore: 0,
      pinkGemNearMiss: false,
      pinkDodgeEncounter: 0,
      purchasedSpeedKmh: 4.32,
      turboConfiguration: makeEmptyTurbo(),
      transitionSection: 1,
      recovery: makeEmptyRecovery(),
      lossOrigin: '',
      gemRewardMultiplier: 1,
      pointRewardMultiplier: 1
    });
  }

  return {
    metadata: {
      reportVersion: '1.0',
      schemaVersion: 20,
      runId,
      gameVersion: '0.5.2',
      platform: 'Android',
      startedAtUtc: '2026-12-02T20:00:00.0000000Z',
      finishedAtUtc: '2026-12-02T20:12:38.7000000Z',
      route: 'Route_ReservaToPalermo',
      seed: 1001,
      routeDistanceMetres: 1800,
      braking: {
        mode: 'hold_to_stop',
        decelerationMetresPerSecondSquared: 90,
        releaseAccelerationMetresPerSecondSquared: 45
      }
    },
    summary: {
      ending: 'brake',
      timeSeconds: 758.7,
      realTimeSeconds: 760.1,
      distanceMetres: 8865.5,
      peakSpeedKmh: 168.4,
      score: eventCount * 10,
      gems: eventCount,
      collisions: 0,
      voluntaryBoosts: 2,
      bonusGems: 0,
      manualBoosts: 2,
      recoveryBoosts: 0,
      recoveryOffers: 0,
      recoveryAttempts: 0,
      recoverySucceeded: 0,
      recoveryFailed: 0,
      recoveryDeclined: 0,
      recoveryInterrupted: 0,
      recoveryUnavailable: 0,
      recoveryOffersClosed: 0,
      recoveryZoneCollisions: 0,
      recoveryZonePointsLost: 0,
      recoveryZoneGemsLost: 0,
      recoveryNetPoints: 0,
      recoveryNetGems: 0,
      purchasedGemMultiplier: 2,
      purchasedPointMultiplier: 2,
      pointsLost: 0,
      pointsRecovered: 0,
      gemsLost: 0,
      gemsRecovered: 0,
      gemBalance: eventCount,
      boostCollisions: 0,
      gemsSpent: 30,
      speedUpgrades: 1,
      purchasedSpeedKmh: 8.32,
      decisionsShown: 1,
      decisionsKept: 0,
      brakePresses: 1,
      brakeReleases: 0,
      brakeHeldSeconds: 0.52,
      pinkGemsCollected: 8,
      pinkGemsMissed: 0,
      pinkGemNearMisses: 0,
      bestPinkGemStreak: 4,
      pinkDodgeCleared: 0,
      pinkDodgeCollisions: 0
    },
    events,
    recoveryOpportunities: [],
    journey: {
      journeyId: 'a1b2c3d4e5f60718293a4b5c6d7e8f90',
      schoolName: 'Escuela Técnica N° 17 Cornelio Saavedra',
      schoolShift: 'mañana',
      schoolDate: '2026-12-02'
    }
  };
}

async function withTestApp(appOptions, fn) {
  const tempDir = await fs.mkdtemp(path.join(os.tmpdir(), 'lotba-payload-opt-'));
  const store = appOptions.sessionStore || createLocalSessionStore(tempDir);
  const app = createApp({
    sessionStore: store,
    apiToken: TEST_TOKEN,
    rateLimitMax: 200,
    ...appOptions
  });

  const server = await new Promise((resolve) => {
    const s = app.listen(0, '127.0.0.1', () => resolve(s));
  });
  const { port } = server.address();
  const baseUrl = `http://127.0.0.1:${port}`;

  try {
    await fn({ app, server, port, baseUrl, tempDir, store });
  } finally {
    await new Promise((resolve) => server.close(() => resolve()));
    await fs.rm(tempDir, { recursive: true, force: true });
  }
}

test('MAX_PAYLOAD_LIMIT config: defaults to exact 10 MiB (10,485,760 bytes) and validates formats', () => {
  assert.equal(DEFAULT_MAX_PAYLOAD_BYTES, TEN_MIB);
  assert.equal(parsePayloadLimitBytes(undefined), TEN_MIB);
  assert.equal(parsePayloadLimitBytes('10mb'), TEN_MIB);
  assert.equal(parsePayloadLimitBytes('10MiB'), TEN_MIB);
  assert.equal(parsePayloadLimitBytes('10485760'), TEN_MIB);
  assert.equal(parsePayloadLimitBytes('512kb'), 512 * 1024);

  assert.throws(() => parsePayloadLimitBytes('0mb'), /between 1 byte and 50 MiB/);
  assert.throws(() => parsePayloadLimitBytes('100mb'), /between 1 byte and 50 MiB/);
  assert.throws(() => parsePayloadLimitBytes('invalid'), /invalid format/);

  const cfg = resolveRuntimeConfig({
    NODE_ENV: 'production',
    SUPABASE_URL: 'https://example.supabase.co',
    SUPABASE_SECRET_KEY: 'dummy_service_role_key_for_unit_test',
    TELEMETRY_API_TOKEN: TEST_TOKEN,
    MAX_PAYLOAD_LIMIT: '10mib',
    MAX_CONCURRENT_INGESTIONS: '2'
  });
  assert.equal(cfg.maxPayloadBytes, TEN_MIB);
  assert.equal(cfg.maxConcurrentIngestions, 2);
});

test('Lossless compaction & >2 MiB long run (758.7s, 2,087 events): preserves exact content, leaves disk file untouched, and ingests idempotently', async () => {
  await withTestApp({}, async ({ baseUrl, tempDir }) => {
    const report = buildRealisticV20Report('run_android_long_2087_events', 2087);

    // Simulate legacy pretty-printed file on Android disk (with UTF-8 BOM + 4-space indentation)
    const prettyString = JSON.stringify(report, null, 4);
    const bom = Buffer.from([0xef, 0xbb, 0xbf]);
    const legacyDiskBytes = Buffer.concat([bom, Buffer.from(prettyString, 'utf8')]);
    const legacyFilePath = path.join(tempDir, 'legacy_device_session.json');
    await fs.writeFile(legacyFilePath, legacyDiskBytes);
    const shaBefore = crypto.createHash('sha256').update(await fs.readFile(legacyFilePath)).digest('hex');

    assert.ok(
      legacyDiskBytes.length > 4.5 * 1024 * 1024,
      `Expected >4.5 MiB pretty payload, got ${legacyDiskBytes.length} bytes`
    );

    // Compact in memory (exact algorithm used in SessionReportTransport.CompactJsonUtf8)
    const compactedBytes = compactJsonUtf8(await fs.readFile(legacyFilePath));
    assert.ok(
      compactedBytes.length > 2 * 1024 * 1024 && compactedBytes.length < 3 * 1024 * 1024,
      `Expected ~2.4-2.6 MiB compacted payload (still >2 MiB!), got ${compactedBytes.length} bytes`
    );

    // 1. Semantic equivalence across every field, string escape, Unicode accent, and float
    const parsedPretty = JSON.parse(prettyString);
    const parsedCompact = JSON.parse(compactedBytes.toString('utf8'));
    assert.deepEqual(parsedCompact, parsedPretty);

    // 2. Also verify historical schemaVersion 13 report gains ZERO extra default fields
    const v13Minimal = {
      metadata: { reportVersion: '1.0', schemaVersion: 13, runId: 'v13_hist', gameVersion: '0.3.0' },
      summary: { ending: 'brake', timeSeconds: 5, distanceMetres: 80, peakSpeedKmh: 60, score: 20, gems: 2, collisions: 0 },
      events: [{ sequence: 1, type: 'run_started', timeSeconds: 0 }]
    };
    const v13Compacted = JSON.parse(compactJsonUtf8(Buffer.from(JSON.stringify(v13Minimal, null, 4))).toString('utf8'));
    assert.deepEqual(v13Compacted, v13Minimal);
    assert.equal('journey' in v13Compacted, false);
    assert.equal('pinkGemsCollected' in v13Compacted.summary, false);

    // 3. Original file on disk was NOT modified
    const shaAfter = crypto.createHash('sha256').update(await fs.readFile(legacyFilePath)).digest('hex');
    assert.equal(shaAfter, shaBefore);

    // 4. Send compacted 2.5 MiB payload -> 201 created, then retry pretty 4.7 MiB payload -> 200 already_exists
    const firstRes = await fetch(`${baseUrl}/api/v1/sessions`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        Authorization: `Bearer ${TEST_TOKEN}`
      },
      body: compactedBytes
    });
    assert.equal(firstRes.status, 201);
    assert.deepEqual(await firstRes.json(), { status: 'created', runId: 'run_android_long_2087_events' });

    const retryRes = await fetch(`${baseUrl}/api/v1/sessions`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        Authorization: `Bearer ${TEST_TOKEN}`
      },
      body: Buffer.from(prettyString, 'utf8')
    });
    assert.equal(retryRes.status, 200);
    assert.deepEqual(await retryRes.json(), { status: 'already_exists', runId: 'run_android_long_2087_events' });
  });
});

test('Exact 10 MiB boundary: accepts exact 10,485,760-byte payload (201) and rejects 10,485,761-byte payload (413)', async () => {
  const savedRunIds = [];
  const memoryStore = {
    async save(report) {
      savedRunIds.push(report.metadata.runId);
      return { status: 'created', runId: report.metadata.runId };
    }
  };

  await withTestApp({ sessionStore: memoryStore }, async ({ baseUrl, app }) => {
    const baseReport = {
      metadata: {
        reportVersion: '1.0',
        schemaVersion: 20,
        runId: 'run_exact_10mib_boundary',
        gameVersion: '0.5.2',
        platform: 'Android'
      },
      summary: { ending: 'brake', timeSeconds: 1200, score: 5000, gems: 500, collisions: 0 },
      events: [
        { sequence: 1, type: 'run_started', detail: '', timeSeconds: 0 },
        { sequence: 2, type: 'run_finished', detail: 'brake', timeSeconds: 1200 }
      ]
    };

    const skeletonBytes = Buffer.byteLength(JSON.stringify(baseReport), 'utf8');
    const exactPaddingLen = TEN_MIB - skeletonBytes;
    assert.ok(exactPaddingLen > 0);

    // 1. Exact 10,485,760 bytes -> HTTP 201
    baseReport.events[0].detail = 'a'.repeat(exactPaddingLen);
    const exactBody = Buffer.from(JSON.stringify(baseReport), 'utf8');
    assert.equal(exactBody.length, TEN_MIB);

    const exactRes = await fetch(`${baseUrl}/api/v1/sessions`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        Authorization: `Bearer ${TEST_TOKEN}`
      },
      body: exactBody
    });
    assert.equal(exactRes.status, 201);
    assert.deepEqual(await exactRes.json(), { status: 'created', runId: 'run_exact_10mib_boundary' });

    // 2. 10,485,761 bytes (10 MiB + 1 byte) -> HTTP 413, semaphore cleanly back to 0
    baseReport.metadata.runId = 'run_over_10mib_by_1_byte';
    const overSkeletonBytes = Buffer.byteLength(
      JSON.stringify({ ...baseReport, events: [{ ...baseReport.events[0], detail: '' }, baseReport.events[1]] }),
      'utf8'
    );
    baseReport.events[0].detail = 'b'.repeat(TEN_MIB + 1 - overSkeletonBytes);
    const overBody = Buffer.from(JSON.stringify(baseReport), 'utf8');
    assert.equal(overBody.length, TEN_MIB + 1);

    const overRes = await fetch(`${baseUrl}/api/v1/sessions`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        Authorization: `Bearer ${TEST_TOKEN}`
      },
      body: overBody
    });
    assert.equal(overRes.status, 413);
    assert.deepEqual(await overRes.json(), { error: 'payload_too_large' });
    assert.equal(app.locals.getActiveIngestions(), 0);
    assert.deepEqual(savedRunIds, ['run_exact_10mib_boundary']);
  });
});

test('Concurrency semaphore: caps at 2 active ingestions before express.json, returns 503 + Retry-After, and releases slots on completion, 500 error, and aborted socket', async () => {
  let enteredCount = 0;
  let releaseBarrier;
  const barrierPromise = new Promise((resolve) => {
    releaseBarrier = resolve;
  });
  let bothSlotsOccupiedResolve;
  const bothSlotsOccupied = new Promise((resolve) => {
    bothSlotsOccupiedResolve = resolve;
  });

  let shouldThrowOnSave = false;

  const controlledStore = {
    async save(report) {
      if (shouldThrowOnSave) {
        throw new Error('Simulated database failure');
      }
      enteredCount += 1;
      if (enteredCount === 2) {
        bothSlotsOccupiedResolve();
      }
      await barrierPromise;
      return { status: 'created', runId: report.metadata.runId };
    }
  };

  await withTestApp(
    {
      sessionStore: controlledStore,
      maxConcurrentIngestions: 2,
      concurrencyRetryAfterSeconds: 15
    },
    async ({ app, port, baseUrl }) => {
      const makeSmallBody = (id) =>
        JSON.stringify({
          metadata: { reportVersion: '1.0', schemaVersion: 20, runId: id },
          summary: { ending: 'brake', timeSeconds: 10, score: 100, gems: 10, collisions: 0 },
          events: [{ sequence: 1, type: 'run_started', timeSeconds: 0 }]
        });

      // Launch 2 slow in-flight requests to occupy both slots
      const req1 = fetch(`${baseUrl}/api/v1/sessions`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', Authorization: `Bearer ${TEST_TOKEN}` },
        body: makeSmallBody('concurrent_slot_1')
      });
      const req2 = fetch(`${baseUrl}/api/v1/sessions`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', Authorization: `Bearer ${TEST_TOKEN}` },
        body: makeSmallBody('concurrent_slot_2')
      });

      await bothSlotsOccupied;
      assert.equal(app.locals.getActiveIngestions(), 2);

      // Unauthenticated request while saturated STILL gets 401 (auth runs before semaphore)
      const unauthWhileBusy = await fetch(`${baseUrl}/api/v1/sessions`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: makeSmallBody('unauth_while_busy')
      });
      assert.equal(unauthWhileBusy.status, 401);
      assert.equal(app.locals.getActiveIngestions(), 2);

      // 3rd authenticated request while saturated -> immediate HTTP 503 + Retry-After (no buffering/queue)
      const saturatedRes = await fetch(`${baseUrl}/api/v1/sessions`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', Authorization: `Bearer ${TEST_TOKEN}` },
        body: makeSmallBody('concurrent_slot_3_rejected_503')
      });
      assert.equal(saturatedRes.status, 503);
      assert.equal(saturatedRes.headers.get('retry-after'), '15');
      assert.deepEqual(await saturatedRes.json(), { error: 'server_busy', retryAfterSeconds: 15 });

      // Release barrier -> first 2 finish with 201 and semaphore returns to 0
      releaseBarrier();
      const [res1, res2] = await Promise.all([req1, req2]);
      assert.equal(res1.status, 201);
      assert.equal(res2.status, 201);
      assert.equal(app.locals.getActiveIngestions(), 0);

      // Retry of 3rd request now succeeds with 201
      const retry3 = await fetch(`${baseUrl}/api/v1/sessions`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', Authorization: `Bearer ${TEST_TOKEN}` },
        body: makeSmallBody('concurrent_slot_3_retry_ok')
      });
      assert.equal(retry3.status, 201);
      assert.equal(app.locals.getActiveIngestions(), 0);

      // Simulate 500 error in store -> semaphore still releases to 0
      shouldThrowOnSave = true;
      const errRes = await fetch(`${baseUrl}/api/v1/sessions`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', Authorization: `Bearer ${TEST_TOKEN}` },
        body: makeSmallBody('concurrent_500_error')
      });
      assert.equal(errRes.status, 500);
      assert.equal(app.locals.getActiveIngestions(), 0);
      shouldThrowOnSave = false;

      // Simulate client aborting TCP connection mid-body stream while express.json is reading
      await new Promise((resolve) => {
        const rawReq = http.request({
          hostname: '127.0.0.1',
          port,
          path: '/api/v1/sessions',
          method: 'POST',
          headers: {
            'Content-Type': 'application/json',
            Authorization: `Bearer ${TEST_TOKEN}`,
            'Content-Length': String(1024 * 1024) // Promise 1 MiB, send only 64 bytes then destroy!
          }
        });
        rawReq.on('error', () => {});
        rawReq.write('{"metadata":{"runId":"aborted_stream"');
        setTimeout(() => {
          rawReq.destroy();
          setTimeout(resolve, 60);
        }, 30);
      });

      assert.equal(app.locals.getActiveIngestions(), 0, 'Semaphore must return to 0 after mid-stream client disconnect');

      // Confirm server still accepts fresh requests after aborted stream
      const postAbortRes = await fetch(`${baseUrl}/api/v1/sessions`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', Authorization: `Bearer ${TEST_TOKEN}` },
        body: makeSmallBody('after_abort_ok')
      });
      assert.equal(postAbortRes.status, 201);
      assert.equal(app.locals.getActiveIngestions(), 0);
    }
  );
});

test('Auto-recovery state machine: recovers legacy 2 MB rejections within 10 MiB without infinite retry loops on permanent rejections', () => {
  const MAX_BYTES = TEN_MIB;
  const LEGACY_PREFIX = 'Reporte supera 2 MB';
  const CURRENT_OVERSIZED_ERR = 'Reporte supera 10 MiB; no se enviará automáticamente.';

  function isRecoverableSizeRejection(d) {
    return (
      d &&
      d.status === 'rejected' &&
      !d.deliveredAtUtc &&
      Boolean(d.lastError) &&
      (d.lastError.startsWith(LEGACY_PREFIX) || (d.lastError.startsWith('HTTP 413:') && d.attempts <= 1))
    );
  }

  function runStartupRecovery(record, compactedBytes) {
    const fits = compactedBytes > 0 && compactedBytes <= MAX_BYTES;
    for (const d of record.deliveries) {
      if (!isRecoverableSizeRejection(d)) continue;
      if (fits) {
        d.status = 'pending';
        d.lastError = '';
      } else if (d.lastError.startsWith(LEGACY_PREFIX)) {
        d.lastError = CURRENT_OVERSIZED_ERR;
      }
    }
  }

  // Case A: Real 4.78 MB Android report compacted to 2.48 MB -> recovers to pending automatically
  const androidRun = {
    runId: 'android_758s_2087ev',
    deliveries: [
      {
        destination: 'https://lotba-backend-dev.onrender.com',
        status: 'rejected',
        attempts: 0,
        deliveredAtUtc: '',
        lastError: 'Reporte supera 2 MB; no se enviará automáticamente.'
      }
    ]
  };
  runStartupRecovery(androidRun, 2_544_000);
  assert.equal(androidRun.deliveries[0].status, 'pending');
  assert.equal(androidRun.deliveries[0].lastError, '');

  // Case B: Report > 10 MiB even compacted -> stays rejected, updates message, never retries
  const hugeRun = {
    runId: 'android_huge_12mib',
    deliveries: [
      {
        destination: 'https://lotba-backend-dev.onrender.com',
        status: 'rejected',
        attempts: 0,
        deliveredAtUtc: '',
        lastError: 'Reporte supera 2 MB; no se enviará automáticamente.'
      }
    ]
  };
  runStartupRecovery(hugeRun, 12 * 1024 * 1024);
  assert.equal(hugeRun.deliveries[0].status, 'rejected');
  assert.equal(hugeRun.deliveries[0].lastError, CURRENT_OVERSIZED_ERR);

  // Case C: Server HTTP 413 recovers at most once (attempts === 1 -> pending; attempts === 2 -> stays rejected, zero loop)
  const server413Run = {
    runId: 'server_413_once',
    deliveries: [
      {
        destination: 'https://lotba-backend-dev.onrender.com',
        status: 'rejected',
        attempts: 1,
        deliveredAtUtc: '',
        lastError: 'HTTP 413: payload_too_large'
      }
    ]
  };
  runStartupRecovery(server413Run, 3_000_000);
  assert.equal(server413Run.deliveries[0].status, 'pending');

  // Simulate failing 413 a second time (attempts = 2)
  server413Run.deliveries[0].status = 'rejected';
  server413Run.deliveries[0].attempts = 2;
  server413Run.deliveries[0].lastError = 'HTTP 413: payload_too_large';
  runStartupRecovery(server413Run, 3_000_000);
  assert.equal(server413Run.deliveries[0].status, 'rejected');

  // Case D: Permanent 400 invalid_payload never recovers automatically
  const invalid400Run = {
    runId: 'invalid_400',
    deliveries: [
      {
        destination: 'https://lotba-backend-dev.onrender.com',
        status: 'rejected',
        attempts: 1,
        deliveredAtUtc: '',
        lastError: 'HTTP 400: invalid_payload'
      }
    ]
  };
  runStartupRecovery(invalid400Run, 50_000);
  assert.equal(invalid400Run.deliveries[0].status, 'rejected');
});

test('Memory & latency benchmark: marathon ~8,200-event (~9.9 MiB compact) concurrent ingestion stays well within Render Free 512 MiB ceiling', async () => {
  const memoryStore = {
    async save(report) {
      return { status: 'created', runId: report.metadata.runId };
    }
  };

  await withTestApp({ sessionStore: memoryStore, maxConcurrentIngestions: 2 }, async ({ baseUrl }) => {
    const reportA = buildRealisticV20Report('bench_marathon_a', 8100);
    const reportB = buildRealisticV20Report('bench_marathon_b', 8100);
    const bodyA = Buffer.from(JSON.stringify(reportA), 'utf8');
    const bodyB = Buffer.from(JSON.stringify(reportB), 'utf8');

    assert.ok(bodyA.length > 9 * 1024 * 1024 && bodyA.length <= TEN_MIB, `Unexpected benchmark size: ${bodyA.length}`);

    const memBefore = process.memoryUsage();
    const t0 = performance.now();

    const [resA, resB] = await Promise.all([
      fetch(`${baseUrl}/api/v1/sessions`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', Authorization: `Bearer ${TEST_TOKEN}` },
        body: bodyA
      }),
      fetch(`${baseUrl}/api/v1/sessions`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', Authorization: `Bearer ${TEST_TOKEN}` },
        body: bodyB
      })
    ]);

    const elapsedMs = performance.now() - t0;
    const memPeak = process.memoryUsage();

    assert.equal(resA.status, 201);
    assert.equal(resB.status, 201);
    const peakRssMiB = memPeak.rss / (1024 * 1024);
    const deltaHeapMiB = (memPeak.heapUsed - memBefore.heapUsed) / (1024 * 1024);

    // Even with BOTH client buffers AND server buffers in the same Node test process,
    // RSS must remain far below Render Free's 512 MiB limit.
    assert.ok(peakRssMiB < 420, `Expected RSS < 420 MiB during dual 9.8 MiB load, got ${peakRssMiB.toFixed(1)} MiB`);
    assert.ok(elapsedMs < 5000, `Expected dual 8,100-event validation < 5000 ms, took ${elapsedMs.toFixed(1)} ms`);

    // Emit structured diagnostic comment in TAP output for audit report evidence
    console.log(
      `[benchmark] dual_8100_events payloadEachMiB=${(bodyA.length / (1024 * 1024)).toFixed(2)} elapsedMs=${elapsedMs.toFixed(1)} rssBeforeMiB=${(memBefore.rss / (1024 * 1024)).toFixed(1)} rssPeakMiB=${peakRssMiB.toFixed(1)} heapDeltaMiB=${deltaHeapMiB.toFixed(1)}`
    );
  });
});
