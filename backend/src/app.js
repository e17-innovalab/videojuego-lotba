const express = require('express');
const { rateLimit } = require('express-rate-limit');
const { createSessionsRouter } = require('./routes/sessions');
const { createLocalSessionStore } = require('./storage/localSessionStore');
const { createBearerAuthMiddleware } = require('./middleware/requireBearerToken');
const { createConcurrencyLimiter } = require('./middleware/limitConcurrentRequests');
const {
  DEFAULT_RATE_LIMIT_WINDOW_MS,
  DEFAULT_RATE_LIMIT_MAX,
  DEFAULT_TRUST_PROXY_HOPS,
  DEFAULT_MAX_PAYLOAD_BYTES,
  DEFAULT_MAX_CONCURRENT_INGESTIONS,
  DEFAULT_CONCURRENCY_RETRY_AFTER_SECONDS,
  parsePayloadLimitBytes
} = require('./config/runtimeConfig');

function createApp(options = {}) {
  const sessionStore = options.sessionStore || createLocalSessionStore();
  const apiToken = typeof options.apiToken === 'string' ? options.apiToken.trim() : '';
  const allowUnauthenticated = options.allowUnauthenticated === true;

  if (!apiToken && !allowUnauthenticated) {
    throw new Error(
      'createApp requires a non-empty apiToken (or explicit allowUnauthenticated: true for local/test opt-in).'
    );
  }

  const rateLimitWindowMs = options.rateLimitWindowMs ?? DEFAULT_RATE_LIMIT_WINDOW_MS;
  const rateLimitMax = options.rateLimitMax ?? DEFAULT_RATE_LIMIT_MAX;
  const trustProxyHops = options.trustProxyHops ?? DEFAULT_TRUST_PROXY_HOPS;
  const maxPayloadBytes =
    options.maxPayloadBytes !== undefined
      ? parsePayloadLimitBytes(options.maxPayloadBytes, DEFAULT_MAX_PAYLOAD_BYTES, 'maxPayloadBytes')
      : parsePayloadLimitBytes(options.maxPayloadLimit, DEFAULT_MAX_PAYLOAD_BYTES, 'maxPayloadLimit');
  const maxConcurrentIngestions = options.maxConcurrentIngestions ?? DEFAULT_MAX_CONCURRENT_INGESTIONS;
  const concurrencyRetryAfterSeconds =
    options.concurrencyRetryAfterSeconds ?? DEFAULT_CONCURRENCY_RETRY_AFTER_SECONDS;

  const app = express();
  app.disable('x-powered-by');
  app.set('trust proxy', trustProxyHops);

  // Health check remains unauthenticated and exempt from rate limiting (Render / Unity TestConnection)
  app.get('/api/health', (req, res) => {
    res.status(200).json({ status: 'ok' });
  });

  const sessionsRateLimiter = rateLimit({
    windowMs: rateLimitWindowMs,
    limit: rateLimitMax,
    standardHeaders: true,
    legacyHeaders: false,
    handler: (req, res, next, rlOptions) => {
      const resetTimeMs =
        req.rateLimit && req.rateLimit.resetTime instanceof Date
          ? req.rateLimit.resetTime.getTime()
          : Date.now() + rateLimitWindowMs;
      const retryAfterSeconds = Math.max(1, Math.ceil((resetTimeMs - Date.now()) / 1000));
      res.set('Retry-After', String(retryAfterSeconds));
      return res.status(rlOptions.statusCode).json({
        error: 'rate_limit_exceeded',
        retryAfterSeconds
      });
    }
  });

  const concurrencyLimiter = createConcurrencyLimiter({
    maxConcurrent: maxConcurrentIngestions,
    retryAfterSeconds: concurrencyRetryAfterSeconds
  });
  app.locals.getActiveIngestions = concurrencyLimiter.getActiveCount;
  app.locals.maxPayloadBytes = maxPayloadBytes;

  // Strict middleware order:
  //   1. IP rate limiting (429)
  //   2. Bearer authentication (401)
  //   3. Concurrency semaphore (503 + Retry-After, max 2 in-flight, no buffering/queuing)
  //   4. JSON body parser up to maxPayloadBytes (default 10 MiB; 413 on overflow)
  //   5. Session validator + idempotent persistence
  const sessionsMiddlewares = [sessionsRateLimiter];
  if (apiToken) {
    sessionsMiddlewares.push(createBearerAuthMiddleware(apiToken));
  }
  sessionsMiddlewares.push(concurrencyLimiter);
  sessionsMiddlewares.push(express.json({ limit: maxPayloadBytes }));

  app.use('/api/v1/sessions', ...sessionsMiddlewares, createSessionsRouter(sessionStore));

  // Handle malformed JSON and unexpected errors without leaking stack traces, headers, or tokens
  app.use((err, req, res, next) => {
    if (err instanceof SyntaxError && err.status === 400 && 'body' in err) {
      return res.status(400).json({
        error: 'invalid_json',
        details: ['Malformed JSON body']
      });
    }

    if (err && (err.type === 'request.aborted' || err.code === 'ECONNABORTED')) {
      return;
    }

    if (err && (err.type === 'entity.too.large' || err.status === 413)) {
      return res.status(413).json({
        error: 'payload_too_large'
      });
    }

    console.error('[backend] Unexpected error:', err && err.message ? err.message : 'Unknown error');
    return res.status(500).json({
      error: 'internal_server_error'
    });
  });

  return app;
}

module.exports = {
  createApp
};
