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
    }
}
#endif