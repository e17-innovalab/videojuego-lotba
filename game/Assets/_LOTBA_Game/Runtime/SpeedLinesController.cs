using UnityEngine;

namespace Lotba.Game
{
    /// <summary>UI-only feedback, driven externally with speeds in metres/second.</summary>
    [DisallowMultipleComponent, RequireComponent(typeof(UnityEngine.UI.Image))]
    public sealed class SpeedLinesController : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float minSpeedThreshold = 18f;
        [SerializeField, Min(.01f)] private float maxSprintSpeed = 36f;
        [SerializeField, Min(.01f)] private float fadeInSpeed = 4f;
        [SerializeField, Min(.01f)] private float fadeOutSpeed = 40f;
        [SerializeField, Range(0f,1f)] private float maximumOpacity = 1f;
        private const float Interval = .05f;
        private static readonly int OpacityId = Shader.PropertyToID("_Opacity");
        private static readonly int RiskLinesId = Shader.PropertyToID("_RiskLines");
        private static readonly int VignetteId = Shader.PropertyToID("_VignetteOpacity");
        private static readonly int VignetteRadiusId = Shader.PropertyToID("_VignetteRadius");
        private static readonly int RainOpacityId = Shader.PropertyToID("_RainOpacity");
        private float riskLines, vignetteOpacity, vignetteRadius = .58f, rainOpacity;
        private static readonly int CenterId = Shader.PropertyToID("_Center");
        private static readonly int AspectId = Shader.PropertyToID("_AspectRatio");
        private static readonly int AnimTimeId = Shader.PropertyToID("_AnimTime");
        private static readonly int UseCustomTimeId = Shader.PropertyToID("_UseCustomTime");
        private UnityEngine.UI.Image image;
        private RectTransform rect;
        private Canvas ownerCanvas;
        private Material runtimeMaterial, originalMaterial;
        private float speed, opacity, nextTick, previousTick, animTime;
        private bool boosting, hasScreenOrigin;
        private Vector2 screenOrigin;
        public bool Paused { get; set; }

        private void Awake()
        {
            image = GetComponent<UnityEngine.UI.Image>();
            rect = (RectTransform)transform;
            ownerCanvas = image.canvas;
            originalMaterial = image.material;
            if (originalMaterial == null || !originalMaterial.HasProperty(OpacityId))
            {
                image.enabled = false;
                enabled = false;
                Debug.LogError("Assign the LOTBA/UI/Radial Speed Lines material to the Image.",this);
                return;
            }
            // Exactly one instance, retained across activations. No per-frame allocations.
            runtimeMaterial = Instantiate(originalMaterial);
            image.material = runtimeMaterial;
            image.raycastTarget = false;
            HideImmediately();
        }

        public void UpdateSpeed(float currentSpeed, bool isBoosting)
        {
            speed = Mathf.Max(0f,currentSpeed);
            boosting = isBoosting;
        }

        public void SetScreenOrigin(Vector2 position)
        {
            screenOrigin = position;
            hasScreenOrigin = true;
        }

        public void SetRiskOverlay(float vignette, float lines, float radius, float rain)
        {
            if (vignetteOpacity == vignette && riskLines == lines && vignetteRadius == radius && rainOpacity == rain) return;
            vignetteOpacity = vignette;
            vignetteRadius = radius;
            rainOpacity = rain;
            riskLines = lines;
            ApplyOverlay();
        }

        public void HideBoost()
        {
            if (!boosting && opacity == 0f) return;
            opacity = 0f;
            boosting = false;
            ApplyOverlay();
        }

        public void HideImmediately()
        {
            opacity = riskLines = vignetteOpacity = rainOpacity = 0f;
            boosting = false;
            ApplyOverlay();
        }

        private void ApplyOverlay()
        {
            if (runtimeMaterial == null) return;
            bool visible = opacity > 0f || riskLines > 0f || vignetteOpacity > 0f || rainOpacity > 0f;
            image.enabled = visible;
            SetOpacity(runtimeMaterial);
            if (!visible) return;
            UpdateOrigin();
            Material rendered = image.materialForRendering;
            if (rendered == runtimeMaterial) return;
            SetOpacity(rendered);
            rendered.SetVector(CenterId, runtimeMaterial.GetVector(CenterId));
            rendered.SetFloat(AspectId, runtimeMaterial.GetFloat(AspectId));
        }

        private void SetOpacity(Material material)
        {
            material.SetFloat(OpacityId, opacity);
            material.SetFloat(RiskLinesId, riskLines);
            material.SetFloat(VignetteId, vignetteOpacity);
            material.SetFloat(VignetteRadiusId, vignetteRadius);
            material.SetFloat(RainOpacityId, rainOpacity);
            material.SetFloat(UseCustomTimeId, 1f);
            material.SetFloat(AnimTimeId, animTime);
        }

        private void OnEnable()
        {
            previousTick = Time.unscaledTime;
            nextTick = previousTick;
        }

        private void Update()
        {
            float now = Time.unscaledTime;
            if (Paused)
            {
                previousTick = now;
                return;
            }
            if (now < nextTick || runtimeMaterial == null) return;
            float dt = Mathf.Min(now - previousTick,.1f);
            previousTick = now;
            nextTick = now + Interval;
            float target = boosting ? maximumOpacity * Mathf.InverseLerp(minSpeedThreshold,
                Mathf.Max(minSpeedThreshold + .01f,maxSprintSpeed),speed) : 0f;
            if (target == 0f && opacity == 0f && riskLines == 0f && vignetteOpacity == 0f && rainOpacity == 0f) return;
            animTime += dt;
            opacity = Mathf.MoveTowards(opacity, target, (target > opacity ? fadeInSpeed : fadeOutSpeed) * dt);
            if (opacity <= .001f) opacity = 0f;
            ApplyOverlay();
        }

        private void UpdateOrigin()
        {
            Rect bounds = rect.rect;
            runtimeMaterial.SetFloat(AspectId,bounds.width / Mathf.Max(1f,bounds.height));
            if (!hasScreenOrigin) return;
            if (ownerCanvas == null) ownerCanvas = image.canvas;
            Camera camera = ownerCanvas != null && ownerCanvas.renderMode != RenderMode.ScreenSpaceOverlay
                ? ownerCanvas.worldCamera : null;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rect,screenOrigin,camera,out Vector2 local))
                runtimeMaterial.SetVector(CenterId,new Vector4(
                    Mathf.InverseLerp(bounds.xMin,bounds.xMax,local.x),
                    Mathf.InverseLerp(bounds.yMin,bounds.yMax,local.y),0f,0f));
        }

        private void OnDisable() => HideImmediately();

        private void OnDestroy()
        {
            if (runtimeMaterial == null) return;
            if (image != null) image.material = originalMaterial;
            Destroy(runtimeMaterial);
        }
    }
}
