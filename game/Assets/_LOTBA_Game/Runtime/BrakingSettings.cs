using System;
using UnityEngine;

namespace Lotba.Game
{
    [Serializable]
    public sealed class BrakingSettings
    {
        [SerializeField, InspectorName("Frenado progresivo experimental"), Tooltip("Feature flag. Desactivado conserva el freno inmediato. Se fija por partida.")]
        private bool progressiveEnabled;
        [SerializeField, HideInInspector] private float deceleration = 24f;
        [SerializeField, Min(.1f), InspectorName("Duración del frenado progresivo (s)")] private float holdDurationSeconds = .4f;
        [SerializeField, Min(.1f), InspectorName("Aceleración al soltar (m/s²)")] private float releaseAcceleration = 12f;

        public BrakingParameters Capture() => new BrakingParameters(
            progressiveEnabled ? BrakingMode.HoldToStop : BrakingMode.Immediate, holdDurationSeconds, releaseAcceleration, deceleration);
    }
}
