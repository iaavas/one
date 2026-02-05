using UnityEngine;

namespace OneLineDraw.Ads
{
    public class AdPlacementPolicy : MonoBehaviour
    {
        public IAdService adService;

        private int _levelsSinceAd = 0;

        private void Awake()
        {
            if (adService == null)
                adService = GetComponent<IAdService>();
        }

        public void OnLevelComplete(int levelId)
        {
            _levelsSinceAd++;
            if (_levelsSinceAd >= 3 && adService != null && adService.IsInterstitialReady())
            {
                adService.ShowInterstitial();
                _levelsSinceAd = 0;
            }
        }

        public void OnLevelFailed(int levelId, int failCount)
        {
            if (failCount >= 3 && adService != null && adService.IsRewardedReady())
            {
                adService.ShowRewarded("solution_preview", success => { });
            }
        }

        public void OnDailyPuzzleComplete()
        {
            if (adService != null && adService.IsInterstitialReady())
                adService.ShowInterstitial();
        }
    }
}
