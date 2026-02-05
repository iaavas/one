using UnityEngine;

namespace OneLineDraw.Ads
{
    public class AdServiceStub : MonoBehaviour, IAdService
    {
        public bool IsInterstitialReady() => false;
        public bool IsRewardedReady() => false;
        public void ShowInterstitial() { Debug.Log("Interstitial (stub)"); }
        public void ShowRewarded(string placement, System.Action<bool> onComplete)
        {
            Debug.Log($"Rewarded (stub) placement={placement}");
            onComplete?.Invoke(false);
        }
    }
}
