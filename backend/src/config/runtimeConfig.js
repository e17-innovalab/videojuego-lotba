const DEFAULT_PORT = 3000;
const DEFAULT_RATE_LIMIT_WINDOW_MS = 60_000;
const DEFAULT_RATE_LIMIT_MAX = 60;
const DEFAULT_TRUST_PROXY_HOPS = 1;
const DEFAULT_MAX_PAYLOAD_BYTES = 10 * 1024 * 1024; // 10 MiB (10,485,760 bytes)
const DEFAULT_MAX_PAYLOAD_LIMIT = '10mb';
const MAX_ALLOWED_PAYLOAD_BYTES = 50 * 1024 * 1024; // 50 MiB upper safety cap
const DEFAULT_MAX_CONCURRENT_INGESTIONS = 2;
const DEFAULT_CONCURRENCY_RETRY_AFTER_SECONDS = 15;

const PAYLOAD_LIMIT_PATTERN = /^(\d+(?:\.\d+)?)\s*(b|kb|kib|mb|mib)?$/i;

function parsePositiveInt(rawValue, fallback, varName) {
  if (rawValue === undefined || rawValue === null || String(rawValue).trim() === '') {
    return fallback;
  }
  const parsed = Number(rawValue);
  if (!Number.isInteger(parsed) || parsed <= 0) {
    throw new Error(`${varName} must be a positive integer.`);
  }
  return parsed;
}

function parseNonNegativeInt(rawValue, fallback, varName) {
  if (rawValue === undefined || rawValue === null || String(rawValue).trim() === '') {
    return fallback;
  }
  const parsed = Number(rawValue);
  if (!Number.isInteger(parsed) || parsed < 0) {
    throw new Error(`${varName} must be a non-negative integer.`);
  }
  return parsed;
}

/**
 * Resolves MAX_PAYLOAD_LIMIT into an exact positive byte count (binary KiB/MiB base,
 * matching Express body-parser 'bytes' conventions: '10mb' === '10mib' === 10,485,760).
 */
function parsePayloadLimitBytes(rawValue, fallbackBytes = DEFAULT_MAX_PAYLOAD_BYTES, varName = 'MAX_PAYLOAD_LIMIT') {
  if (rawValue === undefined || rawValue === null || String(rawValue).trim() === '') {
    return fallbackBytes;
  }
  if (typeof rawValue === 'number') {
    if (!Number.isInteger(rawValue) || rawValue <= 0 || rawValue > MAX_ALLOWED_PAYLOAD_BYTES) {
      throw new Error(`${varName} must be between 1 byte and 50 MiB.`);
    }
    return rawValue;
  }

  const trimmed = String(rawValue).trim();
  const match = PAYLOAD_LIMIT_PATTERN.exec(trimmed);
  if (!match) {
    throw new Error(`${varName} has invalid format "${trimmed}". Use bytes or units like "10mb" / "10mib".`);
  }

  const amount = Number(match[1]);
  const unit = (match[2] || 'b').toLowerCase();
  const multiplier =
    unit === 'mb' || unit === 'mib'
      ? 1024 * 1024
      : unit === 'kb' || unit === 'kib'
        ? 1024
        : 1;

  const bytes = Math.floor(amount * multiplier);
  if (!Number.isFinite(bytes) || bytes <= 0 || bytes > MAX_ALLOWED_PAYLOAD_BYTES) {
    throw new Error(`${varName} must be between 1 byte and 50 MiB.`);
  }
  return bytes;
}

/**
 * Validates runtime environment configuration without ever logging secret values.
 * Fails fast on incomplete cloud/production settings while allowing explicit
 * local configuration.
 */
