using UnityEngine;

namespace Skyforge
{
    /// <summary>
    /// Moon rock thrown by an enemy robot. It flies toward the player's head.
    /// IF it is shot -> it explodes (+points). ELSE IF it reaches the player -> points are lost.
    /// </summary>
    public class MoonRock : MonoBehaviour
    {
        public float vitesse = 5f;
        public float duree = 10f;
        public int pointsSiDetruite = 50;
        public int penaliteSiTouche = 100;
        public RockThrower lanceur;      // the robot who threw it
        bool _renvoyee;
        float _finDeVie = float.MaxValue;
        public bool EstRenvoyee => _renvoyee;

        /// <summary>Destroyed by the companion drone (no points).</summary>
        public void Pulveriser()
        {
            if (_fini) return;
            _fini = true;
            SkyforgeAudio.PlayAt(SoundType.Explosion, transform.position, 0.5f);
            Destroy(gameObject);
        }

        Transform _cible;
        Vector3 _rotation;
        bool _fini;

        public void Lancer(Transform cible)
        {
            _cible = cible;
            _rotation = Random.insideUnitSphere * 200f;
            _finDeVie = Time.time + duree;
        }

        void Update()
        {
            if (_fini) return;
            transform.Rotate(_rotation * Time.deltaTime);
            if (_renvoyee)
            {
                // Deflected rock flies back to its robot and destroys it
                if (lanceur == null) { Destroy(gameObject); return; }
                transform.position = Vector3.MoveTowards(transform.position, lanceur.transform.position, vitesse * 3f * Time.deltaTime);
                if (Vector3.Distance(transform.position, lanceur.transform.position) < 0.8f)
                {
                    _fini = true;
                    lanceur.Eliminer();
                    Destroy(gameObject);
                }
                return;
            }
            if (_cible == null || Time.time > _finDeVie) { if (_cible != null) Destroy(gameObject); return; }
            transform.position = Vector3.MoveTowards(transform.position, _cible.position, vitesse * Time.deltaTime);
            if (Vector3.Distance(transform.position, _cible.position) < 0.6f)
            {
                // The rock hits the player: lose points
                _fini = true;
                if (ScoreManager.Instance != null) ScoreManager.Instance.Penalite(penaliteSiTouche);
                CompanionDrone.Signaler(CompanionDrone.Ligne.Touche);
                SkyforgeAudio.PlayAt(SoundType.Erreur, _cible.position, 1f);
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// Hit by the laser. IF its robot is still alive -> the rock is sent back to it ;
        /// ELSE -> the rock just explodes.
        /// </summary>
        public void Detruire()
        {
            if (_fini || _renvoyee) return;
            if (lanceur != null && !lanceur.EstElimine)
            {
                _renvoyee = true;
                CompanionDrone.Signaler(CompanionDrone.Ligne.Renvoi);
                SkyforgeAudio.PlayAt(SoundType.Laser, transform.position, 0.8f);
                return;
            }
            _fini = true;
            if (ScoreManager.Instance != null) ScoreManager.Instance.Bonus(pointsSiDetruite);
            SkyforgeAudio.PlayAt(SoundType.Explosion, transform.position, 0.8f);
            Destroy(gameObject);
        }
    }
}
