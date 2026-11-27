#if UNITY_EDITOR
using Lotba.Game;
using UnityEditor;
using UnityEngine;

namespace Lotba.Game.Editor
{
    public static class BuildOpeningDialoguePrefab
    {
        private const string DialoguePrefabPath = "Assets/_LOTBA_Game/Prefabs/UI/Opening Dialogue Panel.prefab";
        private const string SkipPrefabPath = "Assets/_LOTBA_Game/Prefabs/UI/Tutorial Skip Button.prefab";
        private const string SequencePath = "Assets/_LOTBA_Game/Settings/Opening Dialogue Sequence.asset";
        private const string FontGuid = "8f586378b4e144a9851e7b34d9b748ee";

        [MenuItem("LOTBA/Authoring/Rebuild Tutorial Dialogue Prefabs and Sequence")]
        public static void Build()
        {
            BuildDialoguePrefab();
            BuildSkipButtonPrefab();
            BuildDialogueSequence();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static void BuildDialoguePrefab()
        {
            var root = new GameObject("Opening Dialogue Panel", typeof(RectTransform), typeof(Canvas),
                typeof(UnityEngine.UI.CanvasScaler), typeof(UnityEngine.UI.GraphicRaycaster));
            Canvas canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            UnityEngine.UI.CanvasScaler scaler = root.GetComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = .5f;

            Sprite sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            TMPro.TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMPro.TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(FontGuid));
            RectTransform card = CreateRect("Dialogue Card", root.transform);
            card.anchorMin = card.anchorMax = new Vector2(.5f, 0);
            card.pivot = new Vector2(.5f, 0);
            card.anchoredPosition = new Vector2(0, 90);
            card.sizeDelta = new Vector2(960, 330);
            UnityEngine.UI.Image background = card.gameObject.AddComponent<UnityEngine.UI.Image>();
            background.sprite = sprite;
            background.type = UnityEngine.UI.Image.Type.Sliced;
            background.color = new Color(.035f, .055f, .075f, .96f);
            UnityEngine.UI.Button continueButton = card.gameObject.AddComponent<UnityEngine.UI.Button>();
            continueButton.targetGraphic = background;
            continueButton.transition = UnityEngine.UI.Selectable.Transition.None;

            TMPro.TMP_Text speaker = CreateText("Speaker", card, font, 34, TMPro.FontStyles.Bold,
                new Vector2(.06f, .72f), new Vector2(.94f, .96f), TMPro.TextAlignmentOptions.Left);
            speaker.color = new Color32(255, 220, 35, 255);
            TMPro.TMP_Text message = CreateText("Message", card, font, 42, TMPro.FontStyles.Normal,
                new Vector2(.06f, .28f), new Vector2(.94f, .72f), TMPro.TextAlignmentOptions.Left);
            message.color = Color.white;
            TMPro.TMP_Text hint = CreateText("Continue Hint", card, font, 28, TMPro.FontStyles.Bold,
                new Vector2(.06f, .04f), new Vector2(.94f, .24f), TMPro.TextAlignmentOptions.Right);
            hint.color = new Color32(220, 220, 220, 255);

            OpeningDialoguePanelView view = root.AddComponent<OpeningDialoguePanelView>();
            SerializedObject serialized = new SerializedObject(view);
            serialized.FindProperty("speaker").objectReferenceValue = speaker;
            serialized.FindProperty("message").objectReferenceValue = message;
            serialized.FindProperty("continueHint").objectReferenceValue = hint;
            serialized.FindProperty("continueButton").objectReferenceValue = continueButton;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(root, DialoguePrefabPath);
            Object.DestroyImmediate(root);
        }

