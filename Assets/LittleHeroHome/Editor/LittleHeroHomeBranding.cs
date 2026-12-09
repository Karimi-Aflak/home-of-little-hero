using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build;
using UnityEngine;

public static class LittleHeroHomeBranding
{
    private const string Root = "Assets/LittleHeroHome/Branding/Final/";
    [MenuItem("Tools/Little Hero Home/Apply Final Branding - Icon 1")]
    public static void ApplyOne() { Apply(1); }
    [MenuItem("Tools/Little Hero Home/Apply Final Branding - Icon 2")]
    public static void ApplyTwo() { Apply(2); }

    [MenuItem("Tools/Little Hero Home/Apply English Branding")]
    public static void ApplyEnglish()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        const string assets = "Assets/LittleHeroHome/Branding/English/";
        AssetDatabase.Refresh();
        var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(assets + "AppIcon.png");
        if (icon == null) { Debug.LogError("[LHH] English icon missing."); return; }
        foreach (var group in new[] { BuildTargetGroup.Unknown, BuildTargetGroup.Android })
        {
            var sizes = PlayerSettings.GetIconSizesForTargetGroup(group, IconKind.Any);
            if (sizes.Length == 0) continue;
            var icons = new Texture2D[sizes.Length];
            for (int i = 0; i < icons.Length; i++) icons[i] = icon;
            PlayerSettings.SetIconsForTargetGroup(group, icons, IconKind.Any);
        }
        var overlay = AssetDatabase.LoadAssetAtPath<Texture2D>(assets + "AdaptiveOverlay.png");
        var slots = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, AndroidPlatformIconKind.Adaptive);
        foreach (var slot in slots) slot.SetTextures(new[] { icon, overlay });
        PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, AndroidPlatformIconKind.Adaptive, slots);
        var path = assets + "StudioLogo.png";
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) return;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.mipmapEnabled = false;
        importer.SaveAndReimport();
        var logo = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        PlayerSettings.SplashScreen.show = true;
        PlayerSettings.SplashScreen.backgroundColor = new Color32(255, 255, 255, 255);
        PlayerSettings.SplashScreen.logos = new[] { PlayerSettings.SplashScreenLogo.Create(2f, logo) };
        PlayerSettings.productName = "Little Hero Home";
        AssetDatabase.SaveAssets();
        Debug.Log("[LHH] English icon and native launch logo applied. No build was created.");
    }

    private static Texture2D LoadTexture(string filename)
    {
        string path = Root + filename;
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) throw new System.Exception("Missing texture: " + path);
        importer.textureType = TextureImporterType.Default;
        importer.mipmapEnabled = false;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }
    private static void Apply(int choice)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android ||
            AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/LittleHeroHome/LittleHeroHomeTest.unity") == null)
        { EditorUtility.DisplayDialog("Little Hero Home", "Open the working Little Hero Home Android project first.", "OK"); return; }
        if (!EditorUtility.DisplayDialog("Little Hero Home", "Apply icon " + choice + ", final package ID and splash? Back up test game data first. Existing scene, web files, SDK and signing settings will not be changed.", "Apply", "Cancel")) return;
        try
        {
            var flat = LoadTexture("Icon" + choice + ".png");
            var foreground = LoadTexture("Foreground" + choice + ".png");
            var background = LoadTexture("Background.png");
            var kind = AndroidPlatformIconKind.Adaptive;
            var slots = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, kind);
            if (slots.Length == 0) throw new System.Exception("No Android adaptive icon slots found.");
            foreach (var slot in slots) slot.SetTextures(new [] { background, foreground });
            PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, kind, slots);
            var defaults = PlayerSettings.GetIconSizesForTargetGroup(BuildTargetGroup.Unknown, IconKind.Any);
            if (defaults.Length > 0)
            {
                var icons = new Texture2D[defaults.Length];
                for (int i = 0; i < icons.Length; i++) icons[i] = flat;
                PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Unknown, icons, IconKind.Any);
            }
            var splashPath = Root + "SplashLogo.png";
            var splashImporter = AssetImporter.GetAtPath(splashPath) as TextureImporter;
            if (splashImporter == null) throw new System.Exception("Missing splash logo.");
            splashImporter.textureType = TextureImporterType.Sprite;
            splashImporter.spriteImportMode = SpriteImportMode.Single;
            splashImporter.mipmapEnabled = false;
            splashImporter.SaveAndReimport();
            var logo = AssetDatabase.LoadAssetAtPath<Sprite>(splashPath);
            if (logo == null) throw new System.Exception("Splash sprite import failed.");
            PlayerSettings.SplashScreen.show = true;
            PlayerSettings.SplashScreen.showUnityLogo = false;
            PlayerSettings.SplashScreen.animationMode = PlayerSettings.SplashScreen.AnimationMode.Static;
            PlayerSettings.SplashScreen.backgroundColor = new Color32(249,220,231,255);
            PlayerSettings.SplashScreen.overlayOpacity = 0f;
            PlayerSettings.SplashScreen.logos = new [] { PlayerSettings.SplashScreenLogo.Create(2f, logo) };
            PlayerSettings.productName = "خانه قهرمان کوچولو";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.littleherohome.game");
            PlayerSettings.bundleVersion = "1.8";
            PlayerSettings.Android.bundleVersionCode = 18;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            AssetDatabase.SaveAssets();
            Debug.Log("[LHH] Final branding applied. Verify Player settings before build.");
            EditorUtility.DisplayDialog("Little Hero Home", "Branding applied. Verify Player > Android > Icon and Splash Image. Signing is not configured by this tool.", "OK");
        }
        catch (System.Exception e) { Debug.LogException(e); EditorUtility.DisplayDialog("Little Hero Home", "Could not complete branding. See Console. Some settings may have been applied.", "OK"); }
    }
}
