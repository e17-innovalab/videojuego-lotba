using UnityEngine;
#if UNITY_EDITOR || DEVELOPMENT_BUILD || LOTBA_DEVELOPMENT_TOOLS
using UnityEngine.InputSystem;
#endif

namespace Lotba.Game
{
    public sealed partial class GameHud
    {
        [SerializeField] private GameObject developmentLauncher, developmentOverlay;
        public event System.Action DevelopmentLauncherUnlocked;
#if UNITY_EDITOR || DEVELOPMENT_BUILD || LOTBA_DEVELOPMENT_TOOLS
        [SerializeField] private DevelopmentToolsPanel developmentTools;
        private const int DevelopmentUnlockTaps = 7;
        private const float DevelopmentUnlockWindow = 5f;
        private int developmentTapCount;
        private float developmentTapDeadline;
        private bool developmentUnlocked;

        public bool DevelopmentOpen => developmentTools != null && developmentTools.IsOpen;
        public void CloseDevelopment() => developmentTools?.Close();
        private void Start()
        {
            UpdateDevelopmentLauncher(false, false);
            if (developmentTools == null) return;
            developmentTools.Initialize(FindFirstObjectByType<SessionReportTransport>());
        }

        private void UpdateDevelopmentLauncher(bool ready, bool showReadyMenu)
        {
            if (developmentLauncher == null) return;
            if (!ready)
            {
                developmentUnlocked = false;
                developmentTapCount = 0;
            }
            else if (!showReadyMenu)
            {
                developmentTapCount = 0;
            }
            else if (!developmentUnlocked && developmentTools != null && !DevelopmentOpen &&
                buildVersion != null && buildVersion.isActiveAndEnabled)
            {
                var touch = Touchscreen.current?.primaryTouch;
                var mouse = Mouse.current;
                if (touch != null && touch.press.wasPressedThisFrame)
                    RegisterDevelopmentTap(touch.position.ReadValue());
                else if (mouse != null && mouse.leftButton.wasPressedThisFrame)
                    RegisterDevelopmentTap(mouse.position.ReadValue());
            }

            bool showLauncher = showReadyMenu && developmentUnlocked && developmentTools != null;
            if (developmentLauncher.activeSelf != showLauncher)
                developmentLauncher.SetActive(showLauncher);
        }

        private void RegisterDevelopmentTap(Vector2 position)
        {
            Canvas canvas = buildVersion.canvas;
            Camera camera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay
                ? canvas.worldCamera : null;
            if (!RectTransformUtility.RectangleContainsScreenPoint(buildVersion.rectTransform, position, camera))
            {
                developmentTapCount = 0;
                return;
            }

            float now = Time.unscaledTime;
            if (developmentTapCount == 0 || now > developmentTapDeadline)
            {
                developmentTapCount = 0;
                developmentTapDeadline = now + DevelopmentUnlockWindow;
            }

            if (developmentUnlocked || ++developmentTapCount < DevelopmentUnlockTaps) return;
            developmentUnlocked = true;
            developmentLauncher.SetActive(true);
            DevelopmentLauncherUnlocked?.Invoke();
        }
#else
        public bool DevelopmentOpen => false;
        public void CloseDevelopment() { }
        private void Start()
        {
            UpdateDevelopmentLauncher(false, false);
            if (developmentOverlay != null) developmentOverlay.SetActive(false);
        }

        private void UpdateDevelopmentLauncher(bool ready, bool showReadyMenu)
        {
            if (developmentLauncher != null && developmentLauncher.activeSelf)
                developmentLauncher.SetActive(false);
        }
#endif
    }
}
