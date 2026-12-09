using UnityEngine;
using UnityEngine.UI;

namespace Skyforge
{
    /// <summary>Language buttons of the character creator.</summary>
    public class LanguageSelector : MonoBehaviour
    {
        public void ChoisirAnglais() => Loc.Choisir(Langue.Anglais);
        public void ChoisirFrancais() => Loc.Choisir(Langue.Francais);
        public void ChoisirPortugais() => Loc.Choisir(Langue.Portugais);
    }
}
