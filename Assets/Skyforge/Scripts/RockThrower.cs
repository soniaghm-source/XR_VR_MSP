using UnityEngine;

namespace Skyforge
{
    /// <summary>Enemy robot: during the ride, throws moon rocks at the player when close enough.</summary>
    public class RockThrower : MonoBehaviour
    {
        public Transform main;              // where the rock leaves from
        public Transform bras;              // arm that swings when throwing
        public GameObject prefabRoche;
        public float portee = 40f;
        public Vector2 intervalle = new Vector2(3f, 6f);
        public float vitesseRoche = 5f;

        RideController _ride;
        float _prochain;
        float _animBras;
        public bool EstElimine { get; private set; }

        /// <summary>Hit by its own deflected rock: the robot explodes.</summary>
        public void Eliminer()
        {
            if (EstElimine) return;
            EstElimine = true;
            if (ScoreManager.Instance != null) ScoreManager.Instance.Bonus(200);
            SkyforgeAudio.PlayAt(SoundType.Explosion, transform.position, 1f);
            StartCoroutine(Disparaitre());
        }

        System.Collections.IEnumerator Disparaitre()
        {
            Vector3 e = transform.localScale;
            for (float t = 0; t < 0.5f; t += Time.deltaTime)
            {
                transform.localScale = e * (1f - t / 0.5f);
                transform.Rotate(0, 720f * Time.deltaTime, 0);
                yield return null;
            }
            gameObject.SetActive(false);
        }

        void Start()
        {
            _ride = FindFirstObjectByType<RideController>();
            _prochain = Time.time + Random.Range(intervalle.x, intervalle.y);
        }

        void Update()
        {
            if (EstElimine) return;
            var cam = Camera.main;
            if (cam != null) // the robot always faces the player
            {
                var d = cam.transform.position - transform.position; d.y = 0;
                if (d.sqrMagnitude > 0.01f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(d), Time.deltaTime * 2f);
            }
            if (bras != null)
            {
                _animBras = Mathf.MoveTowards(_animBras, 0f, Time.deltaTime * 3f);
                bras.localRotation = Quaternion.Euler(-120f * _animBras, 0, 0);
            }
            if (_ride == null || !_ride.EnCours || cam == null || Time.time < _prochain) return;
            _prochain = Time.time + Random.Range(intervalle.x, intervalle.y);
            if (Vector3.Distance(cam.transform.position, transform.position) > portee) return;

            var roche = Instantiate(prefabRoche, main.position, Random.rotation);
            roche.SetActive(true);
            var mr = roche.GetComponent<MoonRock>();
            mr.vitesse = vitesseRoche;
            mr.lanceur = this;
            CompanionDrone.Signaler(CompanionDrone.Ligne.Attaque);
            mr.Lancer(cam.transform);
            _animBras = 1f;
            SkyforgeAudio.PlayAt(SoundType.Souffle, main.position, 0.5f);
        }
    }
}
