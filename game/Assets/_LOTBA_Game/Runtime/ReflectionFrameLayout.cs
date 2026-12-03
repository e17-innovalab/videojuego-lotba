using TMPro;
using UnityEngine;

namespace Lotba.Game
{
    [ExecuteAlways]
    [RequireComponent(typeof(RectTransform))]
    public sealed class ReflectionFrameLayout : MonoBehaviour
    {
        [SerializeField] private RectTransform frame;
        [SerializeField] private TMP_Text message;
        [SerializeField, Min(1f)] private float maximumWidth = 640f;
        [SerializeField] private Vector2 padding = new Vector2(24f, 24f);
        private Vector2 previousSize;
        private string previousText;

        private void OnEnable() => previousText = null;
        private void OnValidate() => previousText = null;

        private void LateUpdate()
        {
            if (frame == null || message == null) return;
            Vector2 available = ((RectTransform)transform).rect.size;
            if (available.x <= 0f || available.y <= 0f) return;
            Vector2 center = new Vector2(.5f, .5f);
            bool centered = frame.anchorMin == center && frame.anchorMax == center &&
                frame.pivot == center && frame.anchoredPosition == Vector2.zero;
            if (centered && available == previousSize && message.text == previousText) return;

            frame.anchorMin = center;
            frame.anchorMax = center;
            frame.pivot = center;
            frame.anchoredPosition = Vector2.zero;

            previousSize = available;
            previousText = message.text;
            float width = Mathf.Min(maximumWidth, available.x);
            Vector2 inset = new Vector2(Mathf.Min(padding.x, width * .15f),
                Mathf.Min(padding.y, available.y * .15f));
            message.rectTransform.offsetMin = inset;
            message.rectTransform.offsetMax = -inset;
            float textHeight = message.GetPreferredValues(previousText, width - 2f * inset.x,
                float.PositiveInfinity).y;
            frame.sizeDelta = new Vector2(width, Mathf.Min(available.y, textHeight + 2f * inset.y));
        }
    }
}
