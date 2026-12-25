using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// NeoCube Unity prototype: scene creation + Android build automation.
/// Menu: NeoCube > Create Main Scene / Build Android APK
/// Batch: Unity -batchmode -quit -projectPath . -executeMethod NeoCubeBuild.BuildAndroidCommandLine
///        [-buildOutput /path/to/NeoCubeUnity.apk]
/// </summary>
public static class NeoCubeBuild
{
    const string ScenePath = "Assets/Scenes/Main.unity";

    [MenuItem("NeoCube/Create Main Scene")]
    public static void CreateMainScene()
    {
        EnsureScene();
        Debug.Log("[NeoCube] Main scene ready at " + ScenePath);
    }

    [MenuItem("NeoCube/Build Android APK")]
    public static void BuildAndroidMenu()
    {
        string output = DefaultOutputPath();
        BuildAndroid(output);
        EditorUtility.RevealInFinder(output);
    }

    public static void BuildAndroidCommandLine()
    {
        string output = DefaultOutputPath();
        string[] args = Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length - 1; i++)
            if (args[i] == "-buildOutput") output = args[i + 1];
        BuildAndroid(output);
    }

    static string DefaultOutputPath()
    {
        // Project lives at ~/workspace/neocube-unity, deliverable at ~/workspace/your_files.
        string projectRoot = Directory.GetParent(Application.dataPath).FullName;
        string workspace = Directory.GetParent(projectRoot).FullName;
        return Path.Combine(workspace, "your_files", "NeoCubeUnity.apk");
    }

    static void EnsureScene()
    {
        Directory.CreateDirectory(Path.Combine(Application.dataPath, "Scenes"));
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var bootstrap = new GameObject("NeoCubeBootstrap");
        bootstrap.AddComponent<NeoCubeGame>();
        var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
        camGo.AddComponent<Camera>();
        camGo.AddComponent<AudioListener>();
        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
    }

    static void ConfigurePlayerSettings()
    {
        PlayerSettings.companyName = "NeoCube";
        PlayerSettings.productName = "NeoCube";
        PlayerSettings.bundleVersion = "0.2";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.neocube.unity");
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;
        PlayerSettings.Android.bundleVersionCode = 2;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel25;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel36;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.useCustomKeystore = false; // debug signing for prototype
        PlayerSettings.Android.forceInternetPermission = false;
        PlayerSettings.Android.forceSDCardPermission = false;

        // Toolchain paths derived from the editor install (bundled AndroidPlayer).
        string editorDir = Path.GetDirectoryName(EditorApplication.applicationPath);
        string androidPlayer = Path.Combine(editorDir, "Data", "PlaybackEngines", "AndroidPlayer");
        string sdk = Path.Combine(androidPlayer, "SDK");
        EditorPrefs.SetString("AndroidSdkRoot", sdk);
        EditorPrefs.SetString("JdkPath", Path.Combine(androidPlayer, "OpenJDK"));
        EditorPrefs.SetString("AndroidNdkRoot", Path.Combine(androidPlayer, "NDK"));
        // Fail fast: verify every SDK piece Unity 6.3 needs before building.
        string[] required = {
            Path.Combine(sdk, "platforms", "android-36", "android.jar"),
            Path.Combine(sdk, "build-tools", "36.0.0", "aapt2"),
            Path.Combine(sdk, "cmake", "3.22.1", "bin", "cmake"),
            Path.Combine(sdk, "platform-tools", "adb"),
            Path.Combine(sdk, "cmdline-tools", "16.0", "bin", "sdkmanager"),
            Path.Combine(sdk, "licenses", "android-sdk-license"),
            Path.Combine(androidPlayer, "NDK", "source.properties"),
            Path.Combine(androidPlayer, "OpenJDK", "bin", "java"),
        };
        foreach (string req in required)
            if (!File.Exists(req))
                throw new Exception("[NeoCube] Preflight missing: " + req);
        Debug.Log("[NeoCube] Preflight OK: SDK/NDK/JDK/CMake/licenses present.");
        EnsureShaderMaterials();
    }

    // Keep Standard/Unlit shaders from being stripped in the player:
    // materials under Resources are always included.
    static void EnsureShaderMaterials()
    {
        string dir = Path.Combine(Application.dataPath, "Resources");
        Directory.CreateDirectory(dir);
        foreach (string shaderName in new[] { "Standard", "Unlit/Color" })
        {
            string asset = "Assets/Resources/Keep_" + shaderName.Replace("/", "_") + ".mat";
            if (AssetDatabase.LoadAssetAtPath<Material>(asset) != null) continue;
            var shader = Shader.Find(shaderName);
            if (shader == null) { Debug.LogError("[NeoCube] Shader not found: " + shaderName); continue; }
            AssetDatabase.CreateAsset(new Material(shader), asset);
        }
        AssetDatabase.SaveAssets();
    }

    [MenuItem("NeoCube/Preflight + Compile Check")]
    public static void Preflight()
    {
        EnsureScene();
        ConfigurePlayerSettings();
        Debug.Log("[NeoCube] Preflight + compile check passed.");
    }

    static void BuildAndroid(string outputPath)
    {
        EnsureScene();
        ConfigurePlayerSettings();
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        var options = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = outputPath,
            target = BuildTarget.Android,
            options = BuildOptions.None, // release-style for honest performance numbers
        };

        var report = BuildPipeline.BuildPlayer(options);
        var summary = report.summary;
        Debug.Log($"[NeoCube] Build result: {summary.result}, " +
                  $"size: {summary.totalSize} bytes, errors: {summary.totalErrors}, " +
                  $"output: {outputPath}");
        if (summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            throw new Exception($"NeoCube Android build failed: {summary.result}");
    }
}
