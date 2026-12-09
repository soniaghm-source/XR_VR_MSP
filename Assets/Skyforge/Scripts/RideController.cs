using System.Collections;
using UnityEngine;
using UnityEngine.Splines;
using UnityEngine.UI;

namespace Skyforge
{
    /// <summary>Fait avancer le véhicule sur le trajet (Spline) puis l'arrête à la zone photo.</summary>
    public class RideController : MonoBehaviour
    {
        public SplineAnimate animationTrajet;
        public float compteARebours = 3f;
        public Text ecranInfo;
        public SpatialSound moteur;
        public GameObject[] activerALArrivee;
        [Tooltip("Training before the start: grab a blaster, then shoot once.")]
        public bool tutoriel = true;
        bool _passerTuto;
        public void PasserTuto() => _passerTuto = true;

        public bool TrajetTermine { get; private set; }
        public bool EnCours { get; private set; }

        IEnumerator Start()
        {
            foreach (var go in activerALArrivee) if (go != null) go.SetActive(false);
            if (moteur != null) moteur.Jouer();
            if (tutoriel) yield return Tutoriel();
            for (int i = Mathf.CeilToInt(compteARebours); i > 0; i--)
            {
                Info(Loc.F("TAKE-OFF IN {0}...\nGrab the blasters!", i));
                SkyforgeAudio.PlayAt(SoundType.Bip, transform.position, 0.7f);
                yield return new WaitForSeconds(1f);
            }
            Info(Loc.T("MISSION: destroy the drones!\nShoot the moon rocks!"));
            animationTrajet.Completed += OnArrivee;
            animationTrajet.Play();
            EnCours = true;
        }

        IEnumerator Tutoriel()
        {
            var blasters = FindObjectsByType<Blaster>(FindObjectsSortMode.None);
            bool Tenu() { foreach (var b in blasters) if (b.EstTenu) return true; return false; }

            // Step 1: grab
            Info(Loc.T("TRAINING 1/2\nGrab a blaster:\nhold the SIDE button (middle finger)"));
            SkyforgeAudio.PlayAt(SoundType.Bip, transform.position, 0.6f);
            while (!Tenu() && !_passerTuto) yield return null;
            SkyforgeAudio.PlayAt(SoundType.Validation, transform.position, 0.6f);

            // Step 2: shoot
            int tirs0 = ScoreManager.Instance != null ? ScoreManager.Instance.Tirs : 0;
            Info(Loc.T("TRAINING 2/2\nPull the TRIGGER (index finger)\nto shoot!"));
            while (!_passerTuto && (ScoreManager.Instance == null || ScoreManager.Instance.Tirs <= tirs0)) yield return null;
            SkyforgeAudio.PlayAt(SoundType.Validation, transform.position, 0.6f);
            Info(Loc.T("PERFECT! You're ready.\nTip: grab the 2nd blaster too!"));
            yield return new WaitForSeconds(2.5f);
            if (ScoreManager.Instance != null) ScoreManager.Instance.RemettreAZeroPrecision();
        }

        void OnArrivee()
        {
            if (TrajetTermine) return;
            TrajetTermine = true;
            EnCours = false;
            Info(Loc.T("FINAL TARGET!\nShoot the planet!"));
            SkyforgeAudio.PlayAt(SoundType.Validation, transform.position, 0.9f);
            foreach (var go in activerALArrivee) if (go != null) go.SetActive(true);
        }

        // ---------- Secret level: same ride, harder track (ups, downs, tight turns)
        public SplineContainer trajetSecret;
        public float dureeSecret = 45f;
        public GameObject niveauSecret;
        public GameObject railsSecret;            // pink rails, shown when the planet is destroyed           // targets and robots of the secret track (hidden until unlocked)
        public bool SecretTermine { get; private set; }
        public bool EnNiveauSecret { get; private set; }

        public void LancerNiveauSecret()
        {
            if (trajetSecret == null) { SecretTermine = true; return; }
            if (niveauSecret != null) niveauSecret.SetActive(true);
            animationTrajet.Completed -= OnArrivee;
            animationTrajet.Completed += OnFinSecret;
            animationTrajet.Container = trajetSecret;
            animationTrajet.Duration = dureeSecret;
            animationTrajet.Restart(true);
            EnNiveauSecret = true;
            EnCours = true;
            if (moteur != null) moteur.Jouer();
            Info(Loc.T("SECRET LEVEL!\nHold on tight!"));
        }

        void OnFinSecret()
        {
            if (SecretTermine) return;
            SecretTermine = true;
            EnCours = false;
            Info(Loc.T("SECRET LEVEL COMPLETE!"));
            SkyforgeAudio.PlayAt(SoundType.Validation, transform.position, 0.9f);
        }

        /// <summary>For the tests: jump to the end of the secret track.</summary>
        public void AllerALaFinSecret() { animationTrajet.NormalizedTime = 1f; OnFinSecret(); }

        /// <summary>Pour les tests : saute directement à la fin du trajet.</summary>
        public void AllerALaFin()
        {
            animationTrajet.NormalizedTime = 1f;
            OnArrivee();
        }

        void Info(string t) { if (ecranInfo != null) ecranInfo.text = t; }
    }
}
