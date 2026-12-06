public static class AdsAdMobAppId
{
    public const string SettingsPath = "Assets/GoogleMobileAds/Resources/GoogleMobileAdsSettings.asset";
    public const string AndroidProperty = "adMobAndroidAppId";
    public const string IosProperty = "adMobIOSAppId";
    public const string TestAndroidAppId = "ca-app-pub-3940256099942544~3347511713";
    public const string TestIosAppId = "ca-app-pub-3940256099942544~1458002511";

    public static string Resolve(string current, string testAppId)
    {
        return string.IsNullOrWhiteSpace(current) ? testAppId : current;
    }

    public static bool IsTestAppId(string appId)
    {
        return appId == TestAndroidAppId || appId == TestIosAppId;
    }

    public static string GetFilledMessage()
    {
        return "[Ads] AdMob App ID was empty: set Google's public test App ID so the app opens. Enter this game's own App ID in Google Mobile Ads > Settings before release.";
    }

    public static string GetTestIdMessage()
    {
        return "[Ads] AdMob uses Google's public test App ID: only test ads will show. Enter this game's own App ID in Google Mobile Ads > Settings before release.";
    }
}
