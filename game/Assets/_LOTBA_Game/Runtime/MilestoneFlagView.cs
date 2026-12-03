using UnityEngine;

namespace Lotba.Game
{
    public sealed class MilestoneFlagView : MonoBehaviour
    {
        [SerializeField] private GameObject decisionFlag;
        [SerializeField] private GameObject[] finishTiles;
        [SerializeField] private RectTransform midpointFlag;

        public void Render(bool finish, float midpoint = -1f)
        {
            if (decisionFlag != null) decisionFlag.SetActive(!finish);
            foreach (GameObject tile in finishTiles)
                if (tile != null) tile.SetActive(finish);
            if (midpointFlag == null) return;
            bool showMidpoint = finish && midpoint >= 0f;
            midpointFlag.gameObject.SetActive(showMidpoint);
            if (!showMidpoint) return;
            float halfHeight = (midpointFlag.anchorMax.y - midpointFlag.anchorMin.y) * .5f;
            midpointFlag.anchorMin = new Vector2(midpointFlag.anchorMin.x, midpoint - halfHeight);
            midpointFlag.anchorMax = new Vector2(midpointFlag.anchorMax.x, midpoint + halfHeight);
        }
    }
}
