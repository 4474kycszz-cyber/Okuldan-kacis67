#if UNITY_EDITOR
using DarkSchool;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DarkSchool.Editor
{
    public static class CreateKaranlikOkulScene
    {
        [MenuItem("Karanlik Okul/Build Playable Scene")]
        public static void BuildScene()
        {
            PlayerSettings.companyName = "DarkSchoolStudio";
            PlayerSettings.productName = "Karanlik Okul";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.runInBackground = true;
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.darkschool.karanlikokul");
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.iOS, "com.darkschool.karanlikokul");
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.iOS.targetOSVersionString = "13.0";

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("KARANLIK OKUL — GAME");
            root.AddComponent<GameRuntimeBootstrap>();
            var ambient = new GameObject("Ambient Light").AddComponent<Light>();
            ambient.type = LightType.Directional;
            ambient.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
            ambient.intensity = 1.15f;
            ambient.color = new Color(1f, .91f, .79f);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(.42f,.52f,.62f);
            RenderSettings.ambientEquatorColor = new Color(.28f,.30f,.29f);
            RenderSettings.ambientGroundColor = new Color(.12f,.13f,.12f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(.48f,.53f,.55f);
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogDensity = .008f;
            if (!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets","Scenes");
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/KaranlikOkul.unity");
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/KaranlikOkul.unity", true) };
            AssetDatabase.SaveAssets();
            Debug.Log("Karanlik Okul scene created. Press Play to test the runtime-built level.");
        }
        // CI entry point: creates the scene and builds an Android APK.
        public static void BuildAndroid()
        {
            try
            {
                BuildScene();
                EditorUserBuildSettings.SwitchActiveBuildTarget(
                    BuildTargetGroup.Android, BuildTarget.Android);
                PlayerSettings.Android.targetArchitectures =
                    UnityEditor.Android.AndroidArchitecture.ARM64 |
                    UnityEditor.Android.AndroidArchitecture.ARMv7;

                var enabledScenes = System.Array.FindAll(
                    EditorBuildSettings.scenes, scene => scene.enabled);
                var scenePaths = System.Array.ConvertAll(enabledScenes, scene => scene.path);
                if (scenePaths.Length == 0)
                    throw new System.Exception("No enabled scenes were found for the Android build.");

                var projectRoot = System.IO.Directory.GetParent(Application.dataPath).FullName;
                var outputDirectory = System.IO.Path.Combine(projectRoot, "Builds", "Android");
                System.IO.Directory.CreateDirectory(outputDirectory);
                var options = new BuildPlayerOptions
                {
                    scenes = scenePaths,
                    locationPathName = System.IO.Path.Combine(outputDirectory, "KaranlikOkul.apk"),
                    target = BuildTarget.Android,
                    options = BuildOptions.None
                };
                var report = BuildPipeline.BuildPlayer(options);
                if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
                    throw new System.Exception("Android build failed: " + report.summary.result);
                Debug.Log("Android APK created: " + options.locationPathName);
                EditorApplication.Exit(0);
            }
            catch (System.Exception exception)
            {
                Debug.LogException(exception);
                EditorApplication.Exit(1);
            }
        }
    }
}
#endif