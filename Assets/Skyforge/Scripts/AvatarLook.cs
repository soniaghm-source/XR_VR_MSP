using System;
using UnityEngine;
using UnityEngine.UI;

namespace Skyforge
{
    /// <summary>Player's avatar choice, kept between scenes (static).</summary>
    public static class AvatarChoice
    {
        public static int Coiffure;
        public static int Peau;
        public static event Action Changed;

        public static readonly string[] NomsCoiffures = { "Pink afro", "Green mohawk", "Blue spikes", "Yellow pigtails" };
        public static readonly string[] NomsPeaux = { "Alien green", "Ice blue", "Galaxy purple", "Sunset orange" };
        public static readonly Color[] CouleursPeau =
        {
            new Color(0.45f, 0.9f, 0.3f), new Color(0.35f, 0.7f, 1f), new Color(0.65f, 0.35f, 0.95f), new Color(1f, 0.6f, 0.2f)
        };

        public static void CoiffureSuivante() { Coiffure = (Coiffure + 1) % NomsCoiffures.Length; Changed?.Invoke(); }
        public static void PeauSuivante() { Peau = (Peau + 1) % NomsPeaux.Length; Changed?.Invoke(); }
    }

    /// <summary>Applies the chosen hair style and skin colour to an avatar model.</summary>
    public class AvatarLook : MonoBehaviour
    {
        public Renderer[] peau;
        public GameObject[] coiffures;
        public Text etiquette;

        void OnEnable() { AvatarChoice.Changed += Appliquer; Loc.Changed += Appliquer; Appliquer(); }
        void OnDisable() { AvatarChoice.Changed -= Appliquer; Loc.Changed -= Appliquer; }

        // Called by the poke buttons
        public void CoiffureSuivante() => AvatarChoice.CoiffureSuivante();
        public void PeauSuivante() => AvatarChoice.PeauSuivante();

        public void Appliquer()
        {
            if (coiffures != null) for (int i = 0; i < coiffures.Length; i++)
                if (coiffures[i] != null) coiffures[i].SetActive(i == AvatarChoice.Coiffure);
            foreach (var r in peau)
                if (r != null) r.material.color = AvatarChoice.CouleursPeau[AvatarChoice.Peau];
            if (etiquette != null)
                etiquette.text = Loc.F("Hair: {0}\nSkin: {1}", Loc.T(AvatarChoice.NomsCoiffures[AvatarChoice.Coiffure]), Loc.T(AvatarChoice.NomsPeaux[AvatarChoice.Peau]));
        }
    }
}
