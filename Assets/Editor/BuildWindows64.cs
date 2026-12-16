#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace TNTruckSim.Editor
{
    /// <summary>
    /// Builds the standalone Windows 64-bit executable into Build/TNTruckSimulator.exe
    /// with all required _Data and UnityPlayer.dll dependencies.
    /// </summary>
    public static class BuildWindows64
    {
        [MenuItem("TN Truck Sim/Build Windows 64-bit Demo")]
        public static void Build()
        {
            TNProjectGenerator.GenerateAll();

            string buildDir = Path.GetFullPath("Build");
            Directory.CreateDirectory(buildDir);
            string exePath = Path.Combine(buildDir, "TNTruckSimulator.exe");

            string[] scenes =
            {
                "Assets/Scenes/Boot.unity",
                "Assets/Scenes/MainMenu.unity",
                "Assets/Scenes/Garage.unity",
                "Assets/Scenes/TamilNaduWorld.unity",
                "Assets/Scenes/MissionLocations.unity"
            };

            BuildPlayerOptions opts = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = exePath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(opts);
            if (report.summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"[TN Truck Sim] Windows 64-bit build succeeded: {exePath} ({report.summary.totalSize / (1024f * 1024f):0.0} MB)");
            }
            else
            {
                Debug.LogError($"[TN Truck Sim] Build failed: {report.summary.result}");
            }
        }
    }
}
#endif
