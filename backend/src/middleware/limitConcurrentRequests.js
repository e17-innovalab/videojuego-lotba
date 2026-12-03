/**
 * Pre-body concurrency semaphore for memory-intensive endpoints.
 * Must be mounted BEFORE express.json() so saturated requests are rejected
 * immediately with HTTP 503 + Retry-After without buffering request bodies
 * or building unbounded in-memory queues.
 */
function createConcurrencyLimiter(options = {}) {
  const maxConcurrent = options.maxConcurrent ?? 2;
  const retryAfterSeconds = options.retryAfterSeconds ?? 15;

  if (!Number.isInteger(maxConcurrent) || maxConcurrent <= 0) {
    throw new Error('maxConcurrent must be a positive integer.');
  }
  if (!Number.isInteger(retryAfterSeconds) || retryAfterSeconds <= 0) {
    throw new Error('retryAfterSeconds must be a positive integer.');
  }

  let activeCount = 0;

  function limitConcurrentRequests(req, res, next) {
    if (activeCount >= maxConcurrent) {
      res.set('Retry-After', String(retryAfterSeconds));
      // Request body has not been consumed yet; close connection cleanly after flushing 503.
      res.set('Connection', 'close');
      return res.status(503).json({
        error: 'server_busy',
        retryAfterSeconds
      });
    }

    activeCount += 1;
    let released = false;

    const release = () => {
      if (released) return;
      released = true;
      activeCount = Math.max(0, activeCount - 1);
    };

    res.once('finish', release);
    res.once('close', release);
    req.once('aborted', release);
    req.once('error', release);

    try {
      return next();
    } catch (err) {
      release();
      return next(err);
    }
  }

  limitConcurrentRequests.getActiveCount = () => activeCount;

  return limitConcurrentRequests;
}

module.exports = {
  createConcurrencyLimiter
};
