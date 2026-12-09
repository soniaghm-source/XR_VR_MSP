using System.Collections.Generic;
using UnityEngine;

namespace Skyforge
{
    /// <summary>Types de sons générés par code (aucun fichier audio requis).</summary>
    public enum SoundType { Clic, Bip, Erreur, Validation, Laser, Explosion, Ronronnement, Souffle, Obturateur, Ambiance, Musique }

    /// <summary>
    /// Génère des sons procéduraux et crée des AudioSource en audio spatial 3D.
    /// Vous pouvez remplacer n'importe quel son en glissant un vrai AudioClip dans le champ "Clip Perso" de SpatialSound.
    /// </summary>
    public static class SkyforgeAudio
    {
        const int Rate = 44100;
        static readonly Dictionary<SoundType, AudioClip> Cache = new Dictionary<SoundType, AudioClip>();

        /// <summary>
        /// Forgets the generated clips. Needed after AudioSettings.Reset (Quest headset off/on,
        /// app paused): clips made with AudioClip.Create become silent, so they are rebuilt.
        /// </summary>
        public static void ViderCache()
        {
            Cache.Clear();
        }

        public static AudioClip Get(SoundType type)
        {
            if (Cache.TryGetValue(type, out var clip) && clip != null) return clip;
            clip = Build(type);
            Cache[type] = clip;
            return clip;
        }

        /// <summary>Configure une AudioSource en 3D (spatialBlend = 1, atténuation logarithmique).</summary>
        public static void Configure3D(AudioSource src, float minDistance = 1f, float maxDistance = 25f)
        {
            src.spatialBlend = 1f;
            src.rolloffMode = AudioRolloffMode.Logarithmic;
            src.minDistance = minDistance;
            src.maxDistance = maxDistance;
            src.dopplerLevel = 0.3f;
            src.spread = 30f;
            src.playOnAwake = false;
        }

        /// <summary>Joue un son 3D ponctuel à une position du monde.</summary>
        public static void PlayAt(SoundType type, Vector3 position, float volume = 1f, AudioClip overrideClip = null)
        {
            var go = new GameObject("Son3D_" + type);
            go.transform.position = position;
            var src = go.AddComponent<AudioSource>();
            Configure3D(src);
            src.clip = overrideClip != null ? overrideClip : Get(type);
            src.volume = volume;
            src.Play();
            Object.Destroy(go, src.clip.length + 0.1f);
        }

        static AudioClip Build(SoundType type)
        {
            switch (type)
            {
                case SoundType.Clic: return Tone("Clic", 0.05f, t => 1800f, Wave.Square, 0.4f);
                case SoundType.Bip: return Tone("Bip", 0.15f, t => 1000f, Wave.Sine, 0.6f);
                case SoundType.Erreur: return Tone("Erreur", 0.6f, t => (t % 0.2f) < 0.1f ? 180f : 140f, Wave.Square, 0.45f);
                case SoundType.Validation: return Tone("Validation", 0.5f, t => t < 0.17f ? 660f : (t < 0.34f ? 880f : 1320f), Wave.Sine, 0.6f);
                case SoundType.Laser: return Tone("Laser", 0.25f, t => Mathf.Lerp(2200f, 300f, t / 0.25f), Wave.Square, 0.35f);
                case SoundType.Explosion: return Noise("Explosion", 0.9f, 0.3f);
                case SoundType.Souffle: return Noise("Souffle", 1.2f, 0.9f);
                case SoundType.Obturateur: return Noise("Obturateur", 0.15f, 0.05f);
                case SoundType.Ronronnement: return Tone("Ronronnement", 2f, t => 55f + 4f * Mathf.Sin(t * Mathf.PI), Wave.Saw, 0.25f);
                case SoundType.Musique: return Musique();
                case SoundType.Ambiance: return Tone("Ambiance", 4f, t => 110f + 2f * Mathf.Sin(t * Mathf.PI * 0.5f), Wave.Sine, 0.15f);
            }
            return Tone("Vide", 0.1f, t => 440f, Wave.Sine, 0.1f);
        }

