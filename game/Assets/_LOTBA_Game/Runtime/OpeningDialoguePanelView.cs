using System;
using TMPro;
using UnityEngine;

namespace Lotba.Game
{
    /// <summary>Prefab-backed dialogue presentation. The caller owns the flow and game state.</summary>
    public sealed class OpeningDialoguePanelView : MonoBehaviour
    {
        [SerializeField] private TMP_Text speaker;
        [SerializeField] private TMP_Text message;
        [SerializeField] private UnityEngine.UI.Button continueButton;
        [SerializeField] private UnityEngine.UI.Image portrait;
        [SerializeField] private UnityEngine.UI.Image portraitForeground;
        [SerializeField] private Sprite defaultPortrait;
        [SerializeField] private GameObject continueIndicator;

        private OpeningDialogueLine[] lines = Array.Empty<OpeningDialogueLine>();
        private Action completed;
        private int lineIndex;
        private float charactersPerSecond;
        private float characterProgress;
        private bool typing;
        private bool instructionOnly;

        private void Update()
        {
            if (!typing || message == null) return;
            characterProgress += Time.unscaledDeltaTime * charactersPerSecond;
            message.maxVisibleCharacters = Mathf.FloorToInt(characterProgress);
            if (message.maxVisibleCharacters >= message.textInfo.characterCount)
                CompleteCurrentText();
        }

        public void Present(OpeningDialogueLine[] dialogueLines, float typeSpeed, Action onCompleted)
        {
            lines = dialogueLines ?? Array.Empty<OpeningDialogueLine>();
            completed = onCompleted;
            lineIndex = -1;
            charactersPerSecond = Mathf.Max(1f, typeSpeed);
            instructionOnly = false;
            if (continueButton != null)
            {
                continueButton.interactable = true;
                continueButton.onClick.RemoveListener(AdvanceFromContinueButton);
                continueButton.onClick.AddListener(AdvanceFromContinueButton);
            }
            AdvanceLine();
        }

        public void PresentInstruction(OpeningDialogueLine line, float typeSpeed)
        {
            completed = null;
            if (!line.HasText)
            {
                Hide();
                return;
            }
            lines = new[] { line };
            lineIndex = 0;
            charactersPerSecond = Mathf.Max(1f, typeSpeed);
            instructionOnly = true;
            if (continueButton != null)
            {
                continueButton.onClick.RemoveListener(AdvanceFromContinueButton);
                continueButton.interactable = false;
            }
            gameObject.SetActive(true);
            ShowLine(0);
        }

        public bool IsContinueButtonAt(Vector2 point) => continueButton != null && continueButton.isActiveAndEnabled &&
            continueButton.interactable && RectTransformUtility.RectangleContainsScreenPoint(
                (RectTransform)continueButton.transform, point);

        public void AdvanceFromScreenTap()
        {
            if (!gameObject.activeInHierarchy) return;
            if (typing)
            {
                CompleteCurrentText();
                return;
            }
            if (instructionOnly) return;
            AdvanceLine();
        }

        public void Hide() => gameObject.SetActive(false);

        private void AdvanceFromContinueButton() => AdvanceFromScreenTap();

        private void AdvanceLine()
        {
            do { lineIndex++; }
            while (lineIndex < lines.Length && !lines[lineIndex].HasText);
            if (lineIndex >= lines.Length)
            {
                FinishDialogue();
                return;
            }
            gameObject.SetActive(true);
            ShowLine(lineIndex);
        }

        private void ShowLine(int index)
        {
            OpeningDialogueLine line = lines[index];
            if (speaker != null) speaker.text = line.speaker;
            Sprite currentPortrait = line.portrait != null ? line.portrait : defaultPortrait;
            if (portrait != null) portrait.sprite = currentPortrait;
            if (portraitForeground != null) portraitForeground.sprite = currentPortrait;
            if (message != null)
            {
                message.text = line.text ?? string.Empty;
                message.maxVisibleCharacters = int.MaxValue;
                message.ForceMeshUpdate(forceTextReparsing: true);
                typing = message.textInfo.characterCount > 1;
                if (typing)
                {
                    characterProgress = 1f;
                    message.maxVisibleCharacters = 1;
                }
            }
            else typing = false;
            UpdateContinueIndicator();
        }

        private void CompleteCurrentText()
        {
            if (message != null) message.maxVisibleCharacters = int.MaxValue;
            typing = false;
            UpdateContinueIndicator();
        }

        private void UpdateContinueIndicator()
        {
            if (continueIndicator != null)
                continueIndicator.SetActive(!typing && !instructionOnly);
        }

        private void FinishDialogue()
        {
            typing = false;
            gameObject.SetActive(false);
            Action callback = completed;
            completed = null;
            callback?.Invoke();
        }
    }
}
