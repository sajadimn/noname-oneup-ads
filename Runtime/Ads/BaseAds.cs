using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseAds : MonoBehaviour
{
    protected string rewardedAdId;
    protected string interstitialAdId;
    protected List<string> nativeAdId = new List<string>();
    protected string bannerAdId;
    private readonly Dictionary<AdsFormat, AdsImpressionData> impressionData = new Dictionary<AdsFormat, AdsImpressionData>();

    public event Action<AdsFormat, AdsImpressionData> OnAdImpression;

    public AdsImpressionData GetImpressionData(AdsFormat format)
    {
        return impressionData.TryGetValue(format, out AdsImpressionData data) ? data : null;
    }

    protected void SetImpressionData(AdsFormat format, AdsImpressionData data)
    {
        impressionData[format] = data;
    }

    protected void SendImpression(AdsFormat format, AdsImpressionData data)
    {
        SetImpressionData(format, data);
        OnAdImpression?.Invoke(format, data);
    }

    public abstract void Init(BaseAdsConfig config);
    public virtual void InitializeAds() { }
    public virtual void SetPersonalizedAdsAllowed(bool allowed) { }

    public abstract void RewardedAdRequest(Action onSuccess, Action onFailure);

    public abstract void RewardedAdShow(Action onImpression, Action onClicked, Action<ShowAdsState> onClosed,
        Action onRewarded,
        Action onFailed);

    public abstract bool IsRewardedAdReady();

    public abstract void InterstitialAdRequest(Action onSuccess, Action onFailure);

    public abstract void InterstitialAdShow(Action onImpression, Action onClicked, Action<ShowAdsState> onClosed,
        Action onFailed);

    public abstract bool IsInterstitialAdReady();
    
    public abstract void NativeBannerAdRequest(Action onSuccess, Action onFailure);
    public abstract void NativeMultipleBannerAdRequest(int maximumCount, Action onSuccess, Action onFailure);

    public abstract void NativeBannerAdShow(NativeData nativeData, Action onImpression, Action onClicked,
        Action onFailed);

    public abstract bool IsNativeBannerAdReady();

    public abstract void NativeBannerAdDestroy();
    
    public abstract void BannerAdRequest(Action onSuccess, Action onFailure);

    public abstract void BannerAdShow(Action onImpression, Action onClicked, Action onFailed);
    public abstract void BannerAdDestroy();
    public abstract bool IsBannerAdReady();
}