using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

namespace Lotba.Game
{
    public sealed class AndroidUpdateNotice : MonoBehaviour
    {
        [SerializeField] private string manifestUrl;
        [SerializeField, Min(1)] private int timeoutSeconds = 5;
        [SerializeField] private UnityEngine.UI.Button updateButton;

        private bool checkedForUpdate;
        private string downloadUrl;

        [Serializable]
        private sealed class ReleaseManifest
        {
            public int versionCode;
            public string downloadUrl;
        }

        private void Awake()
        {
            if (updateButton == null) return;
            updateButton.gameObject.SetActive(false);
            updateButton.onClick.AddListener(OpenDownload);
        }

        private void OnEnable()
        {
            if (checkedForUpdate || updateButton == null || !IsHttpsUrl(manifestUrl)) return;

            int installedVersion = InstalledVersionCode();
            if (installedVersion > 0) StartCoroutine(CheckForUpdate(installedVersion));
        }

        private IEnumerator CheckForUpdate(int installedVersion)
        {
            using var request = UnityWebRequest.Get(manifestUrl);
            request.timeout = Mathf.Max(1, timeoutSeconds);
            yield return request.SendWebRequest();

            checkedForUpdate = true;
            if (request.result != UnityWebRequest.Result.Success) yield break;

            downloadUrl = FindUpdate(request.downloadHandler.text, installedVersion);
            updateButton.gameObject.SetActive(downloadUrl != null);
        }

        private static string FindUpdate(string json, int installedVersion)
        {
            try
            {
                var release = JsonUtility.FromJson<ReleaseManifest>(json);
                if (release != null && release.versionCode > installedVersion && IsHttpsUrl(release.downloadUrl))
                    return release.downloadUrl;
            }
            catch (ArgumentException)
            {
                // An invalid manifest is equivalent to no update offer.
            }

            return null;
        }

        private void OpenDownload()
        {
            if (downloadUrl != null) Application.OpenURL(downloadUrl);
        }

        private static bool IsHttpsUrl(string value) =>
            Uri.TryCreate(value, UriKind.Absolute, out var uri) &&
            uri.Scheme == Uri.UriSchemeHttps && uri.Host.Length > 0;

        private static int InstalledVersionCode()
        {
#if UNITY_EDITOR
            return UnityEditor.PlayerSettings.Android.bundleVersionCode;
#elif UNITY_ANDROID
            try
            {
                using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                using var manager = activity.Call<AndroidJavaObject>("getPackageManager");
                using var package = manager.Call<AndroidJavaObject>("getPackageInfo", Application.identifier, 0);
                return package.Get<int>("versionCode");
            }
            catch (AndroidJavaException)
            {
                return 0;
            }
#else
            return 0;
#endif
        }
    }
}
