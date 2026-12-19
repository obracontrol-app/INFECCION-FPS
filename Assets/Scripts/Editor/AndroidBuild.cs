#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace InfeccionFPS.EditorTools
{
    public static class AndroidBuild
    {
        public static void BuildAndroidApk()
        {
            const string output = "Build/Android/INFECCION-FPS.apk";
            var scenes = EditorBuildSettings.scenes
                .Where(scene => scene.enabled)
                .Select(scene => scene.path)
                .ToArray();

            // CI runners start from a clean checkout. Generate the playable scene
            // automatically when no scene has been committed to Build Settings.
            if (scenes.Length == 0)
            {
                OperationZeroBuilder.Build();
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                scenes = EditorBuildSettings.scenes
                    .Where(scene => scene.enabled)
                    .Select(scene => scene.path)
                    .ToArray();
            }

            if (scenes.Length == 0)
                throw new System.Exception("Operation Zero scene generation failed; no enabled scenes were produced.");

            PlayerSettings.productName = "INFECCIÓN FPS";
            PlayerSettings.companyName = "INFECCIÓN FPS";
            PlayerSettings.applicationIdentifier = "com.infeccionfps.mobile";
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.Android.bundleVersionCode = 1;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel35;
            EditorUserBuildSettings.buildAppBundle = false;

            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = output,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            var report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
                throw new System.Exception("Android build failed: " + report.summary.result +
                    " (" + report.summary.totalErrors + " errors).");
            Debug.Log("INFECCIÓN FPS APK created: " + output + " | " +
                report.summary.totalSize + " bytes | " + report.summary.totalTime);
        }
    }
}
#endif
