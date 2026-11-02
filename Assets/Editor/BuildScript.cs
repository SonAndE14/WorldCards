using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public class BuildScript
{
    public static void BuildAndroid()
    {
        EditorPrefs.SetBool("JdkUseEmbedded", true);
        EditorPrefs.SetBool("SdkUseEmbedded", true);
        EditorPrefs.SetBool("NdkUseEmbedded", true);
        EditorPrefs.SetString("AndroidSdkRoot", "D:/DEV/tools/Unity/Hub/Editor/6000.6.7f1/Editor/Data/PlaybackEngines/AndroidPlayer/SDK");
        EditorPrefs.SetString("AndroidJdkRoot", "D:/DEV/tools/Unity/Hub/Editor/6000.6.7f1/Editor/Data/PlaybackEngines/AndroidPlayer/OpenJDK");
        EditorPrefs.SetString("JdkPath", "D:/DEV/tools/Unity/Hub/Editor/6000.6.7f1/Editor/Data/PlaybackEngines/AndroidPlayer/OpenJDK");
        EditorPrefs.SetString("AndroidNdkRoot", "D:/DEV/tools/Unity/Hub/Editor/6000.6.7f1/Editor/Data/PlaybackEngines/AndroidPlayer/NDK");
        EditorPrefs.SetString("AndroidNdkRootR27c", "D:/DEV/tools/Unity/Hub/Editor/6000.6.7f1/Editor/Data/PlaybackEngines/AndroidPlayer/NDK");

        PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel31;
        PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)36;
        PlayerSettings.insecureHttpOption = InsecureHttpOption.AlwaysAllowed;

        // Auto-rotation (Landscape Left & Landscape Right)
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;
        PlayerSettings.useOSAutorotation = true;

        // App Icon configuration
        Texture2D appIcon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Texture2D/app_icon.png");
        if (appIcon != null)
        {
            PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Unknown, new Texture2D[] { appIcon }, IconKind.Any);
            PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Android, new Texture2D[] { appIcon }, IconKind.Any);

            PlatformIcon[] platformIcons = PlayerSettings.GetPlatformIcons(UnityEditor.Build.NamedBuildTarget.Android, PlatformIconKind.Any);
            foreach (var pi in platformIcons)
            {
                Texture2D[] texs = new Texture2D[pi.maxTextureCount];
                for (int i = 0; i < texs.Length; i++)
                {
                    texs[i] = appIcon;
                }
                pi.SetTextures(texs);
            }
            PlayerSettings.SetPlatformIcons(UnityEditor.Build.NamedBuildTarget.Android, PlatformIconKind.Any, platformIcons);
            Debug.Log("Configured Android icons with " + appIcon.name);
        }
        else
        {
            Debug.LogWarning("app_icon.png not found at Assets/Texture2D/app_icon.png");
        }

        string buildDir = "D:/DEV/MGame/WorldCards/Builds";
        if (!Directory.Exists(buildDir))
        {
            Directory.CreateDirectory(buildDir);
        }

        string apkPath = Path.Combine(buildDir, "WorldCards.apk");

        List<string> sceneList = new List<string>();
        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
        {
            if (scene.enabled && !string.IsNullOrEmpty(scene.path))
            {
                sceneList.Add(scene.path);
            }
        }

        if (sceneList.Count == 0)
        {
            sceneList.Add("Assets/Scene/Scenes/StartupScene.unity");
            sceneList.Add("Assets/Scene/_hirez/Scenes/BattleScene.unity");
        }

        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);

        BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions();
        buildPlayerOptions.scenes = sceneList.ToArray();
        buildPlayerOptions.locationPathName = apkPath;
        buildPlayerOptions.target = BuildTarget.Android;
        buildPlayerOptions.options = BuildOptions.Development;

        Debug.Log("Starting Android build with " + sceneList.Count + " scenes to: " + apkPath);

        BuildReport report = BuildPipeline.BuildPlayer(buildPlayerOptions);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log("Android build SUCCESS: " + summary.totalSize + " bytes written to " + apkPath);
            EditorApplication.Exit(0);
        }
        else
        {
            Debug.LogError("Android build FAILED: Result=" + summary.result + ", Errors=" + summary.totalErrors);
            EditorApplication.Exit(1);
        }
    }

    public static void BuildWindowsV2()
    {
        PlayerSettings.insecureHttpOption = InsecureHttpOption.AlwaysAllowed;

        string buildDir = "D:/DEV/MGame/WorldCards/Builds/Windows_v2";
        if (!Directory.Exists(buildDir))
        {
            Directory.CreateDirectory(buildDir);
        }

        string exePath = Path.Combine(buildDir, "WorldCards.exe");

        List<string> sceneList = new List<string>();
        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
        {
            if (scene.enabled && !string.IsNullOrEmpty(scene.path))
            {
                sceneList.Add(scene.path);
            }
        }

        if (sceneList.Count == 0)
        {
            sceneList.Add("Assets/Scene/Scenes/StartupScene.unity");
            sceneList.Add("Assets/Scene/_hirez/Scenes/BattleScene.unity");
        }

        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64);

        BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions();
        buildPlayerOptions.scenes = sceneList.ToArray();
        buildPlayerOptions.locationPathName = exePath;
        buildPlayerOptions.target = BuildTarget.StandaloneWindows64;
        buildPlayerOptions.options = BuildOptions.Development;

        Debug.Log("Starting Windows v2 build with " + sceneList.Count + " scenes to: " + exePath);

        BuildReport report = BuildPipeline.BuildPlayer(buildPlayerOptions);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log("Windows v2 build SUCCESS: " + summary.totalSize + " bytes written to " + exePath);
            EditorApplication.Exit(0);
        }
        else
        {
            Debug.LogError("Windows v2 build FAILED: Result=" + summary.result + ", Errors=" + summary.totalErrors);
            EditorApplication.Exit(1);
        }
    }

    public static void BuildWindows()
    {
        PlayerSettings.insecureHttpOption = InsecureHttpOption.AlwaysAllowed;

        string buildDir = "D:/DEV/MGame/WorldCards/Builds/Windows";
        if (!Directory.Exists(buildDir))
        {
            Directory.CreateDirectory(buildDir);
        }

        string exePath = Path.Combine(buildDir, "WorldCards.exe");

        List<string> sceneList = new List<string>();
        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
        {
            if (scene.enabled && !string.IsNullOrEmpty(scene.path))
            {
                sceneList.Add(scene.path);
            }
        }

        if (sceneList.Count == 0)
        {
            sceneList.Add("Assets/Scene/Scenes/StartupScene.unity");
            sceneList.Add("Assets/Scene/_hirez/Scenes/BattleScene.unity");
        }

        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64);

        BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions();
        buildPlayerOptions.scenes = sceneList.ToArray();
        buildPlayerOptions.locationPathName = exePath;
        buildPlayerOptions.target = BuildTarget.StandaloneWindows64;
        buildPlayerOptions.options = BuildOptions.Development;

        Debug.Log("Starting Windows build with " + sceneList.Count + " scenes to: " + exePath);

        BuildReport report = BuildPipeline.BuildPlayer(buildPlayerOptions);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log("Windows build SUCCESS: " + summary.totalSize + " bytes written to " + exePath);
            EditorApplication.Exit(0);
        }
        else
        {
            Debug.LogError("Windows build FAILED: Result=" + summary.result + ", Errors=" + summary.totalErrors);
            EditorApplication.Exit(1);
        }
    }
}
