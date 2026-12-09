using UnityEngine;
using UnityEngine.UI;

namespace Skyforge
{
    /// <summary>High-score board in the Hall: best score of ride 1 and best time of ride 2 (saved on the headset).</summary>
    public class HighScores : MonoBehaviour
    {
        public const string CleScore = "Skyforge_BestScore";
        public const string ClePrecision = "Skyforge_BestAccuracy";
        public const string CleTempsKart = "Skyforge_BestKartTime";

        public Text texteManege1, texteManege2;

        void Start() => Rafraichir();

        void OnEnable() => Loc.Changed += Rafraichir;
        void OnDisable() => Loc.Changed -= Rafraichir;

        public void Rafraichir()
        {
            int score = PlayerPrefs.GetInt(CleScore, 0);
            float temps = PlayerPrefs.GetFloat(CleTempsKart, 0f);
            // IF nobody has played yet -> invite ; ELSE show the record
            if (texteManege1 != null)
                texteManege1.text = score > 0 ? Loc.F("{0} pts\naccuracy {1}%", score, PlayerPrefs.GetInt(ClePrecision, 0)) : Loc.T("No record yet!");
            if (texteManege2 != null)
                texteManege2.text = temps > 0f ? Loc.F("{0} s", temps.ToString("0.00")) : Loc.T("No record yet!");
        }

        /// <summary>Saves a kart time if it is the best one. Returns true for a new record.</summary>
        public static bool SauverTempsKart(float t)
        {
            float meilleur = PlayerPrefs.GetFloat(CleTempsKart, 0f);
            if (meilleur > 0f && t >= meilleur) return false;
            PlayerPrefs.SetFloat(CleTempsKart, t);
            PlayerPrefs.Save();
            return true;
        }
    }
}
