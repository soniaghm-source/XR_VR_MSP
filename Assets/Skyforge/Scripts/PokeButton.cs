using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace Skyforge
{
    /// <summary>
    /// Bouton physique "poke" : on l'enfonce avec le doigt / la manette (XRPokeFilter).
    /// Fonctionne aussi avec le rayon (sélection) pour faciliter les tests au simulateur.
    /// </summary>
    [RequireComponent(typeof(XRSimpleInteractable))]
    public class PokeButton : MonoBehaviour
    {
        [Tooltip("Partie mobile du bouton (s'enfonce quand on appuie).")]
        public Transform capuchon;
        public float profondeurEnfoncement = 0.012f;
        public float delaiEntreAppuis = 0.6f;
        public UnityEvent onPressed = new UnityEvent();

        XRSimpleInteractable _interactable;
        Vector3 _posRepos;
        float _dernierAppui = -10f;
        float _enfonce;

        void Awake()
        {
            _interactable = GetComponent<XRSimpleInteractable>();
            if (capuchon != null) _posRepos = capuchon.localPosition;
        }

        void OnEnable() => _interactable.selectEntered.AddListener(OnSelect);
        void OnDisable() => _interactable.selectEntered.RemoveListener(OnSelect);

        void OnSelect(SelectEnterEventArgs args) => Appuyer();

        /// <summary>Déclenche le bouton (appelé par l'interaction, ou par code pour les tests).</summary>
        public void Appuyer()
        {
            if (Time.time - _dernierAppui < delaiEntreAppuis) return;
            _dernierAppui = Time.time;
            _enfonce = 1f;
            SkyforgeAudio.PlayAt(SoundType.Clic, transform.position, 0.8f);
            onPressed.Invoke();
        }

        void Update()
        {
            if (capuchon == null) return;
            _enfonce = Mathf.MoveTowards(_enfonce, 0f, Time.deltaTime * 4f);
            capuchon.localPosition = _posRepos + Vector3.forward * (profondeurEnfoncement * _enfonce);
        }
    }
}
