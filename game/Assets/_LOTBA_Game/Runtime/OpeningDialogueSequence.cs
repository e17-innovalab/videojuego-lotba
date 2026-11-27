using System;
using UnityEngine;

namespace Lotba.Game
{
    [Serializable]
    public struct OpeningDialogueLine
    {
        public string speaker;
        [TextArea(2, 5)] public string text;
    }

    [CreateAssetMenu(menuName = "LOTBA/Tutorial/Opening Dialogue Sequence")]
    public sealed class OpeningDialogueSequence : ScriptableObject
    {
        [SerializeField, Min(1f)] private float charactersPerSecond = 32f;
        [SerializeField] private OpeningDialogueLine[] lines;
        [SerializeField] private OpeningDialogueLine[] completionLines;
        public float CharactersPerSecond => Mathf.Max(1f, charactersPerSecond);
        public OpeningDialogueLine[] Lines => lines ?? Array.Empty<OpeningDialogueLine>();
        public OpeningDialogueLine[] CompletionLines => completionLines ?? Array.Empty<OpeningDialogueLine>();
    }
}
