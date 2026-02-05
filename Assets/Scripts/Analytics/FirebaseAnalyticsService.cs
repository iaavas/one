using UnityEngine;

#if FIREBASE_ENABLED
using Firebase.Analytics;
#endif

namespace OneLineDraw.Analytics
{
    public class FirebaseAnalyticsService : AnalyticsService
    {
        public override void LevelStart(int levelId, int worldId)
        {
#if FIREBASE_ENABLED
            FirebaseAnalytics.LogEvent("level_start",
                new Parameter("level_id", levelId),
                new Parameter("world_id", worldId));
#else
            Debug.Log($"[FirebaseStub] level_start {levelId} world {worldId}");
#endif
        }

        public override void LevelComplete(int levelId, int worldId, int stars)
        {
#if FIREBASE_ENABLED
            FirebaseAnalytics.LogEvent("level_complete",
                new Parameter("level_id", levelId),
                new Parameter("world_id", worldId),
                new Parameter("stars", stars));
#else
            Debug.Log($"[FirebaseStub] level_complete {levelId} world {worldId} stars {stars}");
#endif
        }

        public override void LevelFail(int levelId, int worldId, string reason)
        {
#if FIREBASE_ENABLED
            FirebaseAnalytics.LogEvent("level_fail",
                new Parameter("level_id", levelId),
                new Parameter("world_id", worldId),
                new Parameter("reason", reason));
#else
            Debug.Log($"[FirebaseStub] level_fail {levelId} world {worldId} reason {reason}");
#endif
        }
    }
}
