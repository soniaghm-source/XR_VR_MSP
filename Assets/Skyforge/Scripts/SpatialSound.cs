using UnityEngine;

namespace Skyforge
{
    /// <summary>
    /// Source sonore 3D. Mettez un vrai fichier audio dans "Clip Perso" pour remplacer le son généré.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class SpatialSound : MonoBehaviour
    {
        public SoundType sonParDefaut = SoundType.Bip;
        public AudioClip clipPerso;
        [Tooltip("Si coché et qu'aucun Clip Perso n'est fourni, la source reste muette (utile pour la musique).")]
        public bool muetSansClipPerso;
        public bool jouerAuDemarrage;
        public bool enBoucle;
        [Range(0f, 1f)] public float volume = 1f;
        public float distanceMin = 1f;
        public float distanceMax = 25f;
        [Tooltip("Music: same volume everywhere (2D), not coming from one side.")]
        public bool ambiant;

        AudioSource _src;

        public AudioSource Source
        {
            get
            {
                if (_src == null) _src = GetComponent<AudioSource>();
                return _src;
            }
        }

        void Awake()
        {
            SkyforgeAudio.Configure3D(Source, distanceMin, distanceMax);
            if (ambiant) Source.spatialBlend = 0f; // IF ambient music -> 2D, identical in both ears ; ELSE 3D positional sound
            Source.clip = clipPerso != null ? clipPerso : SkyforgeAudio.Get(sonParDefaut);
            Source.loop = enBoucle;
            Source.volume = volume;
        }

        void Start()
        {
            if (jouerAuDemarrage) Jouer();
        }

        public void Jouer()
        {
            if (muetSansClipPerso && clipPerso == null) return;
            if (Source.clip == null) Rafraichir();
            if (enBoucle) { if (!Source.isPlaying) Source.Play(); }
            else Source.PlayOneShot(Source.clip, volume);
        }

        public void Arreter() => Source.Stop();

        /// <summary>Gives the source a fresh generated clip (after an audio reset).</summary>
        public void Rafraichir()
        {
            bool jouait = Source.isPlaying;
            if (clipPerso == null) Source.clip = SkyforgeAudio.Get(sonParDefaut);
            if (jouait && enBoucle) Source.Play();
        }
    }
}