        enum Wave { Sine, Square, Saw }

        static AudioClip Tone(string name, float duration, System.Func<float, float> freq, Wave wave, float volume)
        {
            int n = Mathf.CeilToInt(duration * Rate);
            var data = new float[n];
            double phase = 0;
            bool loop = name == "Ronronnement" || name == "Ambiance";
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                phase += 2.0 * Mathf.PI * freq(t) / Rate;
                float s;
                switch (wave)
                {
                    case Wave.Square: s = Mathf.Sin((float)phase) >= 0 ? 1f : -1f; break;
                    case Wave.Saw: s = (float)(((phase / (2 * Mathf.PI)) % 1.0) * 2.0 - 1.0); break;
                    default: s = Mathf.Sin((float)phase); break;
                }
                float env = loop ? 1f : Mathf.Clamp01(t / 0.005f) * Mathf.Clamp01((duration - t) / (duration * 0.4f));
                data[i] = s * env * volume;
            }
            var clip = AudioClip.Create(name, n, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        /// <summary>Petite boucle musicale originale (accords + arpège), générée par code : libre de droits.</summary>
        static AudioClip Musique()
        {
            const float bpm = 96f;
            float temps = 60f / bpm;            // durée d'une noire
            int mesures = 8;                    // 8 mesures de 4 temps
            float duree = mesures * 4 * temps;
            int n = Mathf.CeilToInt(duree * Rate);
            var data = new float[n];
            // Progression : Am - F - C - G (x2), en Hz
            float[][] accords =
            {
                new[] { 220f, 261.63f, 329.63f }, new[] { 174.61f, 220f, 261.63f },
                new[] { 196f, 261.63f, 329.63f }, new[] { 196f, 246.94f, 293.66f },
            };
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                int mesure = (int)(t / (4 * temps)) % accords.Length;
                var acc = accords[mesure];
                float tm = t % (4 * temps);
                // Nappe douce
                float nappe = 0f;
                foreach (var f in acc) nappe += Mathf.Sin(2 * Mathf.PI * f * 0.5f * t) * 0.18f;
                float envNappe = Mathf.Clamp01(tm / 0.3f) * Mathf.Clamp01((4 * temps - tm) / 0.3f);
                // Arpège en croches
                float croche = temps / 2f;
                int pas = (int)(tm / croche);
                float tc = tm % croche;
                float fa = acc[pas % 3] * (pas % 6 < 3 ? 2f : 4f);
                float arp = Mathf.Sin(2 * Mathf.PI * fa * t) * Mathf.Exp(-tc * 9f) * 0.22f;
                // Basse
                float basse = Mathf.Sin(2 * Mathf.PI * acc[0] * 0.25f * t) * 0.25f * Mathf.Exp(-(tm % temps) * 3f);
                data[i] = (nappe * envNappe + arp + basse) * 0.6f;
            }
            // Normalisation : pic à 0.9 pour que la musique soit bien audible
            float pic = 0.001f;
            foreach (var d in data) pic = Mathf.Max(pic, Mathf.Abs(d));
            for (int i = 0; i < n; i++) data[i] *= 0.9f / pic;
            var clip = AudioClip.Create("Musique_Skyforge", n, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        static AudioClip Noise(string name, float duration, float decay)
        {
            int n = Mathf.CeilToInt(duration * Rate);
            var data = new float[n];
            var rng = new System.Random(name.GetHashCode());
            float lp = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                float white = (float)(rng.NextDouble() * 2 - 1);
                lp = Mathf.Lerp(lp, white, 0.15f); // filtre passe-bas simple
                float env = Mathf.Exp(-t / Mathf.Max(0.01f, decay * 0.35f));
                data[i] = lp * env * 0.9f;
            }
            var clip = AudioClip.Create(name, n, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
