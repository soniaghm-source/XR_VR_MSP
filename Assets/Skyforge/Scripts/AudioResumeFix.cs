using UnityEngine;

namespace Skyforge
{
    /// <summary>
    /// Quest fix: if the app started while the headset was off, Android pauses the audio
    /// and it may not come back. When the app regains focus, we unpause and restart looping sounds.
    /// </summary>
    public class AudioResumeFix : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Create()
        {
            var go = new GameObject("AudioResumeFix");
            DontDestroyOnLoad(go);
            go.AddComponent<AudioResumeFix>();
        }

        void OnApplicationFocus(bool focus) { if (focus) Relancer(); }
        void OnApplicationPause(bool paused) { if (!paused) Relancer(); }

        void Relancer()
        {
            AudioListener.pause = false;
            AudioListener.volume = 1f;
            var cfg = AudioSettings.GetConfiguration();
            AudioSettings.Reset(cfg); // reopens the audio output (this stops all sounds)
            foreach (var s in FindObjectsByType<SpatialSound>(FindObjectsSortMode.None))
                if (s.enBoucle && s.jouerAuDemarrage) { s.Source.Stop(); s.Jouer(); }
        }
    }
}
