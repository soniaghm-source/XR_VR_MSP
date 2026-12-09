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

        public bool TrajetTermine { get; private set; }
        public bool EnCours { get; private set; }

        IEnumerator Start()
        {
            foreach (var go in activerALArrivee) if (go != null) go.SetActive(false);
            if (moteur != null) moteur.Jouer();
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

        void OnArrivee()
        {
            if (TrajetTermine) return;
            TrajetTermine = true;
            EnCours = false;
            Info(Loc.T("FINAL TARGET!\nShoot the planet!"));
            SkyforgeAudio.PlayAt(SoundType.Validation, transform.position, 0.9f);
            foreach (var go in activerALArrivee) if (go != null) go.SetActive(true);
        }

        /// <summary>Pour les tests : saute directement à la fin du trajet.</summary>
        public void AllerALaFin()
        {
            animationTrajet.NormalizedTime = 1f;
            OnArrivee();
        }

        void Info(string t) { if (ecranInfo != null) ecranInfo.text = t; }
    }
}
