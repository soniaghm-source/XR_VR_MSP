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

        void Rafraichir()
        {
            if (affichageScore != null)
                affichageScore.text = $"SCORE : {Score}\nDrones : {CiblesTouchees}/{CiblesTotal}";
        }
    }
}
