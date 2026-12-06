using System.Linq;
using UnityEditor;

public class AdsAdMobAppIdPostprocessor : AssetPostprocessor
{
    private static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets,
        string[] movedFromAssetPaths)
    {
        if (importedAssets.Contains(AdsAdMobAppId.SettingsPath))
            EditorApplication.delayCall += AdsAdMobAppIdSetter.Apply;
    }
}
