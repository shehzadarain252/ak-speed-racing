using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace AKSpeedRacing
{
    /// <summary>
    /// Editor-only Android build entry points (CLI / CI use).
    /// Reads the version from PlayerSettings. Requires a Unity Android
    /// module install and, for CI, a Unity license activation — see
    /// README.md and the GitHub Actions workflow notes.
    /// </summary>
    public static class BuildScript
    {
        private static string[] EnabledScenes
        {
            get
            {
                return new string[]
                {
                    "Assets/Scenes/MainMenu.unity",
                    "Assets/Scenes/Race.unity"
                };
            }
        }

        [MenuItem("AK Speed Racing/Build Android APK")]
        public static void BuildAndroidAPK()
        {
            BuildAndroid("AKSpeedRacing.apk", BuildOptions.None);
        }

        [MenuItem("AK Speed Racing/Build Android AAB")]
        public static void BuildAndroidAAB()
        {
            BuildAndroid("AKSpeedRacing.aab", BuildOptions.None);
        }

        private static void BuildAndroid(string fileName, BuildOptions options)
        {
            // Output under lowercase "build/Android": game-ci's unity-builder
            // expects the APK at build/<targetPlatform>/<buildName>.apk and
            // reports the step failed when it is not there, even though
            // Unity's own build succeeded (run 46180516501 built the APK
            // fine at Builds/Android/ but the step still failed with
            // exit code 1 because game-ci could not find build/Android/).
            // The workflow's Upload APK step also reads build/Android.
            string outputPath = System.IO.Path.Combine("build/Android", fileName);

            BuildPlayerOptions buildOptions = new BuildPlayerOptions();
            buildOptions.scenes = EnabledScenes;
            buildOptions.locationPathName = outputPath;
            buildOptions.target = BuildTarget.Android;
            buildOptions.options = options;

            Debug.Log("[BuildScript] Building " + fileName + " (version "
                + PlayerSettings.bundleVersion + ", bundle "
                + PlayerSettings.GetApplicationIdentifier(BuildTargetGroup.Android) + ")");

            BuildReport report = BuildPipeline.BuildPlayer(buildOptions);
            BuildSummary summary = report.summary;
            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log("[BuildScript] Build succeeded: " + summary.outputPath + " (" + summary.totalSize + " bytes)");
            }
            else
            {
                Debug.LogError("[BuildScript] Build failed: " + summary.result);
            }
        }
    }
}
