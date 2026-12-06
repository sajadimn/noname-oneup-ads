using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public class AdsAdMobAppIdBuildPreprocessor : IPreprocessBuildWithReport
{
    public int callbackOrder => -10;

    public void OnPreprocessBuild(BuildReport report)
    {
        BuildTarget platform = report.summary.platform;
        if (platform != BuildTarget.Android && platform != BuildTarget.iOS)
            return;

        AdsAdMobAppIdSetter.Apply();
        if (AdsAdMobAppIdSetter.UsesTestAppId(platform == BuildTarget.Android))
            Debug.LogWarning(AdsAdMobAppId.GetTestIdMessage());
    }
}
