using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor.Build;

public static class LittleHeroHomeSetup
{
    [MenuItem("Tools/Little Hero Home/Setup Android Test")]
    public static void Setup()
    {
        if (EditorApplication.isPlaying) { EditorUtility.DisplayDialog("Little Hero Home", "Exit Play Mode first.", "OK"); return; }
        if (!EditorUtility.DisplayDialog("Little Hero Home", "Configure this TEST project and replace its build scene list? Existing scene files will not be deleted. Do not use on Color Thief.", "Configure", "Cancel")) return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        PlayerSettings.productName = "خانه قهرمان کوچولو (تست)";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.littleherohome.game.test");
        PlayerSettings.bundleVersion = "1.8";
        PlayerSettings.Android.bundleVersionCode = 18;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        PlayerSettings.Android.applicationEntry = AndroidApplicationEntry.Activity;
        // Keep existing working scripting backend, architecture, SDK and Gradle settings.
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var camera = new GameObject("Main Camera").AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.98f,0.85f,0.89f);
        camera.cullingMask = 0;
        new GameObject("LittleHeroHomeBootstrap").AddComponent<LittleHeroHomeBootstrap>();
        string scenePath = "Assets/LittleHeroHome/LittleHeroHomeTest.unity";
        if (!EditorSceneManager.SaveScene(scene, scenePath)) { Debug.LogError("[LHH] Could not save test scene."); return; }
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };
        AssetDatabase.SaveAssets();
        Debug.Log("[LHH] Test setup complete. Build Android APK, not AAB.");
        EditorUtility.DisplayDialog("Little Hero Home", "Test scene ready. In Android Build Profiles, verify LittleHeroHomeTest.unity is enabled and build an APK.", "OK");
    }
}
