using UnityEngine;

namespace Lotba.Game
{
    /// <summary>Presentation-only continuous Z rotation for UI elements (e.g. glow layers).</summary>
    [DisallowMultipleComponent]
    public sealed class UiContinuousSpin : MonoBehaviour
    {
        [SerializeField] private float degreesPerSecond = 35f;
        [SerializeField] private bool useUnscaledTime = true;
        public bool Paused { get; set; }

        private void Update()
        {
            if (Paused) return;
            float dt = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
            transform.Rotate(0f, 0f, -degreesPerSecond * dt, Space.Self);
        }
    }
}
