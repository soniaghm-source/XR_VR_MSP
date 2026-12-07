using UnityEngine;

namespace Skyforge
{
    /// <summary>Ticket d'embarquement (objet saisissable).</summary>
    public class Ticket : MonoBehaviour
    {
        [Tooltip("Un ticket périmé (isValid = false) sera refusé par le lecteur.")]
        public bool estValide = true;
        [HideInInspector] public bool dejaUtilise;
    }
}
