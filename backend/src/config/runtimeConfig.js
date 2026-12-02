const DEFAULT_PORT = 3000;
const DEFAULT_RATE_LIMIT_WINDOW_MS = 60_000;
const DEFAULT_RATE_LIMIT_MAX = 60;
const DEFAULT_TRUST_PROXY_HOPS = 1;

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
    trustProxyHops
  };
}

module.exports = {
  DEFAULT_PORT,
  DEFAULT_RATE_LIMIT_WINDOW_MS,
  DEFAULT_RATE_LIMIT_MAX,
  DEFAULT_TRUST_PROXY_HOPS,
  resolveRuntimeConfig
};
