namespace OneLineDraw.Ads
{
    public interface IAdService
    {
        bool IsInterstitialReady();
        bool IsRewardedReady();
        void ShowInterstitial();
        void ShowRewarded(string placement, System.Action<bool> onComplete);
    }
}
