using System.IO;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class AdsAdMobAppIdSetter
{
    static AdsAdMobAppIdSetter()
    {
        EditorApplication.delayCall += Apply;
    }

    public static void Apply()
    {
        if (!File.Exists(AdsAdMobAppId.SettingsPath))
            return;

        ScriptableObject settings = AssetDatabase.LoadAssetAtPath<ScriptableObject>(AdsAdMobAppId.SettingsPath);
        if (settings == null)
            return;

        SerializedObject serialized = new SerializedObject(settings);
        bool android = Fill(serialized.FindProperty(AdsAdMobAppId.AndroidProperty), AdsAdMobAppId.TestAndroidAppId);
        bool ios = Fill(serialized.FindProperty(AdsAdMobAppId.IosProperty), AdsAdMobAppId.TestIosAppId);
        if (!android && !ios)
            return;

        serialized.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.SaveAssetIfDirty(settings);
        Debug.Log(AdsAdMobAppId.GetFilledMessage());
    }

    public static bool UsesTestAppId(bool android)
    {
        ScriptableObject settings = AssetDatabase.LoadAssetAtPath<ScriptableObject>(AdsAdMobAppId.SettingsPath);
        if (settings == null)
            return false;

        SerializedProperty property = new SerializedObject(settings)
            .FindProperty(android ? AdsAdMobAppId.AndroidProperty : AdsAdMobAppId.IosProperty);
        return property != null && AdsAdMobAppId.IsTestAppId(property.stringValue);
    }

    private static bool Fill(SerializedProperty property, string testAppId)
    {
        if (property == null)
            return false;

        string resolved = AdsAdMobAppId.Resolve(property.stringValue, testAppId);
        if (resolved == property.stringValue)
            return false;

        property.stringValue = resolved;
        return true;
    }
}
