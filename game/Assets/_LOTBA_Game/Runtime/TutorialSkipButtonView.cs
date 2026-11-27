using System;
using UnityEngine;

namespace Lotba.Game
{
    public sealed class TutorialSkipButtonView : MonoBehaviour
    {
        [SerializeField] private UnityEngine.UI.Button button;
        private Action skipRequested;

        public void Present(Action onSkip)
        {
            skipRequested = onSkip;
            if (button != null)
            {
                button.onClick.RemoveListener(Skip);
                button.onClick.AddListener(Skip);
            }
            gameObject.SetActive(true);
        }

        public bool ContainsScreenPoint(Vector2 point) => button != null && button.isActiveAndEnabled &&
            RectTransformUtility.RectangleContainsScreenPoint((RectTransform)button.transform, point);

        private void Skip()
        {
            Action callback = skipRequested;
            skipRequested = null;
            callback?.Invoke();
        }
    }
}
