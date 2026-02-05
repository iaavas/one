using UnityEngine;

namespace OneLineDraw.Core
{
    [CreateAssetMenu(fileName = "GameConfig", menuName = "OneLineDraw/GameConfig")]
    public class GameConfig : ScriptableObject
    {
        public int hintsPerRewardedAd = 3;
        public int coinsPerRewardedAd = 50;
        public int undoMovesRewarded = 3;
    }
}
