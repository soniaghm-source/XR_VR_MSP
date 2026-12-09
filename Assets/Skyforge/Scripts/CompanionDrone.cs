using System;
using UnityEngine;
using UnityEngine.UI;

namespace Skyforge
{
    /// <summary>
    /// "Bip", the little companion drone: flies beside the shuttle, talks with comic-book speech bubbles
    /// at key moments and sometimes zaps a moon rock to protect the player.
    /// </summary>
    public class CompanionDrone : MonoBehaviour
    {
        public enum Ligne { Intro, Go, Attaque, Protege, Renvoi, Touche, Geant, Planete, Bravo }

        static readonly string[] Textes =
        {
            "Hi! I'm Bip, your co-pilot!\nGrab your blasters!",
            "Here we go!\nShoot the red drones!",
            "Watch out,\nenemies are attacking!",
            "Hold on,\nI'll protect you!",
            "Nice shot!\nSend it back!",
            "Ouch!\nAre you okay?",
            "A giant robot!\nAim between its punches!",
            "A giant planet!\nShoot it fast!",
            "Well done, hero!\nSmile for the photo!",
        };

        // Events sent by the other scripts
        public static event Action<Ligne> Evenement;
        public static void Signaler(Ligne l) => Evenement?.Invoke(l);

        public Transform bulle;              // speech bubble (always faces the player)
        public Text texteBulle;
        public float dureeBulle = 3.5f;
        public Transform modele;             // drone model (bobbing)
        public Transform robotGeant;
        public RideController ride;
        public LineRenderer laser;
        public float distanceProtection = 7f;
        public float delaiProtection = 9f;

        float _prochaineProtection, _prochaineAttaque, _finBulle;
        bool _go, _geant, _planete;
        Vector3 _basModele, _echelleBulle;

        void OnEnable() => Evenement += Reagir;
        void OnDisable() => Evenement -= Reagir;

        void Start()
        {
            if (modele != null) _basModele = modele.localPosition;
            if (bulle != null) { _echelleBulle = bulle.localScale; bulle.gameObject.SetActive(false); }
            _prochaineProtection = Time.time + 12f;
            Invoke(nameof(DireIntro), 0.5f);
        }

        void DireIntro() => Dire(Ligne.Intro, true);

        void Reagir(Ligne l)
        {
            // IF an enemy attack -> warn, at most every 10 s ; ELSE show the line if no bubble is open
            if (l == Ligne.Attaque)
            {
                if (Time.time < _prochaineAttaque) return;
                _prochaineAttaque = Time.time + 10f;
            }
            Dire(l, l == Ligne.Touche || l == Ligne.Planete || l == Ligne.Bravo);
        }

        public void Dire(Ligne l, bool forcer = false)
        {
            if (bulle == null || texteBulle == null) return;
            if (Time.time < _finBulle && !forcer) return;
            texteBulle.text = Loc.T(Textes[(int)l]);
            bulle.gameObject.SetActive(true);
            bulle.localScale = _echelleBulle * 0.2f;
            _finBulle = Time.time + dureeBulle;
            SkyforgeAudio.PlayAt(SoundType.Bip, transform.position, 0.35f);
        }

        void Update()
        {
            var cam = Camera.main;
            // Speech bubble: pops in, faces the player, closes after a few seconds
            if (bulle != null && bulle.gameObject.activeSelf)
            {
                if (Time.time > _finBulle) bulle.gameObject.SetActive(false);
                bulle.localScale = Vector3.MoveTowards(bulle.localScale, _echelleBulle, Time.deltaTime * 4f * _echelleBulle.x);
                if (cam != null) bulle.rotation = Quaternion.LookRotation(bulle.position - cam.transform.position);
            }
            // Little hover animation
            if (modele != null)
                modele.localPosition = _basModele + new Vector3(Mathf.Sin(Time.time * 0.9f) * 0.08f, Mathf.Sin(Time.time * 2.1f) * 0.06f, 0);
            if (cam != null && modele != null)
            {
                Vector3 d = cam.transform.position - modele.position; d.y = 0;
                if (d.sqrMagnitude > 0.01f) modele.rotation = Quaternion.Slerp(modele.rotation, Quaternion.LookRotation(d), Time.deltaTime * 3f);
            }
            if (ride == null) return;

            if (!_go && ride.EnCours) { _go = true; Dire(Ligne.Go, true); }
            if (!_geant && ride.EnCours && robotGeant != null && cam != null &&
                Vector3.Distance(cam.transform.position, robotGeant.position) < 35f) { _geant = true; Dire(Ligne.Geant, true); }
            if (!_planete && ride.TrajetTermine) { _planete = true; Dire(Ligne.Planete, true); }

            // Protection: sometimes Bip zaps a rock that gets close to the player
            if (ride.EnCours && cam != null && Time.time > _prochaineProtection)
            {
                foreach (var r in FindObjectsByType<MoonRock>(FindObjectsSortMode.None))
                {
                    if (r.EstRenvoyee || Vector3.Distance(r.transform.position, cam.transform.position) > distanceProtection) continue;
                    _prochaineProtection = Time.time + delaiProtection;
                    Dire(Ligne.Protege, true);
                    if (laser != null) StartCoroutine(Tir(r.transform.position));
                    r.Pulveriser();
                    break;
                }
            }
        }

        System.Collections.IEnumerator Tir(Vector3 cible)
        {
            laser.enabled = true;
            laser.SetPosition(0, modele != null ? modele.position : transform.position);
            laser.SetPosition(1, cible);
            SkyforgeAudio.PlayAt(SoundType.Laser, transform.position, 0.6f);
            yield return new WaitForSeconds(0.15f);
            laser.enabled = false;
        }
    }
}
