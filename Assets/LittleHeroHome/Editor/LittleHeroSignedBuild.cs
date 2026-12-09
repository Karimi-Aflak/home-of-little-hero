using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class LittleHeroSignedBuild
{
    private const string Request = "Library/LittleHeroSignedBuild.request";
    [InitializeOnLoadMethod]
    private static void Schedule()
    {
        if (File.Exists(Request)) EditorApplication.delayCall += Run;
    }
    [MenuItem("Tools/Little Hero Home/Build Signed APK")]
    public static void Run()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        { EditorApplication.delayCall += Run; return; }
        if (File.Exists(Request)) File.Delete(Request);
        Directory.CreateDirectory("Builds");
        try
        {
            if (!PlayerSettings.Android.useCustomKeystore || string.IsNullOrWhiteSpace(PlayerSettings.Android.keyaliasName))
                throw new Exception("Select the new keystore and alias in Publishing Settings first.");
            if (string.IsNullOrEmpty(PlayerSettings.Android.keystorePass) || string.IsNullOrEmpty(PlayerSettings.Android.keyaliasPass))
                throw new Exception("Enter both signing passwords in Unity Publishing Settings, then run Build Signed APK again.");
            LittleHeroHomeBranding.ApplyEnglish();
            PlayerSettings.bundleVersion = "1.9.9";
            PlayerSettings.Android.bundleVersionCode = 199;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.littleherohome.game");
            EditorUserBuildSettings.buildAppBundle = false;
            EditorUserBuildSettings.development = false;
            AssetDatabase.SaveAssets();
            var output = "Builds/LittleHeroHome-1.9.9-signed.apk";
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes = new[] { "Assets/LittleHeroHome/LittleHeroHomeTest.unity" },
                locationPathName = output, target = BuildTarget.Android, options = BuildOptions.None
            });
            File.WriteAllText("Builds/signed-build-result.txt", report.summary.result + "\nErrors: " + report.summary.totalErrors + "\n" + Path.GetFullPath(output));
            if (report.summary.result != BuildResult.Succeeded) throw new Exception("Build failed; inspect the Unity Console.");
            Debug.Log("[LHH] Signed APK completed: " + Path.GetFullPath(output));
        }
        catch (Exception error)
        {
            File.WriteAllText("Builds/signed-build-result.txt", "Failed\n" + error.Message);
            Debug.LogException(error);
        }
    }
}
