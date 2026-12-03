using UnityEngine;
using TMPro;

namespace Lotba.Game
{
    /// <summary>Optional invitation on an authored world marker. No game-rule dependencies.</summary>
    public sealed class ChoiceMarkerView : MonoBehaviour
    {
        [SerializeField] private GameObject invitation;
        [SerializeField] private TMP_Text welcomeLabel;
        [SerializeField] private GameObject intermediateFlag;
        [SerializeField] private GameObject midpointFlag;
        [SerializeField] private GameObject finishFlag;
        public GameObject InvitationPrefab => invitation;

        public void SetWelcomeZone(string zoneName, string message = null)
        {
            if (welcomeLabel != null)
                welcomeLabel.text = string.IsNullOrWhiteSpace(message) ? $"BIENVENIDOS A\n{zoneName}" : message;
        }

        public void SetMidpointLabel(string message)
        {
            if (welcomeLabel != null) welcomeLabel.text = message;
            if (midpointFlag == null) return;
            if (intermediateFlag != null) intermediateFlag.SetActive(false);
            midpointFlag.SetActive(true);
        }

        public void SetFinishLabel()
        {
            if (welcomeLabel != null) welcomeLabel.text = "META";
            if (intermediateFlag != null) intermediateFlag.SetActive(false);
            if (finishFlag != null) finishFlag.SetActive(true);
        }
    }
}
