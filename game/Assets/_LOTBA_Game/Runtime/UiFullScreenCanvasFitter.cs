using UnityEngine;
using UnityEngine.UI;

namespace Lotba.Game
{
    /// <summary>
    /// Stretches a UI backdrop/overlay across the full root Canvas bounds (including notch / camera cutout areas)
    /// while staying inside a SafeArea container to preserve sibling draw order and prefab structure.
    /// </summary>
    [ExecuteAlways, DisallowMultipleComponent, RequireComponent(typeof(RectTransform))]
    public sealed class UiFullScreenCanvasFitter : MonoBehaviour
    {
        [SerializeField] private Image mirrorColorFrom;

        private RectTransform rect;
        private Image ownImage;
        private Canvas rootCanvas;
        private readonly Vector3[] corners = new Vector3[4];

        private void OnEnable()
        {
            rect = transform as RectTransform;
            if (mirrorColorFrom != null) ownImage = GetComponent<Image>();
            Canvas.willRenderCanvases += FitToCanvas;
            FitToCanvas();
        }

        private void OnDisable() => Canvas.willRenderCanvases -= FitToCanvas;

        private void FitToCanvas()
        {
            if (rect == null) return;
            var parent = rect.parent as RectTransform;
            if (parent == null) return;
            if (rootCanvas == null)
            {
                var canvas = GetComponentInParent<Canvas>();
                rootCanvas = canvas != null ? canvas.rootCanvas : null;
            }
            if (rootCanvas == null) return;
            var canvasRect = rootCanvas.transform as RectTransform;
            if (canvasRect == null) return;

            canvasRect.GetWorldCorners(corners);
            Vector2 min = parent.InverseTransformPoint(corners[0]);
            Vector2 max = parent.InverseTransformPoint(corners[2]);

            Rect pr = parent.rect;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(min.x - pr.xMin, min.y - pr.yMin);
            rect.offsetMax = new Vector2(max.x - pr.xMax, max.y - pr.yMax);

            if (mirrorColorFrom != null && ownImage != null)
                ownImage.color = mirrorColorFrom.color;
        }
    }
}
