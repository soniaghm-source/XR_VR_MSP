using UnityEngine;

namespace Skyforge
{
    /// <summary>The giant planet of the final challenge: each laser hit counts.</summary>
    public class GiantPlanet : MonoBehaviour
    {
        public FinalChallenge defi;
        public bool Actif => defi != null && defi.EnCours;
        float _pulse;
        Vector3 _echelle;


        public void Toucher(Vector3 point)
        {
            if (!Actif) return;
            defi.Touche();
            // Remember the real size when not already pulsing (it grows from 0 at the start of the challenge)
            if (_pulse <= 0f) _echelle = transform.localScale;
            _pulse = 1f;
            SkyforgeAudio.PlayAt(SoundType.Bip, point, 0.6f);
        }

        void Update()
        {
            if (_pulse <= 0f) return;
            _pulse = Mathf.MoveTowards(_pulse, 0f, Time.deltaTime * 6f);
            transform.localScale = _echelle * (1f + 0.06f * _pulse);
        }
    }
}
