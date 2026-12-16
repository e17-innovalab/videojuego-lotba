using System;
using TMPro;
using UnityEngine;

namespace Lotba.Game
{
    /// <summary>Presentation-only countdown panel authored as a reusable uGUI prefab.</summary>
    public sealed class DecisionCountdownView : MonoBehaviour
    {
        [SerializeField] private TMP_Text messageLabel;
        [SerializeField] private TMP_Text numberLabel;
        [SerializeField] private TMP_Text numberOuterLabel;
        [Header("Textos editables")]
        [SerializeField] private string defaultMessage = "LA PARTIDA COMIENZA EN";
        [SerializeField] private string recoveryMessage = "ENTRANDO EN ZONA DE RECUPERO";
        [Header("Animación y estilo")]
        [SerializeField] private float numberStartScale = 0.35f;
        [SerializeField] private float numberEndScale = 1f;
        [SerializeField] private float numberPopDuration = 0.28f;
        [SerializeField] private Color outlineColor = new Color32(0x14, 0x14, 0x14, 0xFF);
        [SerializeField, Range(0f, 1f)] private float outlineWidth = 0.25f;
        [SerializeField] private Color outerOutlineColor = new Color32(0xFF, 0xD4, 0x00, 0xFF);
        [SerializeField, Range(0f, 1f)] private float outerOutlineWidth = 0.48f;

        private int lastNumber = -1;
        private float popElapsed;
        public event Action CountdownTicked;

        private void Awake()
        {
            ApplyOutline(messageLabel, outlineColor, outlineWidth);
            ApplyOutline(numberLabel, outlineColor, outlineWidth);
            ApplyOutline(numberOuterLabel, outerOutlineColor, outerOutlineWidth);
        }

        private static void ApplyOutline(TMP_Text target, Color color, float width)
        {
            if (target == null || !target.gameObject.activeInHierarchy) return;
            target.outlineColor = color;
            target.outlineWidth = width;
            if (target.fontMaterial != null)
                target.fontMaterial.EnableKeyword("OUTLINE_ON");
        }

        public void Show(bool enteringRecovery, int secondsRemaining) =>
            Show(enteringRecovery ? recoveryMessage : defaultMessage, secondsRemaining);

        public void Show(string message, int secondsRemaining)
        {
            int displayNumber = Mathf.Max(1, secondsRemaining);
            if (messageLabel != null)
                messageLabel.text = message;
            if (numberLabel != null)
                numberLabel.text = displayNumber.ToString();
            if (numberOuterLabel != null)
                numberOuterLabel.text = displayNumber.ToString();

            bool restartPop = !gameObject.activeSelf || displayNumber != lastNumber;
            lastNumber = displayNumber;
            gameObject.SetActive(true);

            if (restartPop)
            {
                popElapsed = 0f;
                ApplyNumberScale(numberStartScale);
                CountdownTicked?.Invoke();
            }
        }

        public void Hide()
        {
            lastNumber = -1;
            gameObject.SetActive(false);
        }

        private void Update()
        {
            if (numberLabel == null || popElapsed >= numberPopDuration) return;
            popElapsed += Time.unscaledDeltaTime;
            float t = numberPopDuration > 0f ? Mathf.Clamp01(popElapsed / numberPopDuration) : 1f;
            float eased = 1f - Mathf.Pow(1f - t, 3f);
            ApplyNumberScale(Mathf.LerpUnclamped(numberStartScale, numberEndScale, eased));
        }

        private void ApplyNumberScale(float scale)
        {
            if (numberLabel != null)
                numberLabel.rectTransform.localScale = Vector3.one * scale;
            if (numberOuterLabel != null)
                numberOuterLabel.rectTransform.localScale = Vector3.one * scale;
        }
    }
}
