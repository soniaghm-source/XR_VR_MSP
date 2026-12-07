using System.Collections;
using UnityEngine;

namespace Skyforge
{
    /// <summary>Cible (drone d'entraînement). Tourne et flotte ; explose quand elle est touchée.</summary>
    public class Target : MonoBehaviour
    {
        public int points = 100;
        public float vitesseRotation = 60f;
        public float amplitudeFlottement = 0.3f;

        public bool EstDetruite { get; private set; }
        Vector3 _posDepart;
        float _phase;

        void Start()
        {
            _posDepart = transform.localPosition;
            _phase = Random.value * 10f;
        }

        void Update()
        {
            if (EstDetruite) return;
            transform.Rotate(0f, vitesseRotation * Time.deltaTime, 0f, Space.Self);
            transform.localPosition = _posDepart + Vector3.up * Mathf.Sin(Time.time * 1.5f + _phase) * amplitudeFlottement;
        }

        public void Toucher()
        {
            if (EstDetruite) return;
            EstDetruite = true;
            SkyforgeAudio.PlayAt(SoundType.Explosion, transform.position, 1f);
            StartCoroutine(Disparaitre());
        }

        IEnumerator Disparaitre()
        {
            var depart = transform.localScale;
            for (float t = 0; t < 1f; t += Time.deltaTime / 0.35f)
            {
                transform.localScale = Vector3.Lerp(depart * 1.4f, Vector3.zero, t);
                yield return null;
            }
            gameObject.SetActive(false);
        }
    }
}
