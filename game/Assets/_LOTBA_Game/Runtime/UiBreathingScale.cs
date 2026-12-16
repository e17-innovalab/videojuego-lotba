using UnityEngine;

namespace Lotba.Game
{
    /// <summary>Presentation-only breathing effect; preserves the authored resting scale.</summary>
    [DisallowMultipleComponent]
    public sealed class UiBreathingScale : MonoBehaviour
    {
        [SerializeField] private RectTransform target;
        [SerializeField, Range(0f, .1f)] private float scaleIncrease = .025f;
        [SerializeField, Min(.1f)] private float cycleSeconds = 2.4f;

        private Vector3 restingScale;
        private float elapsed;
        private bool capturedScale;
        public bool Paused { get; set; }

        private void OnEnable()
        {
            elapsed = 0f;
            capturedScale = target != null;
            if (capturedScale) restingScale = target.localScale;
        }

        private void Update()
        {
            if (!capturedScale || target == null || Paused) return;
            float duration = Mathf.Max(.1f, cycleSeconds);
            elapsed = Mathf.Repeat(elapsed + Time.unscaledDeltaTime, duration);
            float breath = .5f - .5f * Mathf.Cos(elapsed / duration * Mathf.PI * 2f);
            target.localScale = restingScale * (1f + breath * Mathf.Clamp(scaleIncrease, 0f, .1f));
        }

        private void OnDisable()
        {
            if (capturedScale && target != null) target.localScale = restingScale;
            capturedScale = false;
        }
    }
}
