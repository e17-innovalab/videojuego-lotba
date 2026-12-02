using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Lotba.Game.Editor
{
    /// <summary>
    /// Writes or clears an untracked Resources token file (ignored by Git) so an internal
    /// QA APK can optionally ship with TELEMETRY_API_TOKEN preconfigured without committing secrets.
    /// </summary>
    public sealed class TelemetryQaTokenWindow : EditorWindow
    {
        private const string ResourcesFolder = "Assets/_LOTBA_Game/Resources";
        private const string AssetPath = ResourcesFolder + "/" + SessionReportTransport.BundledTokenResourceName + ".txt";

        private string draftToken = "";
        private string feedback = "";
        private MessageType feedbackType = MessageType.Info;

        [MenuItem("LOTBA/QA telemetry token...")]
        public static void OpenWindow()
        {
            var window = GetWindow<TelemetryQaTokenWindow>(true, "LOTBA · Token QA (Build)");
            window.minSize = new Vector2(460f, 220f);
            window.LoadExistingState();
            window.Show();
        }

        private void OnEnable() => LoadExistingState();

        private void LoadExistingState()
        {
            if (File.Exists(AssetPath))
            {
                string raw = File.ReadAllText(AssetPath, Encoding.UTF8);
                SessionReportTransport.TryNormalizeToken(raw, out draftToken, out _);
                feedback = "Hay un Token QA local listo para incluirse en el próximo APK (ignorado por Git).";
                feedbackType = MessageType.Info;
            }
            else
            {
                draftToken = "";
                feedback = "Sin token local pre-cargado. Podés guardarlo acá antes del Build o ingresarlo luego desde Herramientas de desarrollo en Android.";
                feedbackType = MessageType.None;
            }
        }

        private void OnGUI()
        {
            EditorGUILayout.Space(8f);
            EditorGUILayout.LabelField("URL base por defecto", SessionReportTransport.DefaultBaseUrl);
            EditorGUILayout.LabelField("Archivo local (fuera de Git)", AssetPath);
            EditorGUILayout.Space(6f);

            draftToken = EditorGUILayout.PasswordField("Token QA (Bearer)", draftToken ?? "");

            EditorGUILayout.Space(8f);
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Guardar local para Build", GUILayout.Height(28f)))
                    SaveLocalToken();

                using (new EditorGUI.DisabledScope(!File.Exists(AssetPath)))
                {
                    if (GUILayout.Button("Eliminar token local", GUILayout.Height(28f)))
                        ClearLocalToken();
                }
            }

            if (!string.IsNullOrEmpty(feedback))
            {
                EditorGUILayout.Space(8f);
                EditorGUILayout.HelpBox(feedback, feedbackType);
            }
        }

        private void SaveLocalToken()
        {
            if (!SessionReportTransport.TryNormalizeToken(draftToken, out string normalized, out string error) ||
                string.IsNullOrEmpty(normalized))
            {
                feedback = error ?? "Ingresá un token no vacío (o usá 'Eliminar token local').";
                feedbackType = MessageType.Warning;
                return;
            }

            Directory.CreateDirectory(ResourcesFolder);
            File.WriteAllText(AssetPath, normalized, new UTF8Encoding(false));
            draftToken = normalized;
            AssetDatabase.Refresh();
            feedback = "Token QA guardado localmente fuera de Git. El próximo APK lo cargará automáticamente.";
            feedbackType = MessageType.Info;
        }

        private void ClearLocalToken()
        {
            if (File.Exists(AssetPath))
                AssetDatabase.DeleteAsset(AssetPath);
            if (Directory.Exists(ResourcesFolder) &&
                Directory.GetFiles(ResourcesFolder).Length == 0 &&
                Directory.GetDirectories(ResourcesFolder).Length == 0)
            {
                AssetDatabase.DeleteAsset(ResourcesFolder);
            }
            draftToken = "";
            AssetDatabase.Refresh();
            feedback = "Token QA local eliminado.";
            feedbackType = MessageType.Info;
        }
    }
}
