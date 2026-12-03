using UnityEngine;
using TMPro;

namespace Lotba.Game
{
    /// <summary>Optional invitation on an authored world marker. No game-rule dependencies.</summary>
    public sealed class ChoiceMarkerView : MonoBehaviour
    {
        [SerializeField] private GameObject invitation;
        [SerializeField] private TMP_Text welcomeLabel;
        public GameObject InvitationPrefab => invitation;

        public void SetWelcomeZone(string zoneName)
        {
            if (welcomeLabel != null)
                welcomeLabel.text = $"BIENVENIDOS A\n{zoneName}";
        }

        public void SetFinishLabel()
        {
            if (welcomeLabel != null) welcomeLabel.text = "META";
        }
    }
}
