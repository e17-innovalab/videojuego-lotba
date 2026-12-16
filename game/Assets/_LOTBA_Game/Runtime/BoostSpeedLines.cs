using UnityEngine;

namespace Lotba.Game
{
    /// <summary>Preserves HUD bindings; the child UI Image owns the shader effect.</summary>
    public sealed class BoostSpeedLines : UnityEngine.UI.Graphic
    {
        [SerializeField] private SpeedLinesController effect;

        public void SetRiskOverlay(float vignette, float lines, float radius, float rain) => effect?.SetRiskOverlay(vignette, lines, radius, rain);

        public void SetScreenOrigin(Vector2 position) => effect?.SetScreenOrigin(position);

        public void Render(GameSettings configuration, RunSession session, bool showBoostLines)
        {
            if (!gameObject.activeSelf) gameObject.SetActive(true);
            if (effect == null) return;
            bool active = showBoostLines && (session.State == RunState.Running || session.State == RunState.Paused);
            if (!active)
            {
                effect.Paused = false;
                effect.HideBoost();
                return;
            }
            bool frozen = session.State == RunState.Paused || session.OfferPending;
            effect.Paused = frozen;
            if (!frozen) effect.UpdateSpeed(session.Speed, session.BoostActive);
        }

        protected override void OnPopulateMesh(UnityEngine.UI.VertexHelper mesh) => mesh.Clear();
    }
}
