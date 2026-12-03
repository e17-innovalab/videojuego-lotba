const { createApp } = require('./app');
const { createLocalSessionStore } = require('./storage/localSessionStore');
const { createSupabaseSessionStore } = require('./storage/supabaseSessionStore');
const { resolveRuntimeConfig } = require('./config/runtimeConfig');

let config;
try {
  config = resolveRuntimeConfig(process.env);
} catch (err) {
  console.error(`[backend] Startup configuration error: ${err.message}`);
  process.exit(1);
}

const sessionStore =
  config.storageMode === 'supabase'
    ? createSupabaseSessionStore({
        url: config.supabaseUrl,
        secretKey: config.supabaseSecretKey
      })
    : createLocalSessionStore();

console.log(`[backend] Storage mode: ${config.storageMode}`);
if (config.allowUnauthenticated) {
  console.warn(
    '[backend] WARNING: Running in explicit unauthenticated local mode (ALLOW_UNAUTHENTICATED_LOCAL=true).'
  );
} else {
  console.log('[backend] Auth mode: bearer token enabled');
}

const app = createApp({
  sessionStore,
  apiToken: config.apiToken,
  allowUnauthenticated: config.allowUnauthenticated,
  rateLimitWindowMs: config.rateLimitWindowMs,
  rateLimitMax: config.rateLimitMax,
  trustProxyHops: config.trustProxyHops,
  maxPayloadBytes: config.maxPayloadBytes,
  maxConcurrentIngestions: config.maxConcurrentIngestions,
  concurrencyRetryAfterSeconds: config.concurrencyRetryAfterSeconds
});

app.listen(config.port, config.host, () => {
  console.log(`[backend] Listening on http://${config.host}:${config.port}`);
});
