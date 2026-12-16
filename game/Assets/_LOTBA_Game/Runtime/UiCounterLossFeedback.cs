using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Lotba.Game
{
    /// <summary>
    /// Decoupled presentation-only damage feedback for a HUD counter:
    /// flashes the counter fill/border red with a quick hit-shake and spawns a rising, fading red loss indicator below it.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class UiCounterLossFeedback : MonoBehaviour
    {
        [Header("Referencias")]
        [SerializeField] private RectTransform shakeTarget;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Image borderImage;
        [SerializeField] private RectTransform floatingRoot;
        [SerializeField] private CanvasGroup floatingCanvasGroup;
        [SerializeField] private TMP_Text floatingText;

        [Header("Efecto de golpe en el cartel")]
        [SerializeField] private Color hitFillColor = new Color32(0x7A, 0x08, 0x12, 0xFF);
        [SerializeField] private Color hitBorderColor = new Color32(0xFC, 0x3D, 0x24, 0xFF);
        [SerializeField, Min(.05f)] private float hitDuration = .38f;
        [SerializeField, Range(0f, 16f)] private float shakeAmplitude = 6f;
        [SerializeField, Min(1f)] private float shakeFrequency = 44f;
        [SerializeField, Range(0f, .2f)] private float punchScale = .08f;

        [Header("Texto flotante de pérdida")]
        [SerializeField] private string suffix = "";
        [SerializeField] private Color lossTextColor = new Color32(0xFC, 0x3D, 0x24, 0xFF);
        [SerializeField] private Color lossOutlineColor = new Color32(0x14, 0x14, 0x14, 0xFF);
        [SerializeField, Range(0f, 1f)] private float lossOutlineWidth = .28f;
        [SerializeField, Min(.1f)] private float floatDuration = .58f;
        [SerializeField] private float riseDistance = 38f;
        [SerializeField, Min(.5f)] private float startScale = 1.24f;
        [SerializeField, Min(.5f)] private float endScale = .95f;

        private bool captured, outlineApplied;
        private Color restFillColor, restBorderColor;
        private Vector2 restShakePos, restFloatPos;
        private Vector3 restShakeScale;
        private float hitElapsed = float.PositiveInfinity;
        private float floatElapsed = float.PositiveInfinity;

        private RectTransform ActiveFloatRoot => floatingRoot != null ? floatingRoot : (floatingText != null ? floatingText.rectTransform : null);

        private void Awake()
        {
            CaptureRestingState();
            ResetImmediate();
        }

        private void CaptureRestingState()
        {
            if (captured) return;
            captured = true;
            if (shakeTarget == null) shakeTarget = transform as RectTransform;
            if (shakeTarget != null)
            {
                restShakePos = shakeTarget.anchoredPosition;
                restShakeScale = shakeTarget.localScale;
            }
            if (backgroundImage != null) restFillColor = backgroundImage.color;
            if (borderImage != null) restBorderColor = borderImage.color;
            var root = ActiveFloatRoot;
            if (root != null) restFloatPos = root.anchoredPosition;
        }

        private void ApplyOutlineIfReady()
        {
            if (outlineApplied || floatingText == null || !floatingText.gameObject.activeInHierarchy) return;
            if (floatingText.fontSharedMaterial == null) return;
            floatingText.outlineColor = lossOutlineColor;
            floatingText.outlineWidth = lossOutlineWidth;
            if (floatingText.fontMaterial != null)
                floatingText.fontMaterial.EnableKeyword("OUTLINE_ON");
            outlineApplied = true;
        }

        public void TriggerLoss(long amount)
        {
            if (amount <= 0) return;
            CaptureRestingState();
            hitElapsed = 0f;
            floatElapsed = 0f;

            var root = ActiveFloatRoot;
            if (root != null)
            {
                root.gameObject.SetActive(true);
                root.anchoredPosition = restFloatPos;
                root.localScale = Vector3.one * startScale;
                root.SetAsLastSibling();
            }
            if (floatingCanvasGroup != null) floatingCanvasGroup.alpha = 1f;
            if (floatingText != null)
            {
                ApplyOutlineIfReady();
                floatingText.text = $"-{amount}{suffix}";
                floatingText.color = lossTextColor;
            }

            ApplyFrame();
        }

        public void ResetImmediate()
        {
            CaptureRestingState();
            hitElapsed = float.PositiveInfinity;
            floatElapsed = float.PositiveInfinity;
            RestoreHitState();
            var root = ActiveFloatRoot;
            if (root != null)
            {
                root.anchoredPosition = restFloatPos;
                root.localScale = Vector3.one;
                if (floatingCanvasGroup != null) floatingCanvasGroup.alpha = 0f;
                root.gameObject.SetActive(false);
            }
        }

        private void Update()
        {
            if (hitElapsed >= hitDuration && floatElapsed >= floatDuration) return;
            float dt = Time.unscaledDeltaTime;
            if (hitElapsed < hitDuration) hitElapsed += dt;
            if (floatElapsed < floatDuration) floatElapsed += dt;
            ApplyFrame();
        }

        private void ApplyFrame()
        {
            if (hitElapsed < hitDuration)
            {
                float t = Mathf.Clamp01(hitElapsed / Mathf.Max(.01f, hitDuration));
                float colorBlend = t < .22f ? 1f : 1f - Mathf.SmoothStep(0f, 1f, (t - .22f) / .78f);
                if (backgroundImage != null)
                    backgroundImage.color = Color.Lerp(restFillColor, hitFillColor, colorBlend);
                if (borderImage != null)
                    borderImage.color = Color.Lerp(restBorderColor, hitBorderColor, colorBlend);

                if (shakeTarget != null)
                {
                    float decay = (1f - t) * (1f - t);
                    float offsetX = Mathf.Sin(hitElapsed * shakeFrequency) * shakeAmplitude * decay;
                    float scaleBoost = Mathf.Sin(Mathf.Min(1f, t * 2.5f) * Mathf.PI) * punchScale;
                    shakeTarget.anchoredPosition = restShakePos + new Vector2(offsetX, 0f);
                    shakeTarget.localScale = restShakeScale * (1f + scaleBoost);
                }
            }
            else
            {
                RestoreHitState();
            }

            var root = ActiveFloatRoot;
            if (root != null && root.gameObject.activeSelf)
            {
                if (floatElapsed < floatDuration)
                {
                    float t = Mathf.Clamp01(floatElapsed / Mathf.Max(.01f, floatDuration));
                    float easeOut = 1f - (1f - t) * (1f - t);
                    root.anchoredPosition = restFloatPos + Vector2.up * (riseDistance * easeOut);
                    root.localScale = Vector3.one * Mathf.Lerp(startScale, endScale, easeOut);
                    float alpha = t < .35f ? 1f : 1f - Mathf.SmoothStep(0f, 1f, (t - .35f) / .65f);
                    if (floatingCanvasGroup != null)
                    {
                        floatingCanvasGroup.alpha = alpha;
                    }
                    else if (floatingText != null)
                    {
                        Color c = lossTextColor;
                        c.a *= alpha;
                        floatingText.color = c;
                    }
                }
                else
                {
                    root.anchoredPosition = restFloatPos;
                    root.localScale = Vector3.one;
                    if (floatingCanvasGroup != null) floatingCanvasGroup.alpha = 0f;
                    root.gameObject.SetActive(false);
                }
            }
        }

        private void RestoreHitState()
        {
            if (backgroundImage != null) backgroundImage.color = restFillColor;
            if (borderImage != null) borderImage.color = restBorderColor;
            if (shakeTarget != null)
            {
                shakeTarget.anchoredPosition = restShakePos;
                shakeTarget.localScale = restShakeScale;
            }
        }

        private void OnDisable() => RestoreHitState();
    }
}
