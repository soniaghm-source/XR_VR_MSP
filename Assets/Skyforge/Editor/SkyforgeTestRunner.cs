using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace Skyforge.EditorTools
{
    /// <summary>Menu Skyforge > Auto-test : lance le scénario complet en mode Play.</summary>
    [InitializeOnLoad]
    public static class SkyforgeTestRunner
    {
        const string AutoRequest = "Temp/skyforge_runtest.request";

        static SkyforgeTestRunner()
        {
            EditorApplication.delayCall += () =>
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode || !File.Exists(AutoRequest)) return;
                var dossier = File.ReadAllText(AutoRequest).Trim();
                File.Delete(AutoRequest);
                Lancer(dossier);
            };
            EditorApplication.update += () =>
            {
                if (EditorApplication.isPlaying && SessionState.GetBool("skyforge_test", false) && File.Exists(SkyforgeSelfTestPaths.Log))
                {
                    SessionState.SetBool("skyforge_test", false);
                    EditorApplication.isPlaying = false;
                }
            };
        }

        [MenuItem("Skyforge/Auto-test du scénario")]
        static void Menu() => Lancer("");

        static void Lancer(string dossierCaptures)
        {
            EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
            EditorSceneManager.OpenScene(SkyforgeSceneBuilder.HallScene);
            File.WriteAllText(SkyforgeSelfTestPaths.Request, dossierCaptures);
            if (File.Exists(SkyforgeSelfTestPaths.Log)) File.Delete(SkyforgeSelfTestPaths.Log);
            SessionState.SetBool("skyforge_test", true);
            EditorApplication.isPlaying = true;
        }
    }

    static class SkyforgeSelfTestPaths
    {
        public const string Request = "Temp/skyforge_selftest.request";
        public const string Log = "Temp/skyforge_selftest.log";
    }
}
// rev 2
// rev 3
// rev 4
// rev 5
// rev 6
// rev 7
// rev 8
// rev 9
// rev 10
// rev 11
// rev 12
// rev 13
// rev 1796718730
// rev 1796719086
// rev 1796720227
// rev 1796720470
// rev 1796722508
// rev 1796726267
// rev 1796744694
// rev 1796749078
// rev 1796749113
// rev 1796749622
// rev 1796751732
// rev 1796752053
// rev 1796752089
// rev 1796752239
// rev 1796754744
// rev 1796754798
// rev 1796754948
