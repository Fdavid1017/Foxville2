using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class FoxvilleWindowsBuild
{
    public static void BuildFromCommandLine()
    {
        string version = Environment.GetCommandLineArgs()
            .SkipWhile(argument => argument != "-foxvilleVersion")
            .Skip(1)
            .FirstOrDefault();
        Build(version);
    }

    public static void Build(string version)
    {
        if (version == null || !Regex.IsMatch(version, @"\A(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\z"))
            throw new BuildFailedException("Use -foxvilleVersion MAJOR.MINOR.PATCH.");

        string directory = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Builds", "Windows", version));
        if (Directory.Exists(directory) && Directory.EnumerateFileSystemEntries(directory).Any())
            throw new BuildFailedException($"Choose an empty export directory: {directory}");

        string[] scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray();
        if (scenes.Length == 0)
            throw new BuildFailedException("The selected build profile has no enabled scenes.");

        string previousVersion = PlayerSettings.bundleVersion;
        try
        {
            PlayerSettings.bundleVersion = version;
            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = Path.Combine(directory, "Foxville.exe"),
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            });

            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException($"Foxville Windows build {version}: {report.summary.result}");

            File.WriteAllText(Path.Combine(directory, "foxville-build-version.txt"), version);
            Debug.Log($"Foxville Windows build {version}: {directory}");
        }
        finally
        {
            PlayerSettings.bundleVersion = previousVersion;
            AssetDatabase.SaveAssetIfDirty(AssetDatabase.GUIDFromAssetPath("ProjectSettings/ProjectSettings.asset"));
        }
    }
}
