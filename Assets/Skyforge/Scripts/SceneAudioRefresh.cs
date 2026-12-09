using UnityEngine;
using UnityEngine.SceneManagement;

namespace Skyforge
{
    /// <summary>
    /// Each time a scene loads (e.g. when you play the ride again), make sure every 3D source
    /// has a valid generated clip, so the blaster "pew pew" always plays.
    /// </summary>
    public static class SceneAudioRefresh
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Init() => SceneManager.sceneLoaded += (s, m) => Verifier();

        static void Verifier()
        {
            foreach (var s in Object.FindObjectsByType<SpatialSound>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (s.clipPerso == null && (s.Source.clip == null || s.Source.clip.loadState == AudioDataLoadState.Failed))
                    s.Rafraichir();
        }
    }
}
