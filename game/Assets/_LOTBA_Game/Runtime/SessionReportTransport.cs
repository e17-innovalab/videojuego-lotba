using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace Lotba.Game
{
    /// <summary>One durable report per run; delivery receipts are local and destination-specific.</summary>
    public sealed class SessionReportTransport : MonoBehaviour
    {
        // Default HTTPS base URL for telemetry ingestion (currently QA/DEV on Render). Empty disables automatic delivery.
        public const string DefaultBaseUrl = "https://lotba-backend-dev.onrender.com";
        // Shared Bearer token is a temporary QA/DEV protection only (extractable from client builds/prefs).
        // Never hardcode secrets in Git, and never write tokens into SessionReport JSON, delivery receipts, or logs.
        public const string DefaultApiToken = "";
        public const string BundledTokenResourceName = "TelemetryQaToken";
        private const string EndpointPreference = "Lotba.Telemetry.BaseUrl";
        private const string TokenPreference = "Lotba.Telemetry.ApiToken";
        public const string SessionsRoute = "/api/v1/sessions";
        public const int MaximumPayloadBytes = 10 * 1024 * 1024;
        public const int MaximumRawReportFileBytes = 25 * 1024 * 1024;
        public const int SessionsPostTimeoutSeconds = 60;
        private const string LegacyOversizedErrorPrefix = "Reporte supera 2 MB";
        private const string CurrentOversizedError = "Reporte supera 10 MiB; no se enviará automáticamente.";
        public const float RetryCooldownSeconds = 45f;
        public const float MaxRetryCooldownSeconds = 300f;
        public const float OnlineRetryIntervalSeconds = 15f;
        public SessionDeliveryStore Store { get; private set; }
        public string BaseUrl { get; private set; }
        public string ApiToken { get; private set; } = DefaultApiToken;
        public bool HasApiToken => !string.IsNullOrEmpty(ApiToken);
        public string ActiveReport { get; private set; }
        public string LastMessage { get; private set; } = "Sin envío en curso.";
        public string ConnectionTestUrl { get; private set; }
        public string ConnectionTestMessage { get; private set; }
        public bool? ConnectionTestSucceeded { get; private set; }
        public bool ConnectionTestInProgress => healthCheck;
        public event Action Changed;
        private bool healthCheck;
        private bool localPlaytest;
        private bool draining;
        private bool wasOnline;
        private readonly Queue<DeliveryRequest> requests = new Queue<DeliveryRequest>();
        private readonly HashSet<string> queued = new HashSet<string>();
        private readonly Dictionary<string, float> destinationRetryAfter = new Dictionary<string, float>();
        private readonly HashSet<string> authPausedDestinations = new HashSet<string>();

        private sealed class DeliveryRequest
        {
            public string path, destination;
            public string Key => path + "\n" + destination;
        }

        [Serializable] private sealed class Receipt { public string status, runId; }

        private void Awake()
        {
            Store = new SessionDeliveryStore(SessionReportWriter.DefaultDirectory);
            BaseUrl = DefaultBaseUrl;
            ApiToken = LoadBundledTokenOrDefault();
#if UNITY_EDITOR || DEVELOPMENT_BUILD || LOTBA_DEVELOPMENT_TOOLS
            string configured = PlayerPrefs.GetString(EndpointPreference, "");
            if (!string.IsNullOrWhiteSpace(configured) && TryNormalize(configured, out string normalized, out _))
                BaseUrl = normalized;
            string configuredToken = PlayerPrefs.GetString(TokenPreference, "");
            if (!string.IsNullOrWhiteSpace(configuredToken) && TryNormalizeToken(configuredToken, out string normalizedToken, out _))
                ApiToken = normalizedToken;
#endif
        }

        public void DisableNetworkForPlaytest()
        {
            localPlaytest = true;
            BaseUrl = "";
            ApiToken = "";
            Notify("Prueba local. Envíos desactivados.");
        }

        private static string LoadBundledTokenOrDefault()
        {
            TextAsset asset = Resources.Load<TextAsset>(BundledTokenResourceName);
            if (asset != null && !string.IsNullOrWhiteSpace(asset.text) &&
                TryNormalizeToken(asset.text, out string normalized, out _) &&
                !string.IsNullOrEmpty(normalized))
            {
                return normalized;
            }
            return DefaultApiToken;
        }

        private void Start()
        {
            if (localPlaytest) return;
            wasOnline = HasNetworkConnectivity();
            QueueStartupPending();
            StartCoroutine(RetryPendingWhenOnline());
        }

        private IEnumerator RetryPendingWhenOnline()
        {
            var wait = new WaitForSecondsRealtime(OnlineRetryIntervalSeconds);
            while (true)
            {
                yield return wait;
                RetryPendingIfReady();
            }
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (hasFocus) RetryPendingIfReady();
        }

        private void OnApplicationPause(bool paused)
        {
            if (!paused) RetryPendingIfReady();
        }

        private void QueueStartupPending()
        {
            if (Store == null) return;
            try
            {
                foreach (string path in Store.Reports())
                {
                    try
                    {
                        var record = Store.Read(path);
                        TryBindOrphanReport(path, record);
                        TryRecoverPriorSizeRejection(path, record);
                        if (!HasNetworkConnectivity()) continue;
                        foreach (var delivery in record.deliveries)
                            if (delivery.status == "pending") Enqueue(path, delivery.destination);
                    }
                    catch (Exception ex) { Debug.LogWarning("[Telemetry] " + ex.Message); }
                }
            }
            catch (Exception ex) { Notify("No se pudo leer la cola: " + ex.Message); }
        }

        private void TryRecoverPriorSizeRejection(string path, SessionDeliveryRecord record)
        {
            if (record == null || record.deliveries == null || record.deliveries.Count == 0) return;
            bool hasCandidate = false;
            foreach (var delivery in record.deliveries)
            {
                if (IsRecoverableSizeRejection(delivery)) { hasCandidate = true; break; }
            }
            if (!hasCandidate || !File.Exists(path)) return;

            int compactedLength = -1;
            try
            {
                var info = new FileInfo(path);
                if (info.Length <= MaximumRawReportFileBytes)
                    compactedLength = CountCompactedJsonBytes(File.ReadAllBytes(path));
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[Telemetry] " + ex.Message);
                return;
            }

            bool fitsNewLimit = compactedLength > 0 && compactedLength <= MaximumPayloadBytes;
            bool updated = false;
            foreach (var delivery in record.deliveries)
            {
                if (!IsRecoverableSizeRejection(delivery)) continue;
                if (fitsNewLimit)
                {
                    delivery.status = "pending";
                    delivery.lastError = "";
                    updated = true;
                }
                else if (delivery.lastError.StartsWith(LegacyOversizedErrorPrefix, StringComparison.Ordinal))
                {
                    delivery.lastError = CurrentOversizedError;
                    updated = true;
                }
            }
            if (updated) Store.Write(path, record);
        }

        private static bool IsRecoverableSizeRejection(SessionDelivery delivery) =>
            delivery != null &&
            delivery.status == "rejected" &&
            string.IsNullOrEmpty(delivery.deliveredAtUtc) &&
            !string.IsNullOrEmpty(delivery.lastError) &&
            (delivery.lastError.StartsWith(LegacyOversizedErrorPrefix, StringComparison.Ordinal) ||
             (delivery.lastError.StartsWith("HTTP 413:", StringComparison.Ordinal) && delivery.attempts <= 1));

        public void RetryPendingIfReady()
        {
            if (localPlaytest || Store == null) return;
            if (!HasNetworkConnectivity())
            {
                wasOnline = false;
                return;
            }
            if (!wasOnline)
            {
                wasOnline = true;
                destinationRetryAfter.Clear();
            }
            bool anyQueued = false;
            try
            {
                foreach (string path in Store.Reports())
                {
                    if (ActiveReport == path) continue;
                    try
                    {
                        var record = Store.Read(path);
                        TryBindOrphanReport(path, record);
                        foreach (var delivery in record.deliveries)
                        {
                            if (delivery.status == "pending" &&
                                !string.IsNullOrEmpty(delivery.destination) &&
                                !IsDestinationBlocked(delivery.destination))
                            {
                                var request = new DeliveryRequest { path = path, destination = delivery.destination };
                                if (!queued.Contains(request.Key))
                                {
                                    Enqueue(path, delivery.destination);
                                    anyQueued = true;
                                }
                            }
                        }
                    }
                    catch (Exception ex) { Debug.LogWarning("[Telemetry] " + ex.Message); }
                }
            }
            catch (Exception ex) { Debug.LogWarning("[Telemetry] " + ex.Message); }
            if (anyQueued) Notify("Reintentando envíos pendientes.");
        }

        private void TryBindOrphanReport(string path, SessionDeliveryRecord record)
        {
            if (string.IsNullOrEmpty(BaseUrl) ||
                !string.IsNullOrEmpty(record.originalDestination) ||
                record.deliveries.Count != 0)
            {
                return;
            }
            record.originalDestination = BaseUrl;
            SessionDeliveryStore.GetOrAdd(record, BaseUrl);
            Store.Write(path, record);
        }

        public static bool TryNormalize(string value, out string normalized, out string error)
        {
            normalized = (value ?? "").Trim().TrimEnd('/');
            error = null;
            if (normalized.Length == 0) return true;
            if (!Uri.TryCreate(normalized, UriKind.Absolute, out Uri uri) ||
                (uri.Scheme != "https" && uri.Scheme != "http") ||
                uri.UserInfo.Length != 0 || uri.Query.Length != 0 || uri.Fragment.Length != 0)
            { error = "Usá una URL base HTTP(S), sin claves, query ni fragmento."; return false; }
#if !UNITY_EDITOR && !DEVELOPMENT_BUILD && !LOTBA_DEVELOPMENT_TOOLS
            if (uri.Scheme != "https") { error = "La entrega final requiere HTTPS."; return false; }
#endif
            if (normalized.EndsWith(SessionsRoute, StringComparison.OrdinalIgnoreCase))
                normalized = normalized.Substring(0, normalized.Length - SessionsRoute.Length);
            return true;
        }

        public static bool TryNormalizeToken(string value, out string normalized, out string error)
        {
            normalized = (value ?? "").Trim();
            error = null;
            if (normalized.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                normalized = normalized.Substring(7).Trim();
            if (normalized.Length == 0) return true;
            for (int i = 0; i < normalized.Length; i++)
            {
                char ch = normalized[i];
                if (char.IsControl(ch) || char.IsWhiteSpace(ch))
                {
                    error = "El token QA no debe contener espacios ni saltos de línea.";
                    return false;
                }
            }
            return true;
        }

        public bool Configure(string value) => Configure(value, ApiToken);

        public bool ConfigureToken(string tokenValue) => Configure(BaseUrl, tokenValue);

        public bool Configure(string urlValue, string tokenValue)
        {
            if (localPlaytest) { Notify("Prueba local. Envíos desactivados."); return false; }
            if (!TryNormalize(urlValue, out string normalizedUrl, out string urlError))
            { Notify(urlError); return false; }
            if (!TryNormalizeToken(tokenValue, out string normalizedToken, out string tokenError))
            { Notify(tokenError); return false; }
            bool tokenChanged = ApiToken != normalizedToken;
            BaseUrl = normalizedUrl;
            if (string.IsNullOrEmpty(BaseUrl) || BaseUrl == DefaultBaseUrl) PlayerPrefs.DeleteKey(EndpointPreference);
            else PlayerPrefs.SetString(EndpointPreference, BaseUrl);
            if (string.IsNullOrEmpty(normalizedToken))
            {
                PlayerPrefs.DeleteKey(TokenPreference);
                ApiToken = LoadBundledTokenOrDefault();
            }
            else
            {
                ApiToken = normalizedToken;
                PlayerPrefs.SetString(TokenPreference, ApiToken);
            }
            PlayerPrefs.Save();
            if (!string.IsNullOrEmpty(BaseUrl))
            {
                authPausedDestinations.Remove(BaseUrl);
                destinationRetryAfter.Remove(BaseUrl);
                RecoverAuthFailuresForDestination(BaseUrl);
            }
            if (tokenChanged) authPausedDestinations.Clear();
            Notify("Destino guardado. No redirige partidas anteriores.");
            if (!string.IsNullOrEmpty(BaseUrl) && HasApiToken)
                RetryPendingIfReady();
            return true;
        }

        private void RecoverAuthFailuresForDestination(string destination)
        {
            if (Store == null || string.IsNullOrEmpty(destination)) return;
            try
            {
                foreach (string path in Store.Reports())
                {
                    if (ActiveReport == path) continue;
                    var record = Store.Read(path);
                    bool updated = false;
                    foreach (var delivery in record.deliveries)
                    {
                        if (delivery.destination == destination &&
                            delivery.status == "rejected" &&
                            !string.IsNullOrEmpty(delivery.lastError) &&
                            (delivery.lastError.StartsWith("HTTP 401", StringComparison.Ordinal) ||
                             delivery.lastError.StartsWith("HTTP 403", StringComparison.Ordinal)))
                        {
                            delivery.status = "pending";
                            updated = true;
                        }
                    }
                    if (updated) Store.Write(path, record);
                }
            }
            catch (Exception ex) { Debug.LogWarning("[Telemetry] " + ex.Message); }
        }

        public void TrackSaved(string path)
        {
            try
            {
                Store.Register(path, BaseUrl);
                var record = Store.Read(path);
                var delivery = record.deliveries.Find(item => item.status == "pending" && item.destination == record.originalDestination);
                Notify("Partida guardada localmente.");
                if (delivery != null)
                {
                    bool online = HasNetworkConnectivity();
                    if (!online) wasOnline = false;
                    if (!online || IsDestinationInCooldown(delivery.destination))
                        Notify("Partida pendiente. Se reintentará automáticamente al recuperar conexión.");
                    else if (IsDestinationPausedForAuth(delivery.destination))
                        Notify("Partida pendiente. Configurá o actualizá el Token QA para reintentar.");
                    else
                    {
                        Enqueue(path, delivery.destination);
                        RetryPendingIfReady();
                    }
                }
            }
            catch (Exception ex) { Notify("Reporte guardado, estado pendiente de reparar: " + ex.Message); }
        }

        // Explicit action: bind legacy/unassigned reports or retry only this destination.
        public void SendPending()
        {
            if (string.IsNullOrEmpty(BaseUrl)) { Notify("Configurá primero el destino."); return; }
            try
            {
                destinationRetryAfter.Remove(BaseUrl);
                authPausedDestinations.Remove(BaseUrl);
                foreach (string path in Store.Reports())
                {
                    if (ActiveReport == path) continue;
                    var record = Store.Read(path);
                    if (string.IsNullOrEmpty(record.originalDestination) && record.deliveries.Count == 0)
                        record.originalDestination = BaseUrl;
                    if (record.originalDestination != BaseUrl &&
                        !record.deliveries.Exists(item => item.destination == BaseUrl)) continue;
                    var delivery = SessionDeliveryStore.GetOrAdd(record, BaseUrl);
                    if (delivery.status == "delivered") continue;
                    delivery.status = "pending";
                    Store.Write(path, record);
                    Enqueue(path, BaseUrl);
                }
                Notify("Pendientes habilitados para el destino seleccionado.");
            }
            catch (Exception ex) { Notify(ex.Message); }
        }

        public void SendSelected(string path)
        {
            if (ActiveReport == path || string.IsNullOrEmpty(BaseUrl)) return;
            try
            {
                var record = Store.Read(path);
                var delivery = SessionDeliveryStore.GetOrAdd(record, BaseUrl);
                delivery.status = "pending";
                if (string.IsNullOrEmpty(record.originalDestination)) record.originalDestination = BaseUrl;
                Store.Write(path, record);
                destinationRetryAfter.Remove(BaseUrl);
                authPausedDestinations.Remove(BaseUrl);
                Enqueue(path, BaseUrl);
                Notify("Envío solicitado al destino seleccionado; runId conservado.");
            }
            catch (Exception ex) { Notify(ex.Message); }
        }

        public void Delete(string path)
        {
            if (ActiveReport == path) { Notify("No se puede borrar durante el envío."); return; }
            try { Store.Delete(path); Notify("Copia local eliminada. No elimina datos del servidor."); }
            catch (Exception ex) { Notify(ex.Message); }
        }

        public void TestConnection() => TestConnection(BaseUrl);
        public void TestConnection(string value)
        {
            if (localPlaytest) return;
            if (healthCheck) return;
            ConnectionTestUrl = value ?? "";
            ConnectionTestSucceeded = null;
            if (!TryNormalize(value, out string destination, out string error) || string.IsNullOrEmpty(destination))
            {
                ConnectionTestMessage = "Sin conexión: " + (error ?? "ingresá una dirección.");
                ConnectionTestSucceeded = false; Changed?.Invoke(); return;
            }
            StartCoroutine(Health(destination));
        }
        private IEnumerator Health(string destination)
        {
            healthCheck = true;
            ConnectionTestMessage = "Probando conexión…";
            Changed?.Invoke();
            using (var request = UnityWebRequest.Get(destination + "/api/health"))
            {
                request.timeout = 15;
                request.redirectLimit = 0;
                var operation = BeginRequest(request, out string failure);
                if (operation != null) yield return operation;
                ConnectionTestSucceeded = operation != null && request.result == UnityWebRequest.Result.Success;
                ConnectionTestMessage = ConnectionTestSucceeded == true
                    ? (HasApiToken ? "Conexión exitosa · Token QA listo." : "Conexión exitosa (falta guardar Token QA para enviar).")
                    : "No se pudo conectar. HTTP " + request.responseCode + " · " + (failure ?? request.error);
            }
            healthCheck = false;
            Changed?.Invoke();
        }

        private void Enqueue(string path, string destination)
        {
            if (localPlaytest) return;
            if (string.IsNullOrEmpty(destination) || IsDestinationBlocked(destination)) return;
            var request = new DeliveryRequest { path = path, destination = destination };
            if (!queued.Add(request.Key)) return;
            requests.Enqueue(request);
            if (draining) return;
            draining = true;
            StartCoroutine(Drain());
        }

        // Finite work queue: startup, a new report, lifecycle resume or an explicit manual action.
        // Transient failures apply a per-destination cooldown to avoid request spam.
        private IEnumerator Drain()
        {
            while (requests.Count > 0)
            {
                var work = requests.Dequeue();
                SessionDeliveryRecord record = null;
                SessionDelivery delivery = null;
                if (!IsDestinationBlocked(work.destination) && File.Exists(work.path))
                {
                    try
                    {
                        record = Store.Read(work.path);
                        delivery = record.deliveries.Find(item => item.destination == work.destination && item.status == "pending");
                    }
                    catch (Exception ex) { Notify("No se pudo leer la partida: " + ex.Message); }
                }
                if (delivery != null) yield return Upload(work.path, record, delivery);
                queued.Remove(work.Key);
            }
            draining = false;
        }

        private IEnumerator Upload(string path, SessionDeliveryRecord record, SessionDelivery delivery)
        {
            byte[] payload = null;
            try
            {
                var info = new FileInfo(path);
                if (!info.Exists) throw new FileNotFoundException("No se encontró el archivo de la partida.", path);
                if (info.Length > MaximumRawReportFileBytes) throw new IOException(CurrentOversizedError);
                byte[] rawBytes = File.ReadAllBytes(path);
                byte[] compacted = CompactJsonUtf8(rawBytes);
                if (compacted.Length > MaximumPayloadBytes) throw new IOException(CurrentOversizedError);
                var report = JsonUtility.FromJson<SessionReport>(Encoding.UTF8.GetString(compacted));
                if (report?.metadata?.runId != record.runId || report?.summary == null || report?.events == null)
                    throw new IOException("Reporte incompleto o runId inconsistente.");
                if (!TryNormalize(delivery.destination, out _, out string error) || string.IsNullOrEmpty(delivery.destination))
                    throw new IOException(error ?? "Destino vacío.");
                payload = compacted;
                delivery.attempts++;
                // Persist before network; a killed APK safely retries the same payload.
                Store.Write(path, record);
            }
            catch (Exception ex)
            {
                delivery.status = "rejected"; delivery.lastError = ex.Message;
                TryWrite(path, record); Notify(ex.Message); payload = null;
            }
            if (payload == null) yield break;
            ActiveReport = path;
            Notify("Enviando " + record.runId);
            using (var request = new UnityWebRequest(delivery.destination + SessionsRoute, "POST"))
            {
                request.uploadHandler = new UploadHandlerRaw(payload);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");
                if (HasApiToken)
                    request.SetRequestHeader("Authorization", "Bearer " + ApiToken);
                request.timeout = SessionsPostTimeoutSeconds;
                // Keep redirects disabled for POST security (avoids body drop or cross-host leakage).
                // Production DefaultBaseUrl must point to the canonical non-redirecting HTTPS origin.
                request.redirectLimit = 0;
                var operation = BeginRequest(request, out string failure);
                if (operation != null) yield return operation;
                Receipt receipt = null;
                if (request.result == UnityWebRequest.Result.Success)
                    try { receipt = JsonUtility.FromJson<Receipt>(request.downloadHandler.text); }
                    catch (Exception) { /* A non-JSON success is not an acknowledgement. */ }
                bool confirmed = receipt != null && receipt.runId == record.runId &&
                    ((request.responseCode == 201 && receipt.status == "created") ||
                     (request.responseCode == 200 && receipt.status == "already_exists"));
                if (confirmed)
                {
                    delivery.status = "delivered";
                    delivery.deliveredAtUtc = DateTime.UtcNow.ToString("O");
                    delivery.lastError = "";
                    destinationRetryAfter.Remove(delivery.destination);
                    authPausedDestinations.Remove(delivery.destination);
                }
                else
                {
                    long code = request.responseCode;
                    if (IsAuthFailure(code))
                    {
                        // Keep report pending locally (not permanently rejected) while pausing automatic
                        // retries for this destination until the QA token is updated or manually retried.
                        delivery.status = !string.IsNullOrEmpty(delivery.deliveredAtUtc) ? "delivered" : "pending";
                        delivery.lastError = "HTTP " + code + ": Token QA ausente o inválido. Actualizá el token para reintentar.";
                        authPausedDestinations.Add(delivery.destination);
                    }
                    else
                    {
                        bool retry = IsTransientFailure(code);
                        delivery.status = !string.IsNullOrEmpty(delivery.deliveredAtUtc) ? "delivered" : retry ? "pending" : "rejected";
                        delivery.lastError = "HTTP " + code + ": " +
                            (failure ?? request.error ?? "Respuesta sin confirmación válida para este runId.");
                        if (retry)
                        {
                            float cooldownSeconds = ResolveRetryCooldownSeconds(code, request.GetResponseHeader("Retry-After"));
                            destinationRetryAfter[delivery.destination] = Time.realtimeSinceStartup + cooldownSeconds;
                            if (!HasNetworkConnectivity()) wasOnline = false;
                        }
                    }
                }
                TryWrite(path, record);
            }
            ActiveReport = null;
            int remainingCooldown = RemainingCooldownSeconds(delivery.destination);
            Notify(delivery.status == "delivered" && string.IsNullOrEmpty(delivery.lastError)
                ? "Entrega confirmada: " + record.runId : delivery.lastError +
                  (remainingCooldown > 0
                      ? $" · Destino en pausa ({remainingCooldown} s) o hasta recuperar conexión." : ""));
        }

        /// <summary>
        /// Strips insignificant RFC 8259 whitespace outside JSON string literals in-memory
        /// without modifying the file on disk, altering field order, adding default fields,
        /// or changing string/number values across any historical schemaVersion.
        /// </summary>
        public static byte[] CompactJsonUtf8(byte[] utf8Json)
        {
            if (utf8Json == null || utf8Json.Length == 0) return Array.Empty<byte>();
            int compactedLength = CountCompactedJsonBytes(utf8Json);
            if (compactedLength == utf8Json.Length && !HasUtf8Bom(utf8Json))
                return utf8Json;

            byte[] output = new byte[compactedLength];
            int start = HasUtf8Bom(utf8Json) ? 3 : 0;
            int writeIndex = 0;
            bool inString = false;
            bool escaped = false;
            for (int i = start; i < utf8Json.Length; i++)
            {
                byte b = utf8Json[i];
                if (inString)
                {
                    output[writeIndex++] = b;
                    if (escaped) escaped = false;
                    else if (b == (byte)'\\') escaped = true;
                    else if (b == (byte)'"') inString = false;
                }
                else if (!IsJsonWhitespace(b))
                {
                    output[writeIndex++] = b;
                    if (b == (byte)'"') inString = true;
                }
            }
            return output;
        }

        public static int CountCompactedJsonBytes(byte[] utf8Json)
        {
            if (utf8Json == null || utf8Json.Length == 0) return 0;
            int start = HasUtf8Bom(utf8Json) ? 3 : 0;
            int count = 0;
            bool inString = false;
            bool escaped = false;
            for (int i = start; i < utf8Json.Length; i++)
            {
                byte b = utf8Json[i];
                if (inString)
                {
                    count++;
                    if (escaped) escaped = false;
                    else if (b == (byte)'\\') escaped = true;
                    else if (b == (byte)'"') inString = false;
                }
                else if (!IsJsonWhitespace(b))
                {
                    count++;
                    if (b == (byte)'"') inString = true;
                }
            }
            return count;
        }

        private static bool HasUtf8Bom(byte[] bytes) =>
            bytes != null && bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF;

        private static bool IsJsonWhitespace(byte b) =>
            b == (byte)' ' || b == (byte)'\t' || b == (byte)'\r' || b == (byte)'\n';

        public static float ResolveRetryCooldownSeconds(long responseCode, string retryAfterHeader)
        {
            if ((responseCode == 429 || responseCode == 503) && !string.IsNullOrWhiteSpace(retryAfterHeader) &&
                int.TryParse(retryAfterHeader.Trim(), out int retryAfterSeconds) && retryAfterSeconds > 0)
            {
                return Mathf.Clamp(retryAfterSeconds, RetryCooldownSeconds, MaxRetryCooldownSeconds);
            }
            return RetryCooldownSeconds;
        }

        private bool IsDestinationBlocked(string destination) =>
            IsDestinationInCooldown(destination) || IsDestinationPausedForAuth(destination);

        private bool IsDestinationPausedForAuth(string destination) =>
            !string.IsNullOrEmpty(destination) && authPausedDestinations.Contains(destination);

        private bool IsDestinationInCooldown(string destination) =>
            !string.IsNullOrEmpty(destination) &&
            destinationRetryAfter.TryGetValue(destination, out float retryAt) &&
            Time.realtimeSinceStartup < retryAt;

        private int RemainingCooldownSeconds(string destination) =>
            !string.IsNullOrEmpty(destination) &&
            destinationRetryAfter.TryGetValue(destination, out float retryAt) &&
            Time.realtimeSinceStartup < retryAt
                ? Mathf.Max(1, Mathf.CeilToInt(retryAt - Time.realtimeSinceStartup))
                : 0;

        private static bool HasNetworkConnectivity() =>
            Application.internetReachability != NetworkReachability.NotReachable;

        private static bool IsAuthFailure(long responseCode) =>
            responseCode == 401 || responseCode == 403;

        private static bool IsTransientFailure(long responseCode) =>
            responseCode == 0 || responseCode == 408 || responseCode == 429 || responseCode >= 500;

        private void TryWrite(string path, SessionDeliveryRecord record)
        {
            try { Store.Write(path, record); }
            catch (Exception ex) { Debug.LogError("[Telemetry] No se pudo guardar recibo: " + ex.Message); }
        }
        private static UnityWebRequestAsyncOperation BeginRequest(UnityWebRequest request, out string error)
        {
            error = null;
            try { return request.SendWebRequest(); }
            catch (Exception ex) { error = ex.Message; return null; }
        }
        private void Notify(string message) { LastMessage = message; Changed?.Invoke(); }
    }
}
