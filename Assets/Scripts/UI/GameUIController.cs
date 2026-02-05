using UnityEngine;

namespace OneLineDraw.UI
{
    public class GameUIController : MonoBehaviour
    {
        public void ShowLevelComplete(int stars)
        {
            Debug.Log($"UI: Level complete with {stars} stars");
        }

        public void ShowLevelFailed(string reason)
        {
            Debug.Log($"UI: Level failed ({reason})");
        }
    }
}
