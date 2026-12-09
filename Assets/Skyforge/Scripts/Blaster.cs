using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace Skyforge
{
    /// <summary>
    /// Blaster saisissable. Gâchette (Activate) = tir.
    /// IF / THEN / ELSE : SI le rayon touche une cible -> ALORS +points et son d'explosion ; SINON -> rien (tir manqué).
    /// </summary>
    [RequireComponent(typeof(XRGrabInteractable))]
    public class Blaster : MonoBehaviour
    {
        public Transform canon;
        public float portee = 120f;
        public LineRenderer laser;
        public SpatialSound sonTir;
        [Tooltip("Support où le blaster revient quand on le lâche (il est fixé au véhicule).")]
        public Transform support;

        public int TirsManques { get; private set; }
        XRGrabInteractable _grab;

        void Awake()
        {
            _grab = GetComponent<XRGrabInteractable>();
            if (laser != null) laser.enabled = false;
        }

        void OnEnable()
        {
            _grab.activated.AddListener(OnActivate);
            _grab.selectExited.AddListener(OnRelache);
        }

        void OnDisable()
        {
            _grab.activated.RemoveListener(OnActivate);
            _grab.selectExited.RemoveListener(OnRelache);
        }

        void OnActivate(ActivateEventArgs args) => Tirer();

        public void Tirer()
        {
            if (sonTir != null) sonTir.Jouer();
            Vector3 fin = canon.position + canon.forward * portee;

            if (Physics.Raycast(canon.position, canon.forward, out var hit, portee, ~0, QueryTriggerInteraction.Ignore)
                && hit.collider.GetComponentInParent<Target>() is Target cible && !cible.EstDetruite)
            {
                // ALORS : cible touchée
                fin = hit.point;
                cible.Toucher();
                if (ScoreManager.Instance != null) ScoreManager.Instance.AjouterPoints(cible.points);
                Compter(true);
            }
            else if (hit.collider != null && hit.collider.GetComponentInParent<GiantPlanet>() is GiantPlanet planete && planete.Actif)
            {
                // SINON SI : the giant final planet -> one more hit
                fin = hit.point;
                planete.Toucher(hit.point);
                Compter(true);
            }
            else if (hit.collider != null && hit.collider.GetComponentInParent<MoonRock>() is MoonRock roche)
            {
                // SINON SI : moon rock shot down -> bonus
                fin = hit.point;
                roche.Detruire();
                Compter(true);
            }
            else
            {
                // SINON : rien ne se passe (on compte juste le tir manqué)
                if (hit.collider != null) fin = hit.point;
                TirsManques++;
                Compter(false);
            }

            if (laser != null) StartCoroutine(Flash(fin));
        }

        /// <summary>Accuracy counter. Shots fired before the ride starts are training.</summary>
        static void Compter(bool reussi)
        {
            if (ScoreManager.Instance != null) ScoreManager.Instance.EnregistrerTir(reussi);
        }

        public bool EstTenu => _grab != null && _grab.isSelected;

        IEnumerator Flash(Vector3 fin)
        {
            laser.enabled = true;
            laser.SetPosition(0, canon.position);
            laser.SetPosition(1, fin);
            yield return new WaitForSeconds(0.06f);
            laser.enabled = false;
        }

        void OnRelache(SelectExitEventArgs args)
        {
            if (support != null) StartCoroutine(RetourSupport());
        }

        IEnumerator RetourSupport()
        {
            yield return new WaitForSeconds(0.5f);
            if (_grab.isSelected) yield break;
            var rb = GetComponent<Rigidbody>();
            if (rb != null) { rb.isKinematic = true; }
            transform.SetParent(support, false);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
        }
    }
}
