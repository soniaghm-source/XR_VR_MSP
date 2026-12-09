using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

namespace Skyforge.EditorTools
{
    /// <summary>Réglages et build pour Meta Quest 3 (Android + OpenXR).</summary>
    [InitializeOnLoad]
    public static class SkyforgeQuestBuild
    {
        const string Request = "Temp/skyforge_questbuild.request";
        public const string ApkPath = "Builds/Quest/Skyforge.apk";

        static SkyforgeQuestBuild()
        {
            EditorApplication.delayCall += () =>
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode || !File.Exists(Request)) return;
                File.Delete(Request);
                ConstruireAPK();
            };
        }

        [MenuItem("Skyforge/Réglages Meta Quest 3 (Android)")]
        public static void ReglagesQuest()
        {
            PlayerSettings.companyName = "Skyforge Ecole";
            PlayerSettings.productName = "Skyforge Mission Aster";
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, "com.skyforge.missionaster");
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel32;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.Vulkan, GraphicsDeviceType.OpenGLES3 });
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ASTC;
            SkyforgeSceneBuilder.ConfigurerOpenXR();
            AssetDatabase.SaveAssets();
            Debug.Log("[Skyforge] Réglages Meta Quest 3 appliqués.");
        }

        [MenuItem("Skyforge/Construire l'APK Meta Quest 3")]
        public static void ConstruireAPK()
        {
            ReglagesQuest();
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
                EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            Directory.CreateDirectory(Path.GetDirectoryName(ApkPath));
            var opts = new BuildPlayerOptions
            {
                scenes = new[] { SkyforgeSceneBuilder.HallScene, SkyforgeSceneBuilder.VolScene, SkyforgeSceneBuilder.PhotoScene, SkyforgeSceneBuilder.Manege2Scene },
                locationPathName = ApkPath,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = BuildOptions.None,
            };
            var report = BuildPipeline.BuildPlayer(opts);
            var s = report.summary;
            var msg = $"[Skyforge] Build Quest : {s.result} — {s.totalErrors} erreur(s), {s.totalSize / (1024 * 1024)} Mo, {s.totalTime}";
            File.WriteAllText("Temp/skyforge_questbuild.log", msg + "\n");
            if (s.result == BuildResult.Succeeded) Debug.Log(msg); else Debug.LogError(msg);
        }
    }
}
