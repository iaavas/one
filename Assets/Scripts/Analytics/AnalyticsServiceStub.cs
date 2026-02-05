using UnityEngine;

namespace OneLineDraw.Analytics
{
    public class AnalyticsServiceStub : AnalyticsService
    {
        public override void LevelStart(int levelId, int worldId)
        {
            Debug.Log($"LevelStart {levelId} world {worldId}");
        }

        public override void LevelComplete(int levelId, int worldId, int stars)
        {
            Debug.Log($"LevelComplete {levelId} world {worldId} stars {stars}");
        }

        public override void LevelFail(int levelId, int worldId, string reason)
        {
            Debug.Log($"LevelFail {levelId} world {worldId} reason {reason}");
        }
    }
}
