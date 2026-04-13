using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System.Linq;

public static class QuickAPKBuilder
{
    [MenuItem("Tools/Build APK (1 Click)")]
    public static void BuildAPK()
    {
        string path = "Builds/MyGame.apk";
        System.IO.Directory.CreateDirectory("Builds");

        // Build APK (không phải App Bundle)
        EditorUserBuildSettings.buildAppBundle = false;
        EditorUserBuildSettings.androidBuildSystem = AndroidBuildSystem.Gradle;
        PlayerSettings.Android.useCustomKeystore = false;

        // Tự lấy các scene đã tick trong Build Settings
        string[] scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled)
            .Select(s => s.path)
            .ToArray();

        BuildPlayerOptions buildOptions = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = path,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        Debug.Log("Building APK...");

        BuildReport report = BuildPipeline.BuildPlayer(buildOptions);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log("BUILD APK THÀNH CÔNG → " + path);
            EditorUtility.RevealInFinder(path);
        }
        else
        {
            Debug.LogError("BUILD APK THẤT BẠI!");
        }
    }
}