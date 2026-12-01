const crypto = require('node:crypto');

const BEARER_HEADER_PATTERN = /^Bearer\s+(\S+)$/i;

function sha256Digest(value) {
  return crypto.createHash('sha256').update(value, 'utf8').digest();
}

/**
 * Express middleware enforcing Authorization: Bearer <TELEMETRY_API_TOKEN>.
 * Uses SHA-256 + crypto.timingSafeEqual so token comparison neither throws on
 * differing lengths nor leaks expected token length via timing side channels.
 * Never logs Authorization headers or token values.
 */
function createBearerAuthMiddleware(expectedToken) {
  if (typeof expectedToken !== 'string' || expectedToken.trim() === '') {
    throw new Error('Expected a non-empty TELEMETRY_API_TOKEN when creating Bearer auth middleware.');
  }

  const expectedDigest = sha256Digest(expectedToken.trim());

  return function requireBearerToken(req, res, next) {
    const rawHeader = req.get('authorization');
    if (typeof rawHeader !== 'string') {
      res.set('WWW-Authenticate', 'Bearer realm="lotba-telemetry"');
      return res.status(401).json({ error: 'unauthorized' });
    }

    const match = BEARER_HEADER_PATTERN.exec(rawHeader.trim());
    if (!match) {
      res.set('WWW-Authenticate', 'Bearer realm="lotba-telemetry"');
      return res.status(401).json({ error: 'unauthorized' });
    }

    const providedDigest = sha256Digest(match[1]);
    if (!crypto.timingSafeEqual(providedDigest, expectedDigest)) {
      res.set('WWW-Authenticate', 'Bearer realm="lotba-telemetry"');
      return res.status(401).json({ error: 'unauthorized' });
    }

    return next();
  };
}

module.exports = {
  createBearerAuthMiddleware
};
