#if UNITY_ANDROID && !UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.Networking;

namespace Lotba.Game
{
    /// <summary>Foreground app usage, independent of gameplay and run reports.</summary>
    public sealed class AppUsageTracker : MonoBehaviour
    {
        [Serializable]
        private sealed class Session
        {
            public int schemaVersion = 1, revision, versionCode, memoryMb, activeSeconds;
            public bool ended;
            public string sessionId, installationId, packageName, appVersion, model, os, gpu, quality, openedAt;
            public string locationStatus = "pending";
            public double latitude, longitude, accuracyMetres;
        }

        private const string InstallationKey = "Lotba.AppUsage.Installation";
        private const string LocationPromptKey = "Lotba.AppUsage.LocationPrompted";
        private const double CheckpointSeconds = 30;
        private const double SessionGapSeconds = 30 * 60;
        private static double Now => Time.realtimeSinceStartupAsDouble;
        private Session session;
        private string directory, endpoint, installationId;
        private double accumulated, resumedAt, pausedAt, nextCheckpoint, nextSend;
        private bool initialized, foreground, sending;
        private int retrySeconds = 15;

        public void Initialize(string usageEndpoint)
        {
            endpoint = usageEndpoint;
            directory = Path.Combine(Application.persistentDataPath, "app-usage-v1");
            installationId = PlayerPrefs.GetString(InstallationKey);
            if (!Guid.TryParseExact(installationId, "N", out _))
            {
                installationId = Guid.NewGuid().ToString("N");
                PlayerPrefs.SetString(InstallationKey, installationId);
                PlayerPrefs.Save();
            }
            initialized = foreground = true;
            OpenSession(Now);
        }

        private void OpenSession(double now)
        {
            resumedAt = now;
            nextCheckpoint = now + CheckpointSeconds;
            accumulated = 0;
            session = new Session
            {
                sessionId = Guid.NewGuid().ToString("N"),
                installationId = installationId,
                packageName = Application.identifier,
                appVersion = Application.version,
                versionCode = AndroidVersionCode(),
                model = Field(SystemInfo.deviceModel),
                os = Field(SystemInfo.operatingSystem),
                memoryMb = Mathf.Max(0, SystemInfo.systemMemorySize),
                gpu = Field(SystemInfo.graphicsDeviceName),
                quality = Field(QualitySettings.names[QualitySettings.GetQualityLevel()]),
                openedAt = DateTime.UtcNow.ToString("O")
            };
            Save(now);
            StartCoroutine(ReadLocation(session));
        }

        private void Update()
        {
            if (!initialized || !foreground) return;
            double now = Now;
            if (now >= nextCheckpoint)
            {
                Save(now);
                nextCheckpoint = now + CheckpointSeconds;
            }
            if (!sending && now >= nextSend && Application.internetReachability != NetworkReachability.NotReachable)
                StartCoroutine(SendQueued());
        }

        private void OnApplicationPause(bool paused)
        {
            if (!initialized || (paused ? !foreground : foreground)) return;
            double now = Now;
            if (paused)
            {
                accumulated += Math.Max(0, now - resumedAt);
                foreground = false;
                pausedAt = now;
                Save(now);
                return;
            }

            if (now - pausedAt >= SessionGapSeconds)
            {
                session.ended = true;
                Save(now);
                foreground = true;
                OpenSession(now);
            }
            else
            {
                resumedAt = now;
                foreground = true;
            }
        }

        private void OnApplicationQuit()
        {
            if (!initialized) return;
            session.ended = true;
            Save(Now);
        }

        private string EventPath => Path.Combine(directory, session.sessionId + ".json");

