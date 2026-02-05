using UnityEngine;
using OneLineDraw.Core;

namespace OneLineDraw.Economy
{
    public class HintService : MonoBehaviour
    {
        private const string HintKey = "one_line_draw_hints";

        public int Hints => PlayerPrefs.GetInt(HintKey, 3);

        public void AddHints(int count)
        {
            PlayerPrefs.SetInt(HintKey, Hints + Mathf.Max(0, count));
        }

        public bool UseHint(LevelData level, int currentIndex, out int nextDotId)
        {
            nextDotId = -1;
            if (Hints <= 0 || level.solutionPath == null || level.solutionPath.Length == 0)
                return false;

            if (currentIndex < 0 || currentIndex >= level.solutionPath.Length - 1)
                return false;

            nextDotId = level.solutionPath[currentIndex + 1];
            PlayerPrefs.SetInt(HintKey, Hints - 1);
            return true;
        }
    }
}