        private static void BuildSkipButtonPrefab()
        {
            var root = new GameObject("Tutorial Skip Button", typeof(RectTransform), typeof(Canvas),
                typeof(UnityEngine.UI.CanvasScaler), typeof(UnityEngine.UI.GraphicRaycaster));
            Canvas canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 110;
            UnityEngine.UI.CanvasScaler scaler = root.GetComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = .5f;

            TMPro.TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMPro.TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(FontGuid));
            Sprite sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            RectTransform buttonRect = CreateRect("Skip Button", root.transform);
            buttonRect.anchorMin = buttonRect.anchorMax = Vector2.one;
            buttonRect.pivot = Vector2.one;
            buttonRect.anchoredPosition = new Vector2(-32, -48);
            buttonRect.sizeDelta = new Vector2(310, 100);
            UnityEngine.UI.Image image = buttonRect.gameObject.AddComponent<UnityEngine.UI.Image>();
            image.sprite = sprite;
            image.type = UnityEngine.UI.Image.Type.Sliced;
            image.color = new Color32(255, 220, 35, 255);
            UnityEngine.UI.Button button = buttonRect.gameObject.AddComponent<UnityEngine.UI.Button>();
            button.targetGraphic = image;
            button.transition = UnityEngine.UI.Selectable.Transition.None;
            TMPro.TMP_Text label = CreateText("Label", buttonRect, font, 24, TMPro.FontStyles.Bold,
                Vector2.zero, Vector2.one, TMPro.TextAlignmentOptions.Center);
            label.text = "SALTAR TUTORIAL";
            label.color = new Color32(20, 23, 27, 255);

            TutorialSkipButtonView view = root.AddComponent<TutorialSkipButtonView>();
            SerializedObject serialized = new SerializedObject(view);
            serialized.FindProperty("button").objectReferenceValue = button;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(root, SkipPrefabPath);
            Object.DestroyImmediate(root);
        }

        private static void BuildDialogueSequence()
        {
            OpeningDialogueSequence sequence = AssetDatabase.LoadAssetAtPath<OpeningDialogueSequence>(SequencePath);
            if (sequence == null)
            {
                sequence = ScriptableObject.CreateInstance<OpeningDialogueSequence>();
                AssetDatabase.CreateAsset(sequence, SequencePath);
            }
            SerializedObject serialized = new SerializedObject(sequence);
            serialized.FindProperty("charactersPerSecond").floatValue = 32f;
            SerializedProperty lines = serialized.FindProperty("lines");
            lines.arraySize = 2;
            lines.GetArrayElementAtIndex(0).FindPropertyRelative("speaker").stringValue = "CAPI";
            lines.GetArrayElementAtIndex(0).FindPropertyRelative("text").stringValue = "¡Ey! ¿Me llevás hasta los humedales?";
            lines.GetArrayElementAtIndex(1).FindPropertyRelative("speaker").stringValue = "CAPI";
            lines.GetArrayElementAtIndex(1).FindPropertyRelative("text").stringValue = "¡Gracias! Me pongo el casco y te acompaño en la mochila.";
            SerializedProperty completionLines = serialized.FindProperty("completionLines");
            completionLines.arraySize = 1;
            completionLines.GetArrayElementAtIndex(0).FindPropertyRelative("speaker").stringValue = "CAPI";
            completionLines.GetArrayElementAtIndex(0).FindPropertyRelative("text").stringValue = "¡Listo! Acordate de que siempre podés frenar.";
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(sequence);
        }

        private static RectTransform CreateRect(string name, Transform parent)
        {
            var child = new GameObject(name, typeof(RectTransform));
            child.transform.SetParent(parent, false);
            return (RectTransform)child.transform;
        }

        private static TMPro.TMP_Text CreateText(string name, RectTransform parent, TMPro.TMP_FontAsset font, float size,
            TMPro.FontStyles style, Vector2 anchorMin, Vector2 anchorMax,
            TMPro.TextAlignmentOptions alignment)
        {
            RectTransform rect = CreateRect(name, parent);
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            TMPro.TMP_Text text = rect.gameObject.AddComponent<TMPro.TextMeshProUGUI>();
            text.font = font;
            text.fontSize = size;
            text.fontStyle = style;
            text.alignment = alignment;
            text.enableWordWrapping = true;
            text.raycastTarget = false;
            return text;
        }
    }
}
#endif