        private void Save(double now)
        {
            session.activeSeconds = (int)(accumulated + (foreground ? Math.Max(0, now - resumedAt) : 0));
            session.revision++;
            string path = EventPath;
            try
            {
                Directory.CreateDirectory(directory);
                string temporary = path + ".tmp";
                File.WriteAllText(temporary, JsonUtility.ToJson(session));
                if (File.Exists(path)) File.Replace(temporary, path, null);
                else File.Move(temporary, path);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        private IEnumerator SendQueued()
        {
            sending = true;
            string[] files = QueuedFiles();
            int sent = 0;
            foreach (string file in files)
            {
                if (!foreground || sent >= 10) break;
                string json = ReadFile(file);
                if (json == null) continue;
                using var request = new UnityWebRequest(endpoint, UnityWebRequest.kHttpVerbPOST);
                request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");
                request.timeout = 10;
                yield return request.SendWebRequest();
                if (request.result != UnityWebRequest.Result.Success && request.responseCode != 400)
                {
                    nextSend = Now + (request.responseCode == 429 ? 60 : retrySeconds);
                    retrySeconds = Math.Min(retrySeconds * 2, 300);
                    sending = false;
                    yield break;
                }
                DeleteIfUnchanged(file, json);
                sent++;
            }
            nextSend = Now + 15;
            retrySeconds = 15;
            sending = false;
        }

        private string[] QueuedFiles()
        {
            try { return Directory.Exists(directory) ? Directory.GetFiles(directory, "*.json") : Array.Empty<string>(); }
            catch (IOException) { return Array.Empty<string>(); }
            catch (UnauthorizedAccessException) { return Array.Empty<string>(); }
        }

        private static string ReadFile(string path)
        {
            try { return File.ReadAllText(path); }
            catch (IOException) { return null; }
            catch (UnauthorizedAccessException) { return null; }
        }

        private static void DeleteIfUnchanged(string path, string sent)
        {
            try { if (ReadFile(path) == sent) File.Delete(path); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        private IEnumerator ReadLocation(Session target)
        {
            if (!Permission.HasUserAuthorizedPermission(Permission.CoarseLocation) && PlayerPrefs.GetInt(LocationPromptKey) == 0)
            {
                PlayerPrefs.SetInt(LocationPromptKey, 1);
                PlayerPrefs.Save();
                Permission.RequestUserPermission(Permission.CoarseLocation);
                double deadline = Now + 20;
                while (Now < deadline && !Permission.HasUserAuthorizedPermission(Permission.CoarseLocation))
                    yield return null;
            }

            target.locationStatus = Permission.HasUserAuthorizedPermission(Permission.CoarseLocation)
                ? "unavailable" : "denied";
            if (session == target && foreground && target.locationStatus == "unavailable" && Input.location.isEnabledByUser)
            {
                Input.location.Start(1000f, 0f);
                double deadline = Now + 5;
                while (session == target && foreground && Now < deadline)
                {
                    yield return null;
                    if (Input.location.status == LocationServiceStatus.Failed) break;
                    if (Input.location.status != LocationServiceStatus.Running) continue;
                    LocationInfo fix = Input.location.lastData;
                    double age = DateTimeOffset.UtcNow.ToUnixTimeSeconds() - fix.timestamp;
                    if (age < -5 || age > 120 || fix.horizontalAccuracy <= 0) continue;
                    target.locationStatus = "available";
                    target.latitude = Math.Round(fix.latitude, 2);
                    target.longitude = Math.Round(fix.longitude, 2);
                    target.accuracyMetres = Math.Max(fix.horizontalAccuracy, 1000f);
                    break;
                }
                Input.location.Stop();
            }
            if (session == target) Save(Now);
        }

        private static string Field(string value) => value == null ? "" : value.Substring(0, Math.Min(value.Length, 160));

        private static int AndroidVersionCode()
        {
            try
            {
                using var unity = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var activity = unity.GetStatic<AndroidJavaObject>("currentActivity");
                using var manager = activity.Call<AndroidJavaObject>("getPackageManager");
                using var package = manager.Call<AndroidJavaObject>("getPackageInfo", Application.identifier, 0);
                return package.Get<int>("versionCode");
            }
            catch (AndroidJavaException) { return 0; }
        }
    }
}
#endif
