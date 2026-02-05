namespace OneLineDraw.Analytics
{
    public abstract class AnalyticsService : UnityEngine.MonoBehaviour
    {
        public abstract void LevelStart(int levelId, int worldId);
        public abstract void LevelComplete(int levelId, int worldId, int stars);
        public abstract void LevelFail(int levelId, int worldId, string reason);
    }
}