function resolveRuntimeConfig(env = process.env) {
  const isCloudDeployment =
    env.NODE_ENV === 'production' ||
    Boolean(env.RENDER) ||
    Boolean(env.RENDER_SERVICE_ID);

  const port = parsePositiveInt(env.PORT, DEFAULT_PORT, 'PORT');
  if (port > 65535) {
    throw new Error('PORT must be between 1 and 65535.');
  }
  const host = (env.HOST || '0.0.0.0').trim() || '0.0.0.0';

  const supabaseUrl = (env.SUPABASE_URL || '').trim();
  const supabaseSecretKey = (env.SUPABASE_SECRET_KEY || '').trim();
  const hasUrl = supabaseUrl.length > 0;
  const hasKey = supabaseSecretKey.length > 0;

  if (hasUrl !== hasKey) {
    throw new Error(
      'Incomplete Supabase configuration: both SUPABASE_URL and SUPABASE_SECRET_KEY must be set together.'
    );
  }

  const apiToken = (env.TELEMETRY_API_TOKEN || '').trim();
  const hasApiToken = apiToken.length > 0;
  const allowUnauthenticatedLocal = env.ALLOW_UNAUTHENTICATED_LOCAL === 'true';

  if (isCloudDeployment) {
    if (!hasUrl || !hasKey) {
      throw new Error(
        'Cloud deployment requires complete Supabase configuration (SUPABASE_URL and SUPABASE_SECRET_KEY).'
      );
    }
    if (allowUnauthenticatedLocal) {
      throw new Error('ALLOW_UNAUTHENTICATED_LOCAL cannot be enabled in cloud/production deployments.');
    }
    if (!hasApiToken) {
      throw new Error('Cloud deployment requires TELEMETRY_API_TOKEN.');
    }
  } else if (!hasApiToken && !allowUnauthenticatedLocal) {
    throw new Error(
      'Missing TELEMETRY_API_TOKEN. Set TELEMETRY_API_TOKEN in .env, or set ALLOW_UNAUTHENTICATED_LOCAL=true for explicit unauthenticated local development.'
    );
  }

  const rateLimitWindowMs = parsePositiveInt(
    env.RATE_LIMIT_WINDOW_MS,
    DEFAULT_RATE_LIMIT_WINDOW_MS,
    'RATE_LIMIT_WINDOW_MS'
  );
  const rateLimitMax = parsePositiveInt(
    env.RATE_LIMIT_MAX,
    DEFAULT_RATE_LIMIT_MAX,
    'RATE_LIMIT_MAX'
  );
  const trustProxyHops = parseNonNegativeInt(
    env.TRUST_PROXY_HOPS,
    DEFAULT_TRUST_PROXY_HOPS,
    'TRUST_PROXY_HOPS'
  );
  const maxPayloadBytes = parsePayloadLimitBytes(
    env.MAX_PAYLOAD_LIMIT,
    DEFAULT_MAX_PAYLOAD_BYTES,
    'MAX_PAYLOAD_LIMIT'
  );
  const maxConcurrentIngestions = parsePositiveInt(
    env.MAX_CONCURRENT_INGESTIONS,
    DEFAULT_MAX_CONCURRENT_INGESTIONS,
    'MAX_CONCURRENT_INGESTIONS'
  );
  const concurrencyRetryAfterSeconds = parsePositiveInt(
    env.CONCURRENCY_RETRY_AFTER_SECONDS,
    DEFAULT_CONCURRENCY_RETRY_AFTER_SECONDS,
    'CONCURRENCY_RETRY_AFTER_SECONDS'
  );

  return {
    isCloudDeployment,
    port,
    host,
    storageMode: hasUrl && hasKey ? 'supabase' : 'local',
    supabaseUrl,
    supabaseSecretKey,
    apiToken: hasApiToken ? apiToken : null,
    allowUnauthenticated: !hasApiToken && allowUnauthenticatedLocal,
    rateLimitWindowMs,
    rateLimitMax,
    trustProxyHops,
    maxPayloadBytes,
    maxConcurrentIngestions,
    concurrencyRetryAfterSeconds
  };
}

module.exports = {
  DEFAULT_PORT,
  DEFAULT_RATE_LIMIT_WINDOW_MS,
  DEFAULT_RATE_LIMIT_MAX,
  DEFAULT_TRUST_PROXY_HOPS,
  DEFAULT_MAX_PAYLOAD_BYTES,
  DEFAULT_MAX_PAYLOAD_LIMIT,
  DEFAULT_MAX_CONCURRENT_INGESTIONS,
  DEFAULT_CONCURRENCY_RETRY_AFTER_SECONDS,
  parsePayloadLimitBytes,
  resolveRuntimeConfig
};
