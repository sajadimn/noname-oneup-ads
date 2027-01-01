using System;
using System.Collections.Generic;
using UnityEngine;

public class AdsManager : MonoSingleton<AdsManager>
{
    public bool isDevelop = false;
    public List<AdsTypeConfig> adsTypeConfig = new List<AdsTypeConfig>();
    private BaseAds currentAds;

    public event Action<AdsFormat, AdsImpressionData> OnAdImpression;

    public static bool IsSupported
    {
        get
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            return false;
#else
            return true;
#endif
        }
    }


    protected override void OnCreateSingleton()
    {
        GoogleConsentManager.PersonalizedAdsAllowedChanged += OnPersonalizedAdsAllowedChanged;
    }

    protected override void OnDestroySingleton()
    {
        GoogleConsentManager.PersonalizedAdsAllowedChanged -= OnPersonalizedAdsAllowedChanged;
    }

    private void OnPersonalizedAdsAllowedChanged(bool allowed)
    {
        currentAds?.SetPersonalizedAdsAllowed(allowed);
    }

    public void Init(string market)
    {
        if (!IsSupported)
        {
            Debug.Log("AdsManager - Ads do not run in web builds.");
            return;
        }

        AdsRulesConfig rules = AdsRulesConfig.Load();
        if (isDevelop)
        {
            InitNetwork(rules.developNetwork);
            return;
        }

#if !UNITY_EDITOR
        bool isIran = RegionManager.Instance.GetUserRegion() == UserRegion.Iran;
        AdsType? network = AdsRulesResolver.GetNetwork(rules, market, isIran);
        if (network.HasValue)
            InitNetwork(network.Value);
#endif
    }

    private void InitNetwork(AdsType network)
    {
        switch (network)
        {
            case AdsType.Tapsell:
                InitTapsell();
                break;
            case AdsType.Applovin:
                InitApplovin();
                break;
            case AdsType.AdMob:
                InitAdMob();
                break;
        }
    }

    private void InitTapsell()
    {
#if ONEUP_TAPSELL
        Debug.Log("AdsManager - InitTapsell");
        TapsellAds tapsellAds = Instantiate(new GameObject(), transform).AddComponent<TapsellAds>();
        tapsellAds.gameObject.name = "Tapsell";
        BaseAdsConfig adsConfig = GetConfig(AdsType.Tapsell);
        tapsellAds.Init(adsConfig);
        SetCurrentAds(tapsellAds);
#else
        Debug.LogWarning("AdsManager - Tapsell SDK is not installed.");
#endif
    }

    private void InitApplovin()
    {
#if ONEUP_APPLOVIN
        Debug.Log("AdsManager - InitApplovin");
        ApplovinAds applovinAds = Instantiate(new GameObject(), transform).AddComponent<ApplovinAds>();
        applovinAds.gameObject.name = "Applovin";
        BaseAdsConfig adsConfig = GetConfig(AdsType.Applovin);
        applovinAds.Init(adsConfig);
        SetCurrentAds(applovinAds);
#else
        Debug.LogWarning("AdsManager - Applovin SDK is not installed.");
#endif
    }

    private void InitAdMob()
    {
#if ONEUP_ADMOB
        Debug.Log("AdsManager - InitAdMob");
        AdMobAds adMobAds = Instantiate(new GameObject(), transform).AddComponent<AdMobAds>();
        adMobAds.gameObject.name = "AdMob";
        BaseAdsConfig adsConfig = GetConfig(AdsType.AdMob);
        adMobAds.Init(adsConfig);
        SetCurrentAds(adMobAds);
#else
        Debug.LogWarning("AdsManager - AdMob SDK is not installed.");
#endif
    }

    private BaseAdsConfig GetConfig(AdsType type)
    {
        AdsTypeConfig linkedConfig = adsTypeConfig.Find(x => x.type == type);
        if (linkedConfig != null && linkedConfig.config != null)
            return linkedConfig.config;

        return Resources.Load<BaseAdsConfig>(AdsConfigPaths.GetResourcePath(type));
    }

    private void SetCurrentAds(BaseAds ads)
    {
        currentAds = ads;
        currentAds.OnAdImpression += (format, data) => OnAdImpression?.Invoke(format, data);
    }

    public BaseAds GetCurrentAds()
    {
        return currentAds;
    }
}