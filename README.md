Ads Unity Package
===

## Description
This package contains the ads manager for AdMob, AppLovin MAX and Tapsell. Keys stay in your project, never in this package.

## Dependencies
Add these to `Packages/manifest.json` before this package, or it cannot compile:
- [noname-oneup-singleton](https://github.com/sajadimn/noname-oneup-singleton)
- [noname-oneup-region](https://github.com/sajadimn/noname-oneup-region)
- [noname-oneup-google-consent](https://github.com/sajadimn/noname-oneup-google-consent)

## How to use
1. Add this package. It creates `AdMobAdsConfig`, `ApplovinAdsConfig` and `TapsellAdsConfig` in `Assets/Settings/Ads/Resources`.
2. The three ad SDKs, the Google and Mintegral adapters for AppLovin, the Tapsell Legacy adapter and the required scoped registries install automatically. The install continues by itself after each Unity reload. If it fails, for example with no internet, run `OneUp/Ads/Install SDKs`.
3. To change SDK versions, edit `Assets/Settings/Ads/AdsSdkVersionsConfig.asset`, then run `OneUp/Ads/Update SDKs`. Enter your keys in the three config assets, and the Tapsell app key in Tapsell's Project Settings page. AdMob and AppLovin have separate Android and iOS keys.
4. Call `AdsManager.Instance.Init(market)` with your store name, for example `"GooglePlay"`. `AdsRulesConfig` decides which network each store uses. No prefab or scene object is needed.
5. Impression event: `AdsManager.Instance.OnAdImpression` (format, `AdsImpressionData`) fires once per impression of a rewarded, interstitial or banner ad, when the SDK reports it. AppLovin: in its revenue-paid callbacks, values from MAX, in USD. AdMob: in its paid callbacks, the ad source and revenue (micros / 1,000,000) in AdMob's currency. Tapsell: in its impression callbacks, network `tapsell`, revenue 0, IRR. `GetCurrentAds().GetImpressionData(AdsFormat)` still gives the last data or null. Subscribe before `Init`. This package does not use the Analytics package: the game passes the data on, for example `AdsManager.Instance.OnAdImpression += (format, data) => AnalyticsManager.Instance.SendAdImpressionEvent(adType, new AdEventData(...))`. Since 2.0.0 the AdMob impression callback is no longer held for the paid callback (`AdPaidImpressionGate` removed).
6. Personalized ads (since 2.2.0, needs `noname-oneup-google-consent` 1.1.0): `GoogleConsentManager.SetPersonalizedAdsAllowed(false)` turns personalized ads off in the current network and in a network started later. AppLovin: `SetHasUserConsent(false)` and `SetDoNotSell(true)`. AdMob: `TagForUnderAgeOfConsent.True`. Tapsell: `SetUserConsent(false)`. Back to `true`: AppLovin's consent follows the Google consent form again, AdMob's tag goes back to unspecified, Tapsell's consent is on.

## Web builds
No ad network here runs in a web build. `AdsManager.IsSupported` is then false, `Init` does nothing and `GetCurrentAds()` stays null. Hide every "watch ad" button while it is false:
```c#
watchAdButton.gameObject.SetActive(AdsManager.IsSupported);
```
In the Editor it is always true. Since 2.3.0.

## AdMob App ID
The AdMob SDK closes the app at launch when its App ID is empty. So the package fills an empty App ID with Google's public test App ID (`ca-app-pub-3940256099942544~3347511713` on Android, `ca-app-pub-3940256099942544~1458002511` on iOS) in `Assets/GoogleMobileAds/Resources/GoogleMobileAdsSettings.asset`: after import, whenever that asset is created or reimported, and before every Android and iOS build. An App ID you entered is never changed. While the test App ID is in use, every build logs a warning: only test ads show. Enter this game's own App ID in **Google Mobile Ads > Settings** before release. Since 2.1.0.

## Android setup (Tapsell)
Tapsell's Android library needs the app key at build time. Do this once in every game:
1. Project Settings > Player > Android > Publishing Settings: turn on **Custom Launcher Gradle Template**. This creates `Assets/Plugins/Android/launcherTemplate.gradle`.
2. Project Settings > Tapsell Mediation: enter this game's **App Key** from the Tapsell dashboard. Never copy another game's key.
3. Run **Assets > Tapsell Mediation > Force Refresh Keys**. It writes the key into the template between `// Tapsell Mediation Keys Start` and `// Tapsell Mediation Keys End`.
4. Commit `Assets/Plugins/Android/launcherTemplate.gradle` and `ProjectSettings/TapsellMediationSettings.json`.

Before every Android build, the package checks this and only reads files. The build stops with a clear message when the template is off, missing or has no Tapsell block, because Gradle would fail on `${TapsellMediationAppKey}`. An empty App Key, or a template key different from the one in Tapsell's settings, only logs a warning, because the build still works but Tapsell ads will not.

AdMob and AppLovin use the Google Consent package.
