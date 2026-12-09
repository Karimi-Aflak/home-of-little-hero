using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
using Gree.UnityWebView;

// Display-test only. No modification to the game's HTML/JS/CSS.
public sealed class LittleHeroHomeBootstrap : MonoBehaviour
{
    private WebViewObject view;
    private string status = "Preparing offline game...";
    private Rect previousSafe;
    private int previousWidth, previousHeight;
    private bool ready;
    private const string Folder = "LittleHeroHomeTest";

    private IEnumerator Start()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        Screen.orientation = ScreenOrientation.Portrait;
        Screen.fullScreen = true;
        Application.targetFrameRate = 30;
        string source = Application.streamingAssetsPath.TrimEnd('/') + "/" + Folder + "/";
        // Fixed location across test launches; no clearing of app/WebView storage.
        string dest = Path.Combine(Application.persistentDataPath, "web-test");
        Directory.CreateDirectory(dest);
        string manifest;
        using (var request = UnityWebRequest.Get(source + "package-files.txt"))
        {
            yield return request.SendWebRequest();
            if (request.result != UnityWebRequest.Result.Success) { Fail(request.error); yield break; }
            manifest = request.downloadHandler.text;
        }
        foreach (string line in manifest.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
        {
            string relative = line.Trim();
            if (relative.Length == 0) continue;
            if (relative.Contains("..") || Path.IsPathRooted(relative)) { Fail("Invalid bundled path"); yield break; }
            string target = Path.Combine(dest, relative);
            Directory.CreateDirectory(Path.GetDirectoryName(target));
            using (var request = UnityWebRequest.Get(source + relative))
            {
                yield return request.SendWebRequest();
                if (request.result != UnityWebRequest.Result.Success) { Fail(relative + ": " + request.error); yield break; }
                File.WriteAllBytes(target, request.downloadHandler.data);
            }
        }
        if (!WebViewObject.IsWebViewAvailable()) { Fail("Android System WebView is unavailable."); yield break; }
        view = new GameObject("LHH_WebView").AddComponent<WebViewObject>();
        view.Init(cb: m => Debug.Log("[LHH] JS: " + m),
                  err: m => { Debug.LogError("[LHH] WebView: " + m); status = m; },
                  ld: m => Debug.Log("[LHH] Page loaded: " + m),
                  transparent: false, zoom: false, androidForceDarkMode: 1);
        ApplyMargins();
        view.SetVisibility(true);
        view.LoadURL(new Uri(Path.Combine(dest, "index.html")).AbsoluteUri);
        ready = true;
#else
        status = "Android device test only. Use File > Build Profiles > Android > Build.";
        yield break;
#endif
    }
    private void ApplyMargins()
    {
        if (view == null) return;
        Rect a = Screen.safeArea;
        previousSafe = a; previousWidth = Screen.width; previousHeight = Screen.height;
        view.SetMargins(Mathf.Max(0, Mathf.RoundToInt(a.xMin)), Mathf.Max(0, Mathf.RoundToInt(Screen.height-a.yMax)),
                        Mathf.Max(0, Mathf.RoundToInt(Screen.width-a.xMax)), Mathf.Max(0, Mathf.RoundToInt(a.yMin)));
    }
    private void Update()
    {
        if (view != null && (previousSafe != Screen.safeArea || previousWidth != Screen.width || previousHeight != Screen.height)) ApplyMargins();
    }
    private void Fail(string message) { status = message; Debug.LogError("[LHH] " + message); }
    private void OnGUI()
    {
        if (!ready) GUI.Label(new Rect(20, 20, Mathf.Max(100, Screen.width-40), 160), status);
    }
    private void OnDestroy() { if (view != null) Destroy(view.gameObject); }
}
