using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

// Prepares settings only. Never creates a key or invokes BuildPipeline.
public static class LittleHeroReleasePreparation
{
    private const string Marker = "Library/LittleHeroReleasePrepared-1.9.9.txt";
    [MenuItem("Tools/Little Hero Home/Prepare Release - No Build")]
    public static void Prepare()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode)
        { EditorApplication.delayCall += Prepare; return; }
        try
        {
            LittleHeroHomeBranding.ApplyEnglish();
            PlayerSettings.productName = "Little Hero Home";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.littleherohome.game");
            PlayerSettings.bundleVersion = "1.9.9";
            PlayerSettings.Android.bundleVersionCode = 199;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            EditorUserBuildSettings.development = false;
            EditorUserBuildSettings.connectProfiler = false;
            EditorUserBuildSettings.allowDebugging = false;
            EditorUserBuildSettings.buildAppBundle = false;
            AssetDatabase.SaveAssets();
            File.WriteAllText(Marker, "Prepared 1.9.9 (199), com.littleherohome.game, IL2CPP ARM64.\nWaiting for a new keystore. No build created.\n" + DateTime.UtcNow.ToString("O"));
            Debug.Log("[LHH] Release settings ready. Create/select the new keystore in Player > Publishing Settings. No APK built.");
        }
        catch (Exception error) { Debug.LogException(error); }
    }
}
