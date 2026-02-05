using UnityEngine;

#if ADMOB_ENABLED
using GoogleMobileAds.Api;
#endif

namespace OneLineDraw.Ads
{
    public class AdMobAdService : MonoBehaviour, IAdService
    {
#if ADMOB_ENABLED
        private InterstitialAd _interstitial;
        private RewardedAd _rewarded;

        [Header("AdMob IDs")]
        public string interstitialId = "ca-app-pub-XXXXXXXXXXXXXXXX/IIIIIIIIII";
        public string rewardedId = "ca-app-pub-XXXXXXXXXXXXXXXX/RRRRRRRRRR";
#endif

        private void Awake()
        {
#if ADMOB_ENABLED
            MobileAds.Initialize(_ =>
            {
                LoadInterstitial();
                LoadRewarded();
            });
#endif
        }

        public bool IsInterstitialReady()
        {
#if ADMOB_ENABLED
            return _interstitial != null && _interstitial.CanShowAd();
#else
            return false;
#endif
        }

        public bool IsRewardedReady()
        {
#if ADMOB_ENABLED
            return _rewarded != null && _rewarded.CanShowAd();
#else
            return false;
#endif
        }

        public void ShowInterstitial()
        {
#if ADMOB_ENABLED
            if (_interstitial != null && _interstitial.CanShowAd())
            {
                _interstitial.Show();
                LoadInterstitial();
            }
#endif
        }

        public void ShowRewarded(string placement, System.Action<bool> onComplete)
        {
#if ADMOB_ENABLED
            if (_rewarded != null && _rewarded.CanShowAd())
            {
                _rewarded.Show(reward =>
                {
                    onComplete?.Invoke(true);
                });
                LoadRewarded();
                return;
            }
#endif
            onComplete?.Invoke(false);
        }

#if ADMOB_ENABLED
        private void LoadInterstitial()
        {
            _interstitial?.Destroy();
            var request = new AdRequest();
            InterstitialAd.Load(interstitialId, request, (ad, error) =>
            {
                _interstitial = ad;
            });
        }

        private void LoadRewarded()
        {
            _rewarded?.Destroy();
            var request = new AdRequest();
            RewardedAd.Load(rewardedId, request, (ad, error) =>
            {
                _rewarded = ad;
            });
        }
#endif
    }
}
