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

        IEnumerator Start()
        {
            foreach (var go in activerALArrivee) if (go != null) go.SetActive(false);
            if (moteur != null) moteur.Jouer();
            for (int i = Mathf.CeilToInt(compteARebours); i > 0; i--)
            {
                Info($"DÉCOLLAGE DANS {i}...\nAttrapez le blaster !");
                SkyforgeAudio.PlayAt(SoundType.Bip, transform.position, 0.7f);
                yield return new WaitForSeconds(1f);
            }
            Info("MISSION : détruisez les drones !");
            animationTrajet.Completed += OnArrivee;
            animationTrajet.Play();
        }

        void OnArrivee()
        {
            if (TrajetTermine) return;
            TrajetTermine = true;
            Info("ARRIVÉE — ZONE PHOTO\nAppuyez sur PHOTO");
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
