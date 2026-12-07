using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace Skyforge
{
    /// <summary>Barrière d'accès : le bras pivote pour s'ouvrir.</summary>
    public class Gate : MonoBehaviour
    {
        public Transform brasPivot;
        public Collider colliderBloquant;
        public float angleOuvert = 85f;
        public float duree = 1.2f;
        public SpatialSound sonOuverture;
        [Tooltip("Composants activés quand la barrière s'ouvre (ex. zone de téléportation de l'embarquement).")]
        public Behaviour[] activerALOuverture;
        public UnityEvent onOuverte = new UnityEvent();

        public bool EstOuverte { get; private set; }

        public void Ouvrir()
        {
            if (EstOuverte) return;
            EstOuverte = true;
            StartCoroutine(Animer());
        }

        IEnumerator Animer()
        {
            if (sonOuverture != null) sonOuverture.Jouer();
            var depart = brasPivot.localRotation;
            var fin = Quaternion.Euler(0f, 0f, angleOuvert);
            for (float t = 0; t < 1f; t += Time.deltaTime / duree)
            {
                brasPivot.localRotation = Quaternion.Slerp(depart, fin, Mathf.SmoothStep(0, 1, t));
                yield return null;
            }
            brasPivot.localRotation = fin;
            if (colliderBloquant != null) colliderBloquant.enabled = false;
            foreach (var c in activerALOuverture) if (c != null) c.enabled = true;
            onOuverte.Invoke();
        }
    }
}
