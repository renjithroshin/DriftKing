using UnityEditor;
using UnityEngine;
using System.Linq;
using System.IO;

public static class AutoBuilder
{
    static string[] GetScenes()
    {
        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        if (scenes.Length == 0)
        {
            string sample = "Assets/Scenes/DriftKing_Sample.unity";
            if (File.Exists(sample)) return new[] { sample };
        }
        return scenes;
    }

    static int BuildPlayer(string[] scenes, string outputPath, BuildTarget target, BuildOptions options = BuildOptions.None)
    {
        Debug.Log($"Building {target} -> {outputPath}");
        var res = BuildPipeline.BuildPlayer(scenes, outputPath, target, options);
        if (res.summary != null)
        {
            Debug.Log($"Build result: {res.summary.result} - Time: {res.summary.totalTime}");
            return res.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded ? 0 : 1;
        }
        // Fallback for older API return codes
        return 0;
    }

    public static void BuildWindows()
    {
        string[] scenes = GetScenes();
        string outDir = Path.Combine("Builds", "Windows");
        Directory.CreateDirectory(outDir);
        string exePath = Path.Combine(outDir, "DriftKing.exe");
        int code = BuildPlayer(scenes, exePath, BuildTarget.StandaloneWindows64);
        EditorApplication.Exit(code);
    }

    public static void BuildMacOS()
    {
        string[] scenes = GetScenes();
        string outDir = Path.Combine("Builds", "Mac");
        Directory.CreateDirectory(outDir);
        string appPath = Path.Combine(outDir, "DriftKing.app");
        int code = BuildPlayer(scenes, appPath, BuildTarget.StandaloneOSX);
        EditorApplication.Exit(code);
    }

    public static void BuildWebGL()
    {
        string[] scenes = GetScenes();
        string outDir = Path.Combine("Builds", "WebGL");
        Directory.CreateDirectory(outDir);
        int code = BuildPlayer(scenes, outDir, BuildTarget.WebGL);
        EditorApplication.Exit(code);
    }

    // Convenience: build all platforms
    public static void BuildAll()
    {
        BuildWindows();
        // Note: BuildWindows calls EditorApplication.Exit; when running in batchmode you should call methods individually.
    }
}