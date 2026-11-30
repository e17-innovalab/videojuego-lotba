using System;
using UnityEngine;

namespace Lotba.Game
{
    [Serializable]
    public struct OpeningDialogueLine
    {
        public string speaker;
        [TextArea(2, 5)] public string text;
        public Sprite portrait;
        public bool HasText => !string.IsNullOrWhiteSpace(text);
    }

    public enum TutorialDialogueKey
    {
        SlidePrompt,
        GemsIntroduction,
        GemsAll,
        GemsSome,
        GemsNone,
        JumpPrompt,
        JumpSuccess,
        JumpFailure,
        PinkGemsIntroduction,
        RecoveryGemIntroduction,
        TurboIntroduction,
        TurboReady,
        TurboRisk,
        BrakeReminder,
        TurboChargePrompt,
        SkipReminder,
        GemsPathPrompt
    }

    [Serializable]
    public sealed class TutorialDialogueEntry
    {
        public TutorialDialogueKey key;
        [SerializeField] private OpeningDialogueLine[] lines;
        public OpeningDialogueLine[] Lines => lines ?? Array.Empty<OpeningDialogueLine>();
    }

    [CreateAssetMenu(menuName = "LOTBA/Tutorial/Opening Dialogue Sequence")]
    public sealed class OpeningDialogueSequence : ScriptableObject
    {
        [SerializeField, Min(1f)] private float charactersPerSecond = 32f;
        [SerializeField] private OpeningDialogueLine[] lines;
        [SerializeField] private OpeningDialogueLine[] completionLines;
        [Header("Tutorial stages")]
        [SerializeField] private TutorialDialogueEntry[] tutorialDialogs;
        [SerializeField, Min(1f)] private float tutorialGemSpacing = 8f;
        [SerializeField] private int[] tutorialGemLanePath = { 0, 0, 1, 1, 2, 2, 1, 1, 0 };
        [SerializeField] private ObstacleDefinition tutorialCone;
        public float CharactersPerSecond => Mathf.Max(1f, charactersPerSecond);
        public OpeningDialogueLine[] Lines => lines ?? Array.Empty<OpeningDialogueLine>();
        public OpeningDialogueLine[] CompletionLines => completionLines ?? Array.Empty<OpeningDialogueLine>();
        public TutorialDialogueEntry GetDialogue(TutorialDialogueKey key)
        {
            if (tutorialDialogs != null)
                foreach (TutorialDialogueEntry entry in tutorialDialogs)
                    if (entry != null && entry.key == key) return entry;
            return null;
        }
        public float TutorialGemSpacing => Mathf.Max(1f, tutorialGemSpacing);
        public int[] TutorialGemLanePath => tutorialGemLanePath ?? Array.Empty<int>();
        public ObstacleDefinition TutorialCone => tutorialCone;
    }
}
