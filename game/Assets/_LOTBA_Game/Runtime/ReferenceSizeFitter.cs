using UnityEngine;

namespace Lotba.Game
{
    /// <summary>Fits an authored reference layout inside its parent without changing its proportions.</summary>
    [ExecuteAlways, DisallowMultipleComponent, RequireComponent(typeof(RectTransform))]
    public sealed class ReferenceSizeFitter : MonoBehaviour
    {
        [SerializeField] private Vector2 referenceSize = new Vector2(540f, 960f);
        [SerializeField] private bool allowUpscaling = true;
        [SerializeField] private Vector2 margins;
        private bool applying;

        private void OnEnable()
        {
            Canvas.willRenderCanvases += Refresh;
            Refresh();
        }
        private void OnDisable() => Canvas.willRenderCanvases -= Refresh;
        private void OnValidate() => Refresh();
        private void OnRectTransformDimensionsChange() => Refresh();

        private void Refresh()
        {
            if (applying) return;
            var rect = transform as RectTransform;
            var parent = rect != null ? rect.parent as RectTransform : null;
            if (parent == null || referenceSize.x <= 0f || referenceSize.y <= 0f ||
                parent.rect.width <= 0f || parent.rect.height <= 0f) return;

            applying = true;
            try
            {
                rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
                rect.anchoredPosition = Vector2.zero;
                rect.sizeDelta = referenceSize;
                float width = Mathf.Max(1f, parent.rect.width - Mathf.Max(0f, margins.x) * 2f);
                float height = Mathf.Max(1f, parent.rect.height - Mathf.Max(0f, margins.y) * 2f);
                float scale = Mathf.Min(width / referenceSize.x, height / referenceSize.y);
                if (!allowUpscaling) scale = Mathf.Min(1f, scale);
                rect.localScale = Vector3.one * scale;
            }
            finally { applying = false; }
        }
    }
}
