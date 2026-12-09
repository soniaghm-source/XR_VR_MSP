using UnityEngine;
using UnityEngine.UI;

namespace Skyforge
{
    /// <summary>Gère le score et l'affiche sur le tableau de bord.</summary>
    public class ScoreManager : MonoBehaviour
    {
        public static ScoreManager Instance { get; private set; }
        public Text affichageScore;
        public int Score { get; private set; }
        public int CiblesTouchees { get; private set; }
        public int CiblesTotal { get; private set; }

        void Awake()
        {
            Instance = this;
            CiblesTotal = FindObjectsByType<Target>(FindObjectsSortMode.None).Length;
            Rafraichir();
        }

        public void AjouterPoints(int points)
        {
            Score += points;
            CiblesTouchees++;
            Rafraichir();
        }

        /// <summary>Bonus points (e.g. moon rock destroyed).</summary>
        public void Bonus(int points) { Score += points; Rafraichir(); }

        /// <summary>Penalty (e.g. hit by a moon rock). The score never goes below 0.</summary>
        public void Penalite(int points)
        {
            Score = Mathf.Max(0, Score - points);
            TouchesRecues++;
            Rafraichir();
        }

        public int TouchesRecues { get; private set; }

        void Rafraichir()
        {
            if (affichageScore != null)
                affichageScore.text = Loc.F("SCORE: {0}\nDrones: {1}/{2}  Hits taken: {3}", Score, CiblesTouchees, CiblesTotal, TouchesRecues);
        }
    }
}
