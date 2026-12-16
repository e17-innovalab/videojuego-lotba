using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Lotba.Game
{
    /// <summary>
    /// Decoupled presentation-only UI effect: launches an authored prefab from a screen position,
    /// lifts it upward in a curved arc into a target RectTransform, and emits an authored UI particle burst on arrival.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class UiFlyingItemToTarget : MonoBehaviour
    {
        [Header("Referencias")]
        [SerializeField] private RectTransform container;
        [SerializeField] private RectTransform target;
        [SerializeField] private RectTransform flyingItemPrefab;
        [SerializeField] private RectTransform burstParticlePrefab;
        [SerializeField] private RectTransform starBurstParticlePrefab;

        [Header("Trayectoria de vuelo")]
        [SerializeField, Min(.1f)] private float flightDuration = .56f;
        [SerializeField] private float initialLiftPixels = 140f;
        [SerializeField, Range(0f, 120f)] private float horizontalCurveJitter = 42f;
        [SerializeField, Min(.2f)] private float startScale = 1.1f;
        [SerializeField, Min(.2f)] private float peakScale = 1.38f;
        [SerializeField, Min(.1f)] private float endScale = .5f;
        [SerializeField, Min(0f)] private float postBurstShrinkSeconds = 0f;
        [SerializeField] private float spinDegreesPerSecond = 220f;

        [Header("Outline aislado para texto volador")]
        [SerializeField] private bool applyLabelOutline;
        [SerializeField] private Color labelOutlineColor = new Color32(0x14, 0x14, 0x14, 0xFF);
        [SerializeField, Range(0f, 1f)] private float labelOutlineWidth = .28f;

        [Header("Explosión de partículas al llegar")]
        [SerializeField, Range(0, 32)] private int burstCount = 12;
        [SerializeField, Min(.1f)] private float burstDuration = .42f;
        [SerializeField, Min(10f)] private float burstMinSpeed = 95f;
        [SerializeField, Min(10f)] private float burstMaxSpeed = 240f;
        [SerializeField] private float burstGravity = 180f;
        [SerializeField] private Color[] burstColors =
        {
            new Color32(0xFF, 0x73, 0xCD, 0xFF),
            new Color32(0xFE, 0xFF, 0xF3, 0xFF),
            new Color32(0xFF, 0xD4, 0x00, 0xFF)
        };

        public event Action Arrived;

        private sealed class ActiveFlight
        {
            public RectTransform View;
            public Vector2 Start, Control;
            public float Elapsed, SpinDir, PostBurstElapsed;
            public bool BurstEmitted;
        }

        private sealed class ActiveParticle
        {
            public RectTransform View;
            public Image Graphic;
            public Color BaseColor;
            public Vector2 Velocity;
            public float Elapsed, StartScale, SpinSpeed;
            public bool IsStar;
        }

        private readonly List<ActiveFlight> flights = new List<ActiveFlight>();
        private readonly Stack<RectTransform> flightPool = new Stack<RectTransform>();
        private readonly List<ActiveParticle> particles = new List<ActiveParticle>();
        private readonly Stack<RectTransform> particlePool = new Stack<RectTransform>();
        private readonly Stack<RectTransform> starParticlePool = new Stack<RectTransform>();
        private readonly List<Material> isolatedLabelMaterials = new List<Material>();
        private Canvas ownerCanvas;

        public void Launch(Vector2 screenPosition, string labelOverride = null)
        {
            if (container == null || target == null || flyingItemPrefab == null) return;
            if (!TryScreenToContainer(screenPosition, out Vector2 startLocal)) return;

            RectTransform view = flightPool.Count > 0
                ? flightPool.Pop()
                : Instantiate(flyingItemPrefab, container, false);
            view.gameObject.SetActive(true);
            view.SetAsLastSibling();
            view.anchoredPosition = startLocal;
            view.localScale = Vector3.one * startScale;
            view.localEulerAngles = Vector3.zero;
            if (!string.IsNullOrEmpty(labelOverride))
            {
                var tmp = view.GetComponentInChildren<TMPro.TMP_Text>(true);
                if (tmp != null)
                {
                    tmp.text = labelOverride;
                    if (applyLabelOutline && tmp.gameObject.activeInHierarchy && tmp.fontSharedMaterial != null &&
                        !isolatedLabelMaterials.Contains(tmp.fontSharedMaterial))
                    {
                        var mat = new Material(tmp.fontSharedMaterial);
                        mat.EnableKeyword("OUTLINE_ON");
                        mat.SetColor(TMPro.ShaderUtilities.ID_OutlineColor, labelOutlineColor);
                        mat.SetFloat(TMPro.ShaderUtilities.ID_OutlineWidth, labelOutlineWidth);
                        tmp.fontMaterial = mat;
                        isolatedLabelMaterials.Add(mat);
                    }
                }
            }

            float side = UnityEngine.Random.Range(-horizontalCurveJitter, horizontalCurveJitter);
            flights.Add(new ActiveFlight
            {
                View = view,
                Start = startLocal,
                Control = startLocal + new Vector2(side, initialLiftPixels),
                Elapsed = 0f,
                SpinDir = side >= 0f ? -1f : 1f
            });
        }

        public void EmitBurstAt(RectTransform anchor, int countOverride = -1, Color[] colorsOverride = null, float speedMultiplier = 1f)
        {
            if (container == null || anchor == null) return;
            Vector3 worldCenter = anchor.TransformPoint(anchor.rect.center);
            Vector2 screen = RectTransformUtility.WorldToScreenPoint(UiCamera(), worldCenter);
            if (TryScreenToContainer(screen, out Vector2 local))
                EmitBurst(local, Vector2.zero, false, countOverride, colorsOverride, speedMultiplier);
        }

        public void EmitStarBurstAcross(RectTransform anchor, int countOverride = -1, Color[] colorsOverride = null, float speedMultiplier = 1f)
        {
            if (container == null || anchor == null) return;
            Vector3 worldCenter = anchor.TransformPoint(anchor.rect.center);
            Vector2 screen = RectTransformUtility.WorldToScreenPoint(UiCamera(), worldCenter);
            if (!TryScreenToContainer(screen, out Vector2 localCenter)) return;

            float width = anchor.rect.width;
            float height = Mathf.Min(anchor.rect.height, 74f);
            var tmp = anchor.GetComponentInChildren<TMPro.TMP_Text>(true);
            if (tmp != null && !string.IsNullOrEmpty(tmp.text))
            {
                Vector2 pref = tmp.GetPreferredValues(tmp.text);
                width = Mathf.Clamp(pref.x * 1.05f, 110f, Mathf.Max(140f, anchor.rect.width));
                height = Mathf.Clamp(pref.y * .95f, 44f, Mathf.Max(56f, anchor.rect.height));
            }
            EmitBurst(localCenter, new Vector2(width * .5f, height * .5f), true, countOverride, colorsOverride, speedMultiplier);
        }

        public void ResetImmediate()
        {
            for (int i = flights.Count - 1; i >= 0; i--)
                RecycleFlight(i);
            for (int i = particles.Count - 1; i >= 0; i--)
                RecycleParticle(i);
        }

        private void Update()
        {
            if (flights.Count == 0 && particles.Count == 0) return;
            float dt = Mathf.Min(Time.unscaledDeltaTime, .05f);

            if (flights.Count > 0)
            {
                Vector2 endLocal = TargetLocalPosition();
                float dur = Mathf.Max(.05f, flightDuration);
                for (int i = flights.Count - 1; i >= 0; i--)
                {
                    ActiveFlight f = flights[i];
                    if (f.BurstEmitted)
                    {
                        f.PostBurstElapsed += dt;
                        float shrinkT = Mathf.Clamp01(f.PostBurstElapsed / Mathf.Max(.01f, postBurstShrinkSeconds));
                        f.View.anchoredPosition = endLocal;
                        f.View.localScale = Vector3.one * Mathf.Lerp(endScale, 0f, shrinkT * shrinkT);
                        if (shrinkT >= 1f) RecycleFlight(i);
                        continue;
                    }

                    f.Elapsed += dt;
                    float rawT = Mathf.Clamp01(f.Elapsed / dur);
                    // Fast upward lift then accelerating snap into the target.
                    float t = rawT < .5f
                        ? 2f * rawT * rawT
                        : 1f - Mathf.Pow(-2f * rawT + 2f, 2f) * .5f;

                    float inv = 1f - t;
                    Vector2 pos = inv * inv * f.Start + 2f * inv * t * f.Control + t * t * endLocal;
                    f.View.anchoredPosition = pos;

                    float scale = rawT < .35f
                        ? Mathf.Lerp(startScale, peakScale, rawT / .35f)
                        : Mathf.Lerp(peakScale, endScale, (rawT - .35f) / .65f);
                    f.View.localScale = Vector3.one * scale;
                    f.View.Rotate(0f, 0f, spinDegreesPerSecond * f.SpinDir * dt, Space.Self);

                    if (rawT >= 1f)
                    {
                        f.BurstEmitted = true;
                        EmitBurst(endLocal, Vector2.zero, false);
                        Arrived?.Invoke();
                        if (postBurstShrinkSeconds <= 0f) RecycleFlight(i);
                    }
                }
            }

            if (particles.Count > 0)
            {
                float dur = Mathf.Max(.05f, burstDuration);
                for (int i = particles.Count - 1; i >= 0; i--)
                {
                    ActiveParticle p = particles[i];
                    p.Elapsed += dt;
                    float t = Mathf.Clamp01(p.Elapsed / dur);
                    p.Velocity.y -= burstGravity * dt;
                    p.View.anchoredPosition += p.Velocity * dt;
                    p.View.Rotate(0f, 0f, p.SpinSpeed * dt, Space.Self);
                    p.View.localScale = Vector3.one * (p.StartScale * (1f - t * .85f));
                    if (p.Graphic != null)
                    {
                        Color c = p.BaseColor;
                        c.a *= 1f - t * t;
                        p.Graphic.color = c;
                    }
                    if (t >= 1f) RecycleParticle(i);
                }
            }
        }

        private void EmitBurst(Vector2 originLocal, Vector2 halfExtents, bool useStars, int countOverride = -1, Color[] colorsOverride = null, float speedMultiplier = 1f)
        {
            int count = countOverride > 0 ? countOverride : burstCount;
            bool spawnStar = useStars && starBurstParticlePrefab != null;
            RectTransform prefab = spawnStar ? starBurstParticlePrefab : burstParticlePrefab;
            if (prefab == null || count <= 0) return;
            var pool = spawnStar ? starParticlePool : particlePool;
            Color[] palette = colorsOverride != null && colorsOverride.Length > 0 ? colorsOverride : burstColors;
            float speedScale = Mathf.Max(.2f, speedMultiplier);
            bool spread = halfExtents.x > 1f || halfExtents.y > 1f;
            for (int i = 0; i < count; i++)
            {
                RectTransform view = pool.Count > 0
                    ? pool.Pop()
                    : Instantiate(prefab, container, false);
                view.gameObject.SetActive(true);
                view.SetAsLastSibling();

                Vector2 offset = Vector2.zero;
                Vector2 dir;
                if (spread)
                {
                    // Distribute particles evenly around & across the full word bounds.
                    float angle = (i / (float)count) * Mathf.PI * 2f + UnityEngine.Random.Range(-.2f, .2f);
                    float radial = UnityEngine.Random.Range(.35f, 1.05f);
                    offset = new Vector2(Mathf.Cos(angle) * halfExtents.x * radial, Mathf.Sin(angle) * halfExtents.y * radial);
                    dir = offset.sqrMagnitude > 1f ? offset.normalized : new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                }
                else
                {
                    float angle = (i / (float)count) * Mathf.PI * 2f + UnityEngine.Random.Range(-.25f, .25f);
                    dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                }

                view.anchoredPosition = originLocal + offset;
                float speed = UnityEngine.Random.Range(burstMinSpeed, burstMaxSpeed) * speedScale;
                Color col = palette != null && palette.Length > 0
                    ? palette[i % palette.Length]
                    : Color.white;
                var graphic = view.GetComponentInChildren<Image>();
                if (graphic != null) graphic.color = col;
                float s = UnityEngine.Random.Range(.75f, 1.35f);
                view.localScale = Vector3.one * s;
                view.localEulerAngles = new Vector3(0f, 0f, UnityEngine.Random.Range(0f, 360f));

                particles.Add(new ActiveParticle
                {
                    View = view,
                    Graphic = graphic,
                    BaseColor = col,
                    Velocity = dir * speed,
                    Elapsed = 0f,
                    StartScale = s,
                    SpinSpeed = UnityEngine.Random.Range(-360f, 360f),
                    IsStar = spawnStar
                });
            }
        }

        private void RecycleFlight(int index)
        {
            RectTransform v = flights[index].View;
            flights.RemoveAt(index);
            if (v == null) return;
            v.gameObject.SetActive(false);
            flightPool.Push(v);
        }

        private void RecycleParticle(int index)
        {
            ActiveParticle p = particles[index];
            particles.RemoveAt(index);
            if (p.View == null) return;
            p.View.gameObject.SetActive(false);
            (p.IsStar ? starParticlePool : particlePool).Push(p.View);
        }

        private Camera UiCamera()
        {
            if (ownerCanvas == null) ownerCanvas = container.GetComponentInParent<Canvas>();
            return ownerCanvas != null && ownerCanvas.renderMode != RenderMode.ScreenSpaceOverlay
                ? ownerCanvas.worldCamera : null;
        }

        private bool TryScreenToContainer(Vector2 screenPosition, out Vector2 localPoint) =>
            RectTransformUtility.ScreenPointToLocalPointInRectangle(container, screenPosition, UiCamera(), out localPoint);

        private Vector2 TargetLocalPosition()
        {
            Vector3 worldCenter = target.TransformPoint(target.rect.center);
            Vector2 screen = RectTransformUtility.WorldToScreenPoint(UiCamera(), worldCenter);
            return TryScreenToContainer(screen, out Vector2 local) ? local : Vector2.zero;
        }

        private void OnDestroy()
        {
            for (int i = 0; i < isolatedLabelMaterials.Count; i++)
                if (isolatedLabelMaterials[i] != null) Destroy(isolatedLabelMaterials[i]);
            isolatedLabelMaterials.Clear();
        }
    }
}
