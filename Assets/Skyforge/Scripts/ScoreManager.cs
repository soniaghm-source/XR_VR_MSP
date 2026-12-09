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

        // ---------- Accuracy: shots fired vs shots that hit something (target, robot rock, planet)
        public int Tirs { get; private set; }
        public int TirsReussis { get; private set; }
        public int Precision => Tirs == 0 ? 0 : Mathf.RoundToInt(100f * TirsReussis / Tirs);

        public void EnregistrerTir(bool reussi)
        {
            Tirs++;
            if (reussi) TirsReussis++;
            Rafraichir();
        }

        /// <summary>Training shots before the start don't count.</summary>
        public void RemettreAZeroPrecision() { Tirs = 0; TirsReussis = 0; Rafraichir(); }

        /// <summary>Saves the best score and accuracy (shown on the Hall high-score board).</summary>
        public void SauverRecord()
        {
            if (Score > PlayerPrefs.GetInt(HighScores.CleScore, 0))
            {
                PlayerPrefs.SetInt(HighScores.CleScore, Score);
                PlayerPrefs.SetInt(HighScores.ClePrecision, Precision);
            }
            PlayerPrefs.Save();
        }

        void Rafraichir()
        {
            if (affichageScore != null)
                affichageScore.text = Loc.F("SCORE: {0}\nDrones: {1}/{2}  Hits taken: {3}\nAccuracy: {4}% ({5}/{6})", Score, CiblesTouchees, CiblesTotal, TouchesRecues, Precision, TirsReussis, Tirs);
        }
    }
}
