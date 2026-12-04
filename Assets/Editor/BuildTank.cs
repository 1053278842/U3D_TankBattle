using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>构建 Windows x64（开始界面 → 战斗）。</summary>
public static class BuildTank
{
    [MenuItem("Build/Windows x64")]
    public static void BuildWindows()
    {
        string[] scenes =
        {
            "Assets/scenes/BeforeGame.unity",
            "Assets/scenes/game.unity"
        };

        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.runInBackground = true;

        Directory.CreateDirectory("Build");

        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = "Build/TankBattle.exe",
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        Debug.Log("Build result: " + report.summary.result);
        if (report.summary.result != BuildResult.Succeeded)
        {
            EditorApplication.Exit(1);
        }
    }
}