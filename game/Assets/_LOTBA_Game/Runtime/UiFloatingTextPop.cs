using TMPro;
using UnityEngine;

namespace Lotba.Game
{
    /// <summary>
    /// Decoupled presentation-only floating text effect:
    /// starts large, rises upward, shrinks, and fades out. Uses an isolated material instance for its outline
    /// so shared TMP font materials are never modified.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class UiFloatingTextPop : MonoBehaviour
    {
        [SerializeField] private RectTransform motionTarget;
        [SerializeField] private TMP_Text label;
        [SerializeField, Min(.1f)] private float duration = .85f;
        [SerializeField] private float riseDistance = 54f;
        [SerializeField, Min(.2f)] private float startScale = 1.25f;
        [SerializeField, Min(.2f)] private float endScale = .72f;
        [SerializeField, Range(0f, .9f)] private float fadeStartNormalized = .3f;
        [SerializeField] private Color outlineColor = new Color32(0x14, 0x14, 0x14, 0xFF);
        [SerializeField, Range(0f, 1f)] private float outlineWidth = .30f;

        private bool captured;
        private Vector2 restingPosition;
        private Vector3 restingScale;
        private Color baseColor, activeColor;
        private Material isolatedMaterial;
        private float elapsed = float.PositiveInfinity;

        private void Awake()
        {
            CaptureRestingState();
            if (elapsed >= duration) HideImmediate();
        }

        private void CaptureRestingState()
        {
            if (captured) return;
            captured = true;
            if (motionTarget == null) motionTarget = transform as RectTransform;
            if (motionTarget != null)
            {
                restingPosition = motionTarget.anchoredPosition;
                restingScale = motionTarget.localScale;
            }
            if (label != null) baseColor = activeColor = label.color;
        }

        private void EnsureIsolatedOutline()
        {
            if (isolatedMaterial != null || label == null || !label.gameObject.activeInHierarchy) return;
            if (label.fontSharedMaterial == null) return;
            isolatedMaterial = new Material(label.fontSharedMaterial);
            isolatedMaterial.EnableKeyword("OUTLINE_ON");
            isolatedMaterial.SetColor(ShaderUtilities.ID_OutlineColor, outlineColor);
            isolatedMaterial.SetFloat(ShaderUtilities.ID_OutlineWidth, outlineWidth);
            label.fontMaterial = isolatedMaterial;
        }

        public void Trigger() => Trigger(null, null);

        public void Trigger(string customText, Color? colorOverride = null)
        {
            CaptureRestingState();
            elapsed = 0f;
            activeColor = colorOverride ?? baseColor;
            if (label != null && !string.IsNullOrEmpty(customText))
                label.text = customText;
            gameObject.SetActive(true);
            EnsureIsolatedOutline();
            ApplyFrame();
        }

        public void HideImmediate()
        {
            CaptureRestingState();
            elapsed = float.PositiveInfinity;
            RestoreRestingState();
            gameObject.SetActive(false);
        }

        private void Update()
        {
            if (elapsed >= duration) return;
            elapsed += Time.unscaledDeltaTime;
            if (elapsed >= duration)
            {
                HideImmediate();
                return;
            }
            ApplyFrame();
        }

        private void ApplyFrame()
        {
            float t = Mathf.Clamp01(elapsed / Mathf.Max(.01f, duration));
            float easeOut = 1f - (1f - t) * (1f - t);
            if (motionTarget != null)
            {
                motionTarget.anchoredPosition = restingPosition + Vector2.up * (riseDistance * easeOut);
                motionTarget.localScale = restingScale * Mathf.Lerp(startScale, endScale, easeOut);
            }
            if (label != null)
            {
                float alpha = t < fadeStartNormalized
                    ? 1f
                    : 1f - Mathf.SmoothStep(0f, 1f, (t - fadeStartNormalized) / Mathf.Max(.01f, 1f - fadeStartNormalized));
                Color c = activeColor;
                c.a *= alpha;
                label.color = c;
            }
        }

        private void RestoreRestingState()
        {
            if (motionTarget != null)
            {
                motionTarget.anchoredPosition = restingPosition;
                motionTarget.localScale = restingScale;
            }
            if (label != null) label.color = baseColor;
        }

        private void OnDestroy()
        {
            if (isolatedMaterial != null)
            {
                Destroy(isolatedMaterial);
                isolatedMaterial = null;
            }
        }
    }
}
