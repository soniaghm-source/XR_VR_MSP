using UnityEngine;
using UnityEngine.UI;

namespace Skyforge
{
    /// <summary>Static UI text that follows the chosen language.</summary>
    [RequireComponent(typeof(Text))]
    public class LocalizedText : MonoBehaviour
    {
        public string cle;
        void OnEnable() { Loc.Changed += Maj; Maj(); }
        void OnDisable() { Loc.Changed -= Maj; }
        void Maj() { var t = GetComponent<Text>(); if (t != null && !string.IsNullOrEmpty(cle)) t.text = Loc.T(cle); }
    }
}
