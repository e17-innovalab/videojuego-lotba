using UnityEngine;

namespace Lotba.Game
{
    [System.Serializable]
    public sealed class RiskFeedbackSettings
    {
        public bool cameraPulse = true;
        [Min(SpeedGauge.OverloadKmh + 1f)] public float fullIntensityKmh = 110f;
        [Range(0f, 6f)] public float maximumFovOffset = 2f;
        [Range(0f, 6f)] public float overloadFramingDegrees = 4f;
        public bool nearMissCameraPull = true;
        [Range(0f, .35f)] public float nearMissPullMetres = .22f;
        public AnimationCurve heartbeat = new AnimationCurve(
            new Keyframe(0f, 0f), new Keyframe(.12f, 1f), new Keyframe(.25f, 0f),
            new Keyframe(.36f, .55f), new Keyframe(.52f, 0f), new Keyframe(1f, 0f));

        public bool chromaticAberration = true;
        [Range(0f, 120f)] public float chromaticShiftPixels = 120f;
        public bool laneChangeChromaticPulse = true;
        [Range(0f, 80f)] public float laneChangeChromaticPixels = 24f;
        [Range(.04f, .45f)] public float laneChangeChromaticSeconds = .20f;

        public bool vignette = true;
        [Range(0f, 1f)] public float vignetteOpacity = .75f;
        [Range(0f, 1.25f), Tooltip("Clear radius from screen center. Smaller values bring the vignette inward.")]
        public float vignetteRadius = .58f;
        public bool speedLines = true;
        public bool peripheralBlur = true;
        [Range(0f, 24f)] public float peripheralBlurPixels = 9f;
        [Range(.2f, .95f)] public float peripheralClearRadius = .7f;
        public bool peripheralWarp = true;
        [Range(0f, .12f), Tooltip("Curvatura máxima en los bordes durante la sobrecarga.")]
        public float peripheralWarpStrength = .04f;
        [Range(.2f, .95f), Tooltip("Radio central que conserva su forma original.")]
        public float peripheralWarpClearRadius = .65f;
        [Range(0f, 1f)] public float speedLineOpacity = 1f;
        public bool cameraSway = true;
        [Range(0f, 9f)] public float swayDegrees = 3f;
        [Range(.1f, 8f)] public float swayFrequency = 2f;
        [UnityEngine.Serialization.FormerlySerializedAs("wind")]
        public bool rainSound = true;
        [UnityEngine.Serialization.FormerlySerializedAs("windVolume")]
        [Range(0f, 1f)] public float rainVolume = .08f;
        public bool rainVisual = true;
        [Range(0f, 1f)] public float rainOpacity = .42f;

        public bool riderWobble = true;
        [Range(0f, 8f)] public float riderWobbleDegrees = 3f;
        [Range(.2f, 4f)] public float riderWobbleHz = 1.65f;
        public bool hearingFade = true;
        [Range(0f, .99f)] public float hearingFadeStart = .55f;
        [Range(.01f, 1f)] public float hearingFadeComplete = .80f;
        public bool distortMusic = true;
        [Range(0f, 1f)] public float musicDistortion = .65f;
        [UnityEngine.Serialization.FormerlySerializedAs("musicReduction")]
        [Range(0f, 1f)] public float raceAudioReduction = 1f;
        [Range(0f, .5f)] public float ringingVolume = .25f;

        public bool previewIntensity;
        [Range(0f, 1f)] public float intensityOverride;
#if UNITY_EDITOR
        [Header("Chromatic Aberration Preview")]
        public bool previewChromaticShift;
        [Range(0f, 512f)] public float previewChromaticShiftPixels = 120f;
#endif
    }
}
