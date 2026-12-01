using System;
using UnityEngine;

[Serializable]
public enum AdsType
{
    Tapsell,
    Applovin,
    AdMob,
}

[Serializable]
public class AdsTypeConfig
{
    public AdsType type;
    public BaseAdsConfig config;
}

[Serializable]
public enum AdsFormat
{
    Rewarded,
    Interstitial,
    Banner,
}

public class AdsImpressionData
{
    public string Platform { get; }
    public string Network { get; }
    public string AdUnit { get; }
    public string Format { get; }
    public double Revenue { get; }
    public string Currency { get; }

    public AdsImpressionData(string platform, string network, string adUnit, string format, double revenue,
        string currency)
    {
        Platform = platform ?? string.Empty;
        Network = network ?? string.Empty;
        AdUnit = adUnit ?? string.Empty;
        Format = format ?? string.Empty;
        Revenue = revenue;
        Currency = currency ?? string.Empty;
    }
}

[Serializable]
public enum ShowAdsState
{
    Completed,
    Skipped,
    Unknown,
}

public class NativeData
{
    public GameObject advertiser;
    public GameObject banner;
    public GameObject description;
    public GameObject icon;
    public GameObject title;
    public GameObject adChoices;
    public GameObject cta;
}