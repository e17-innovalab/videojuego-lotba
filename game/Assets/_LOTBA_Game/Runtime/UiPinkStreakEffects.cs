using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Lotba.Game
{
    /// <summary>
    /// Decoupled presentation-only progressive effects for pink gem streaks:
    /// tints the score text and counter border pink with escalating pulse/animation,
    /// displays the direct double-outlined pink multiplier text (growing + popping on every gem),
    /// and drives a turbo-style dual-spin pink glow whose intensity scales with streak.
    /// Uses isolated TMP material clones so shared font materials are never modified.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class UiPinkStreakEffects : MonoBehaviour
    {
        [Header("Referencias del puntaje")]
        [SerializeField] private RectTransform scoreBoxTarget;
        [SerializeField] private TMP_Text scoreLabel;
        [SerializeField] private Image scoreBackground;
        [SerializeField] private Image scoreBorder;

        [Header("Referencias del multiplicador (sin cajón)")]
        [SerializeField] private RectTransform multiplierRoot;
        [SerializeField] private TMP_Text multiplierLabel;
        [SerializeField] private TMP_Text multiplierOuterLabel;

        [Header("Glow giratorio tipo aceleración")]
        [SerializeField] private RectTransform glowRoot;
        [SerializeField] private RectTransform scoreGlowRoot;
        [SerializeField] private Image[] glowLayers;
        [SerializeField] private UiContinuousSpin[] glowSpins;

        [Header("Colores y doble outline")]
        [SerializeField] private Color pinkColor = new Color32(0xFF, 0x4F, 0xC3, 0xFF);
        [SerializeField] private Color hotPinkHighlight = new Color32(0xFF, 0xD6, 0xF0, 0xFF);
        [SerializeField] private Color scoreBoxPinkTint = new Color32(0x3B, 0x0A, 0x2B, 0xFF);
        [SerializeField] private Color innerOutlineColor = new Color32(0x14, 0x14, 0x14, 0xFF);
        [SerializeField, Range(0f, 1f)] private float innerOutlineWidth = .26f;
        [SerializeField] private Color outerOutlineColor = new Color32(0xFE, 0xFF, 0xF3, 0xFF);
        [SerializeField, Range(0f, 1f)] private float outerOutlineWidth = .52f;

        [Header("Latido del contenedor de puntos (con tope)")]
        [SerializeField, Range(0f, .1f)] private float minBoxBreathScale = .018f;
        [SerializeField, Range(0f, .12f)] private float maxBoxBreathScale = .055f;
        [SerializeField, Range(0f, .08f)] private float maxBoxPickupPop = .035f;

        [Header("Escalado por racha")]
        [SerializeField, Min(2)] private int maxIntensityStreak = 5;
        [SerializeField, Range(0f, .2f)] private float scaleStepPerStreak = .06f;
        [SerializeField, Range(1f, 2f)] private float maxMultiplierScale = 1.28f;
        [SerializeField, Range(0f, .6f)] private float pickupPopScale = .24f;
        [SerializeField, Min(.05f)] private float pickupPopDuration = .32f;
        [SerializeField, Range(0f, 15f)] private float minTiltDegrees = 2f;
        [SerializeField, Range(0f, 20f)] private float maxTiltDegrees = 8.5f;
        [SerializeField, Min(.5f)] private float minPulseHz = 2.2f;
        [SerializeField, Min(.5f)] private float maxPulseHz = 5.4f;
        [SerializeField, Range(0f, 1f)] private float minGlowAlpha = .35f;
        [SerializeField, Range(0f, 1f)] private float maxGlowAlpha = .95f;
        [SerializeField, Min(.3f)] private float minGlowScale = .75f;
        [SerializeField, Min(.3f)] private float maxGlowScale = 1.35f;

        private bool captured;
        private Color restScoreColor, restBackgroundColor, restBorderColor;
        private Vector3 restScoreBoxScale, restMultiplierScale, restGlowScale, restScoreGlowScale;
        private Material innerMat, outerMat;
        private int lastStreak, lastMultiplier = -1;
        private bool wasActive;
        private float popElapsed = float.PositiveInfinity;
        private float phase;

        private void Awake()
        {
            CaptureRestingState();
            ResetImmediate();
        }

        private void CaptureRestingState()
        {
            if (captured) return;
            captured = true;
            if (scoreBoxTarget != null) restScoreBoxScale = scoreBoxTarget.localScale;
            if (scoreLabel != null) restScoreColor = scoreLabel.color;
            if (scoreBackground != null) restBackgroundColor = scoreBackground.color;
            if (scoreBorder != null) restBorderColor = scoreBorder.color;
            if (multiplierRoot != null) restMultiplierScale = multiplierRoot.localScale;
            if (glowRoot != null) restGlowScale = glowRoot.localScale;
            if (scoreGlowRoot != null) restScoreGlowScale = scoreGlowRoot.localScale;
        }

        private void EnsureOutlines()
        {
            if (innerMat == null && multiplierLabel != null &&
                multiplierLabel.gameObject.activeInHierarchy && multiplierLabel.fontSharedMaterial != null)
            {
                innerMat = new Material(multiplierLabel.fontSharedMaterial);
                innerMat.EnableKeyword("OUTLINE_ON");
                innerMat.SetColor(ShaderUtilities.ID_OutlineColor, innerOutlineColor);
                innerMat.SetFloat(ShaderUtilities.ID_OutlineWidth, innerOutlineWidth);
                multiplierLabel.fontMaterial = innerMat;
            }
            if (outerMat == null && multiplierOuterLabel != null &&
                multiplierOuterLabel.gameObject.activeInHierarchy && multiplierOuterLabel.fontSharedMaterial != null)
            {
                outerMat = new Material(multiplierOuterLabel.fontSharedMaterial);
                outerMat.EnableKeyword("OUTLINE_ON");
                outerMat.SetColor(ShaderUtilities.ID_OutlineColor, outerOutlineColor);
                outerMat.SetFloat(ShaderUtilities.ID_OutlineWidth, outerOutlineWidth);
                multiplierOuterLabel.fontMaterial = outerMat;
            }
        }

        public void TriggerArrivalPop() => popElapsed = 0f;

        public void Render(int streak, int multiplier, bool visible, bool paused)
        {
            CaptureRestingState();
            bool active = visible && streak > 0;

            if (!active)
            {
                if (wasActive)
                {
                    wasActive = false;
                    RestoreScoreStyling();
                }
                lastStreak = 0;
                if (multiplierRoot != null && multiplierRoot.gameObject.activeSelf)
                    multiplierRoot.gameObject.SetActive(false);
                if (glowRoot != null && glowRoot.gameObject.activeSelf)
                    glowRoot.gameObject.SetActive(false);
                if (scoreGlowRoot != null && scoreGlowRoot.gameObject.activeSelf)
                    scoreGlowRoot.gameObject.SetActive(false);
                return;
            }

            wasActive = true;
            if (multiplierRoot != null && !multiplierRoot.gameObject.activeSelf)
                multiplierRoot.gameObject.SetActive(true);
            if (glowRoot != null && !glowRoot.gameObject.activeSelf)
                glowRoot.gameObject.SetActive(true);
            if (scoreGlowRoot != null && !scoreGlowRoot.gameObject.activeSelf)
                scoreGlowRoot.gameObject.SetActive(true);

            EnsureOutlines();

            if (streak > lastStreak)
                popElapsed = 0f;
            lastStreak = streak;

            if (lastMultiplier != multiplier)
            {
                lastMultiplier = multiplier;
                string text = $"×{multiplier}";
                if (multiplierLabel != null) multiplierLabel.text = text;
                if (multiplierOuterLabel != null) multiplierOuterLabel.text = text;
            }

            float intensity = Mathf.Clamp01((streak - 1) / (float)Mathf.Max(1, maxIntensityStreak - 1));
            float pulseHz = Mathf.Lerp(minPulseHz, maxPulseHz, intensity);

            if (!paused)
            {
                float dt = Time.unscaledDeltaTime;
                phase += dt * pulseHz * Mathf.PI * 2f;
                if (popElapsed < pickupPopDuration) popElapsed += dt;
            }

            if (glowSpins != null)
                for (int i = 0; i < glowSpins.Length; i++)
                    if (glowSpins[i] != null) glowSpins[i].Paused = paused;

            float wave = .5f - .5f * Mathf.Cos(phase);
            float pop = popElapsed < pickupPopDuration
                ? Mathf.Sin(Mathf.Clamp01(popElapsed / Mathf.Max(.01f, pickupPopDuration)) * Mathf.PI) * pickupPopScale
                : 0f;

            // Score text shifts to pink and shimmers hotter as streak grows.
            if (scoreLabel != null)
            {
                float highlight = wave * (.15f + .45f * intensity);
                scoreLabel.color = Color.Lerp(pinkColor, hotPinkHighlight, highlight);
            }

            // Score counter box background, border, pulse & subtle tilt escalate with streak.
            if (scoreBackground != null)
            {
                float bgBlend = (.35f + .65f * intensity) * (.75f + .25f * wave);
                scoreBackground.color = Color.Lerp(restBackgroundColor, scoreBoxPinkTint, bgBlend);
            }
            if (scoreBorder != null)
            {
                float borderFlash = wave * (.1f + .35f * intensity);
                scoreBorder.color = Color.Lerp(pinkColor, hotPinkHighlight, borderFlash);
            }
            if (scoreBoxTarget != null)
            {
                float heartbeat = Mathf.Pow(wave, 1.35f);
                float boxBreath = heartbeat * Mathf.Lerp(minBoxBreathScale, maxBoxBreathScale, intensity);
                float boxPop = Mathf.Min(maxBoxPickupPop, pop * .16f);
                float cappedScale = 1f + Mathf.Min(maxBoxBreathScale + maxBoxPickupPop, boxBreath + boxPop);
                scoreBoxTarget.localScale = restScoreBoxScale * cappedScale;
                scoreBoxTarget.localEulerAngles = Vector3.zero;
            }

            // Direct multiplier text grows per gem (capped so it never obscures gameplay), pops on pickup, and wiggles faster with intensity.
            if (multiplierRoot != null)
            {
                float streakGrowth = Mathf.Min(maxMultiplierScale, 1f + Mathf.Max(0, streak - 1) * scaleStepPerStreak);
                float breath = wave * (.025f + .055f * intensity);
                float tilt = Mathf.Sin(phase * .75f) * Mathf.Lerp(minTiltDegrees, maxTiltDegrees, intensity);
                float finalScale = Mathf.Min(maxMultiplierScale + pickupPopScale, streakGrowth + breath + pop);
                multiplierRoot.localScale = restMultiplierScale * finalScale;
                multiplierRoot.localEulerAngles = new Vector3(0f, 0f, tilt);
            }

            // Dual-spin pink glows scale and brighten with streak.
            float gScale = Mathf.Lerp(minGlowScale, maxGlowScale, intensity) + wave * (.08f + .12f * intensity) + pop * .5f;
            if (glowRoot != null)
                glowRoot.localScale = restGlowScale * gScale;
            if (scoreGlowRoot != null)
                scoreGlowRoot.localScale = restScoreGlowScale * gScale;
            if (glowLayers != null)
            {
                float baseAlpha = Mathf.Lerp(minGlowAlpha, maxGlowAlpha, intensity);
                for (int i = 0; i < glowLayers.Length; i++)
                {
                    if (glowLayers[i] == null) continue;
                    Color c = pinkColor;
                    c.a = baseAlpha * (i % 2 == 0 ? 1f : .78f);
                    glowLayers[i].color = c;
                }
            }
        }

        public void ResetImmediate()
        {
            CaptureRestingState();
            wasActive = false;
            lastStreak = 0;
            lastMultiplier = -1;
            popElapsed = float.PositiveInfinity;
            phase = 0f;
            RestoreScoreStyling();
            if (multiplierRoot != null)
            {
                multiplierRoot.localScale = restMultiplierScale;
                multiplierRoot.localEulerAngles = Vector3.zero;
                multiplierRoot.gameObject.SetActive(false);
            }
            if (glowRoot != null)
            {
                glowRoot.localScale = restGlowScale;
                glowRoot.gameObject.SetActive(false);
            }
            if (scoreGlowRoot != null)
            {
                scoreGlowRoot.localScale = restScoreGlowScale;
                scoreGlowRoot.gameObject.SetActive(false);
            }
        }

        private void RestoreScoreStyling()
        {
            if (scoreLabel != null) scoreLabel.color = restScoreColor;
            if (scoreBackground != null) scoreBackground.color = restBackgroundColor;
            if (scoreBorder != null) scoreBorder.color = restBorderColor;
            if (scoreBoxTarget != null)
            {
                scoreBoxTarget.localScale = restScoreBoxScale;
                scoreBoxTarget.localEulerAngles = Vector3.zero;
            }
        }

        private void OnDestroy()
        {
            if (innerMat != null) { Destroy(innerMat); innerMat = null; }
            if (outerMat != null) { Destroy(outerMat); outerMat = null; }
        }
    }
}
