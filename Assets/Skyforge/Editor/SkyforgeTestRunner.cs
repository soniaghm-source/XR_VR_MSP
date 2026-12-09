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
// rev 1796807246
// rev 1796807297
// rev 1796807447
// rev 1796807790
// rev 1796807833
// rev 1796807983
// rev 1796808471
// rev 1796808597
// rev 1796808851
// rev 1796808891
// rev 1796808932
// rev 1796808973
// rev 1796809008
// rev 1796809110
// rev 1796809363
// rev 1796809404
// rev 1796809472
// rev 1796810338
// rev 1796810378
// rev 1796810419
// rev 1796810457
// rev 1796812852
// rev 1796812899
// rev 1796813461
// rev 1796814044
// rev 1796814104
// rev 1796814165
// rev 1796814225
// rev 1796814285
// rev 1796814345
// rev 1796814406
// rev 1796814466
// rev 1796814526
// rev 1796814587
// rev 1796814607
// rev 1796814682
// rev 1796814757
// rev 1796814833
// rev 1796814908
// rev 1796814983
// rev 1796815059
// rev 1796815134
// rev 1796815170
// rev 1796815312
// rev 1796815387
// rev 1796815462
// rev 1796815538
// rev 1796815613
// rev 1796815689
// rev 1796815764
// rev 1796815917
// rev 1796815957
// rev 1796815998
// rev 1796816038
// rev 1796816078
// rev 1796816118
// rev 1796816159
// rev 1796816199
// rev 1796816239
// rev 1796816279
// rev 1796816443
// rev 1796816563
// rev 1796816684
// rev 1796816804
// rev 1796816925
// rev 1796817045
// rev 1796817166
// rev 1796817286
// rev 1796817407
// rev 1796817527
// rev 1796817648
// rev 1796817769
// rev 1796817889
// rev 1796818010
// rev 1796818130
// rev 1796818251
// rev 1796818371
// rev 1796818492
// rev 1796818612
// rev 1796818733
// rev 1796818853
// rev 1796818974
// rev 1796819095
// rev 1796819215
// rev 1796819336
// rev 1796819475
// rev 1796820052
// rev 1796820130
// rev 1796820207
// rev 1796820286
// rev 1796820367
// rev 1796820448
// rev 1796820528
// rev 1796820603
// rev 1796820666
// rev 1796820860
// rev 1796820990
// rev 1796821021
// rev 1796821053
// rev 1796821085
// rev 1796821117
// rev 1796822931
// rev 1796822961
// rev 1796822992
// rev 1796823038
// rev 1796823188
// rev 1796823218
// rev 1796823249
// rev 1796823279
// rev 1796823310
// rev 1796823340
// rev 1796823371
// rev 1796823401
// rev 1796823432
// rev 1796823462
// rev 1796823492
// rev 1796823523
// rev 1796823553
// rev 1796823583
// rev 1796823748
// rev 1796823778
// rev 1796823809
// rev 1796823839
// rev 1796823869
// rev 1796823900
// rev 1796823931
// rev 1796823961
// rev 1796823991
// rev 1796824022
// rev 1796824052
// rev 1796824082
// rev 1796824112
// rev 1796824142
// rev 1796824311
// rev 1796824366
// rev 1796824946
// rev 1796825551
// rev 1796825688
// rev 1796825851
// rev 1796826010
// rev 1796826041
// rev 1796826071
// rev 1796827034
// rev 1796827071
// rev 1796827101
// rev 1796827587
// rev 1796829411
// rev 1796829441
// rev 1796829471
// rev 1796829501
// rev 1796829532
// rev 1796829562
// rev 1796829592
// rev 1796829622
// rev 1796829652
// rev 1796829682
// rev 1796829713
// rev 1796829743
// rev 1796829773
// rev 1796829803
// rev 1796830028
// rev 1796830059
// rev 1796830089
// rev 1796830119
// rev 1796830149
// rev 1796830179
// rev 1796830210
// rev 1796830240
// rev 1796830270
// rev 1796830300
// rev 1796833797
// rev 1796834427
// rev 1796834457
