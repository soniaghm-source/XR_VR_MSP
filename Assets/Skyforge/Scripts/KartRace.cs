using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;
using UnityEngine.UI;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit;

namespace Skyforge
{
    /// <summary>
    /// Ride 2: 25-second kart race against a robot.
    /// Hold a trigger (or push a stick forward) to accelerate. The robot winks at you before the start.
    /// </summary>
    public class KartRace : MonoBehaviour
    {
        public SplineContainer piste;
        public Transform kartJoueur, kartBot;
        public float voieJoueur = -1.3f, voieBot = 1.3f;
        public float duree = 40f;
        public float vMax = 17f, acceleration = 7f, freinage = 5f;
        public float vBot = 15f;

        [Header("Track")]
        public bool boucle = false;                 // false = one long track, finish line 30 m before the end
        public float[] obstaclesDistance = new float[0];
        public float[] obstaclesLateral = new float[0];
        bool[] _obstacleTouche;

        [Header("Steering wheel (Wii style)")]
        public Transform mainGauche, mainDroite;   // (unused, kept for the scene)
        public bool inverserDirection = false;      // flips which way the kart turns
        public Transform volant;                   // wheel model, turns around its local Z
        public float angleMaxMains = 45f;          // hand roll for full lock
        public float largeurPiste = 3.3f;          // half width of the road
        public float vitesseLaterale = 1.0f;
        public float derive = 0.003f;              // corners push the kart outwards

        [Header("Screens")]
        public Text ecranKart;
        public Text panneauDepart;
        public Renderer[] feux;
        public Material matFeuEteint, matFeuRouge, matFeuVert;
        public GameObject boutonRetour;

        [Header("Robot")]
        public Transform teteBot;
        public Transform oeilDroit;
        public GameObject bulleBot;
        public Text texteBulle;
        public SpatialSound moteur;

        float _longueur, _dJ, _dB, _vJ, _vB, _chrono, _latJ, _braquage, _distanceCourse;
        int _nbTours;
        bool _botArrive, _joueurArrive, _passerTuto;
        public void PasserTuto() => _passerTuto = true;
        // ---------- Hooks for the editor self-test
        public bool EnCourse => _course;
        public float Lateral => _latJ;
        public float Braquage => _braquage;
        public float Chrono => _chrono;
        public bool RobotArrive => _botArrive;
        public bool JoueurArrive => _joueurArrive;
        [System.NonSerialized] public float gazTest = -1f;
        public void SimulerPrises(params Transform[] mains) { _prises.Clear(); foreach (var m in mains) _prises[m] = AngleMain(m); _angleAuGrab = _angleVolant; }
        public void LacherTout() { _prises.Clear(); _angleAuGrab = _angleVolant; }
        public bool Termine => _joueurArrive && boutonRetour != null && boutonRetour.activeSelf;
        bool _course;
        Quaternion _teteRepos;
        readonly List<InputDevice> _manettes = new List<InputDevice>();

        IEnumerator Start()
        {
            _longueur = piste.CalculateLength();
            _latJ = voieJoueur;
            // IF the track is a loop -> a number of laps ; ELSE -> one run to the finish line
            if (boucle)
            {
                _nbTours = Mathf.Max(1, Mathf.RoundToInt(vBot * duree / _longueur));
                _distanceCourse = _nbTours * _longueur;
            }
            else { _nbTours = 1; _distanceCourse = _longueur - 30f; }
            _obstacleTouche = new bool[obstaclesDistance.Length];
            vBot = _distanceCourse / duree;
            Placer(kartJoueur, 0f, voieJoueur);
            Placer(kartBot, 0f, voieBot);
            if (boutonRetour != null) boutonRetour.SetActive(false);
            if (bulleBot != null) bulleBot.SetActive(false);
            Feux(matFeuEteint, matFeuEteint, matFeuEteint);
            if (teteBot != null) _teteRepos = teteBot.localRotation;
            Annonce(Loc.T("Look to your right!"));
            yield return new WaitForSeconds(1.5f);

            // The robot turns its head towards the player and winks: "good luck!"
            var cam = Camera.main;
            if (teteBot != null && cam != null)
            {
                Quaternion depart = teteBot.rotation;
                // Turn the head (in world space) by the yaw needed to face the player
                Vector3 versJoueur = cam.transform.position - teteBot.position; versJoueur.y = 0;
                Vector3 avant = kartBot.forward; avant.y = 0;
                Quaternion cible = Quaternion.FromToRotation(avant.normalized, versJoueur.normalized) * depart;
                for (float t = 0; t < 1f; t += Time.deltaTime * 1.5f)
                {
                    teteBot.rotation = Quaternion.Slerp(depart, cible, Mathf.SmoothStep(0, 1, t));
                    yield return null;
                }
            }
            if (bulleBot != null) { bulleBot.SetActive(true); if (texteBulle != null) texteBulle.text = Loc.T("Good luck! ;)"); }
            yield return Clin();
            yield return new WaitForSeconds(0.3f);
            yield return Clin();
            yield return new WaitForSeconds(1.2f);
            if (bulleBot != null) bulleBot.SetActive(false);
            if (teteBot != null) teteBot.localRotation = _teteRepos;

            yield return Tutoriel();

            // Start lights 3-2-1-GO
            Feux(matFeuRouge, matFeuEteint, matFeuEteint); Annoncer("3"); yield return new WaitForSeconds(1f);
            Feux(matFeuRouge, matFeuRouge, matFeuEteint); Annoncer("2"); yield return new WaitForSeconds(1f);
            Feux(matFeuRouge, matFeuRouge, matFeuRouge); Annoncer("1"); yield return new WaitForSeconds(1f);
            Feux(matFeuVert, matFeuVert, matFeuVert);
            if (panneauDepart != null) panneauDepart.text = Loc.T("GO!");
            SkyforgeAudio.PlayAt(SoundType.Validation, kartJoueur.position, 1f);
            if (moteur != null) moteur.Jouer();
            _course = true;
            _chrono = 0f;
        }

        /// <summary>Training before the lights: grab the wheel with both hands, try steering, press the trigger.</summary>
        IEnumerator Tutoriel()
        {
            Annonce(Loc.T("TRAINING 1/3\nGrab the wheel with BOTH hands:\nhold the SIDE buttons"));
            SkyforgeAudio.PlayAt(SoundType.Bip, kartJoueur.position, 0.6f);
            while (_prises.Count < 2 && !_passerTuto) yield return null;
            SkyforgeAudio.PlayAt(SoundType.Validation, kartJoueur.position, 0.6f);

            Annonce(Loc.T("TRAINING 2/3\nTurn the wheel left and right\n(keep holding it)"));
            bool gauche = false, droite = false;
            while (!(gauche && droite) && !_passerTuto)
            {
                if (_braquage < -0.35f) gauche = true;
                if (_braquage > 0.35f) droite = true;
                yield return null;
            }
            SkyforgeAudio.PlayAt(SoundType.Validation, kartJoueur.position, 0.6f);

            Annonce(Loc.T("TRAINING 3/3\nPull the TRIGGER (index finger)\nto accelerate"));
            while (Accelerateur() < 0.5f && !_passerTuto) yield return null;
            SkyforgeAudio.PlayAt(SoundType.Validation, kartJoueur.position, 0.6f);
            Annonce(Loc.T("PERFECT! Ready to race?"));
            yield return new WaitForSeconds(2f);
        }

        IEnumerator Clin()
        {
            if (oeilDroit == null) yield break;
            Vector3 e = oeilDroit.localScale;
            for (float t = 0; t < 1f; t += Time.deltaTime * 6f) { oeilDroit.localScale = new Vector3(e.x, e.y * (1f - 0.9f * t), e.z); yield return null; }
            yield return new WaitForSeconds(0.15f);
            for (float t = 0; t < 1f; t += Time.deltaTime * 6f) { oeilDroit.localScale = new Vector3(e.x, e.y * (0.1f + 0.9f * t), e.z); yield return null; }
            oeilDroit.localScale = e;
        }

        void Annoncer(string s)
        {
            if (panneauDepart != null) panneauDepart.text = s;
            Ecran(s);
            SkyforgeAudio.PlayAt(SoundType.Bip, kartJoueur.position, 0.9f);
        }

        float Accelerateur()
        {
            float v = 0f;
            _manettes.Clear();
            InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.Controller, _manettes);
            foreach (var d in _manettes)
            {
                if (d.TryGetFeatureValue(CommonUsages.trigger, out float g)) v = Mathf.Max(v, g);
                if (d.TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 a)) v = Mathf.Max(v, a.y);
            }
#if ENABLE_INPUT_SYSTEM
            var k = UnityEngine.InputSystem.Keyboard.current;
            if (k != null && (k.spaceKey.isPressed || k.upArrowKey.isPressed)) v = 1f;
#endif
            if (gazTest >= 0f) v = gazTest;
            return Mathf.Clamp01(v);
        }

        void Update()
        {
            if (!_course) return;
            _chrono += Time.deltaTime;

            // Player: IF the accelerator is pressed -> speed up ; ELSE slow down
            float gaz = Accelerateur();
            if (!_joueurArrive)
            {
                if (gaz > 0.1f) _vJ = Mathf.MoveTowards(_vJ, vMax * gaz, acceleration * Time.deltaTime);
                else _vJ = Mathf.MoveTowards(_vJ, 0f, freinage * Time.deltaTime);
            }
            else _vJ = Mathf.MoveTowards(_vJ, 0f, 8f * Time.deltaTime);

            // Robot: steady speed with a little rubber band ; it brakes after the finish line
            if (!_botArrive)
            {
                float ecart = _dB - _dJ;
                float cibleB = vBot * (1f + 0.06f * Mathf.Sin(Time.time * 0.8f)) * (ecart > 25f ? 0.94f : ecart < -10f ? 1.12f : 1f);
                _vB = Mathf.MoveTowards(_vB, cibleB, 6f * Time.deltaTime);
            }
            else _vB = Mathf.MoveTowards(_vB, 0f, 6f * Time.deltaTime);

            // Steering: corners push the kart outwards, the player steers back with the wheel
            float courbure = Courbure(_dJ);
            _latJ += (_braquage * vitesseLaterale * _vJ + courbure * _vJ * _vJ * derive * 60f) * Time.deltaTime;
            // IF the kart leaves the road -> it is slowed down ; ELSE full speed
            if (Mathf.Abs(_latJ) > largeurPiste) _vJ = Mathf.Min(_vJ, vMax * 0.4f);
            _latJ = Mathf.Clamp(_latJ, -largeurPiste - 1.2f, largeurPiste + 1.2f);
            // Bump against the robot's kart
            if (Mathf.Abs(Mathf.Repeat(_dJ - _dB + _longueur / 2, _longueur) - _longueur / 2) < 2f && Mathf.Abs(_latJ - voieBot) < 1.4f)
                _latJ = voieBot - 1.4f;

            // Obstacles: IF the kart drives into a cone/barrel -> big slow-down + vibration ; ELSE nothing
            for (int i = 0; i < obstaclesDistance.Length; i++)
            {
                if (_obstacleTouche[i]) continue;
                if (Mathf.Abs(_dJ - obstaclesDistance[i]) < 1.2f && Mathf.Abs(_latJ - obstaclesLateral[i]) < 1.0f)
                {
                    _obstacleTouche[i] = true;
                    _vJ *= 0.3f;
                    SkyforgeAudio.PlayAt(SoundType.Explosion, kartJoueur.position, 0.6f);
                    Vibration.Vibrer(1f, 0.3f);
                    Ecran(Loc.T("OUCH! Obstacle!"));
                }
            }

            _dJ += _vJ * Time.deltaTime;
            _dB += _vB * Time.deltaTime;
            Placer(kartJoueur, _dJ, _latJ, _braquage * 18f);
            Placer(kartBot, _dB, voieBot);

            // The robot crosses the line first: the player keeps racing to the end
            if (!_botArrive && _dB >= _distanceCourse)
            {
                _botArrive = true;
                if (!_joueurArrive)
                {
                    Annonce(Loc.T("The robot has finished!\nKeep going to the line!"));
                    SkyforgeAudio.PlayAt(SoundType.Erreur, kartBot.position, 0.7f);
                }
            }
            if (!_joueurArrive && _dJ >= _distanceCourse) { _joueurArrive = true; StartCoroutine(Arrivee()); }

            if (!_joueurArrive)
            {
                int tours = Mathf.Min(_nbTours, Mathf.FloorToInt(_dJ / _longueur) + 1);
                string place = _dJ >= _dB ? Loc.T("1st") : Loc.T("2nd");
                if (boucle) Ecran(Loc.F("{0} s   {1}\n{2} km/h   Lap {3}/{4}", _chrono.ToString("0.0"), place, Mathf.RoundToInt(_vJ * 3.6f), tours, _nbTours));
                else Ecran(Loc.F("{0} s   {1}\n{2} km/h   {3}%", _chrono.ToString("0.0"), place, Mathf.RoundToInt(_vJ * 3.6f), Mathf.Clamp(Mathf.RoundToInt(100f * _dJ / _distanceCourse), 0, 100)));
            }
        }

        void Annonce(string s) { if (panneauDepart != null) panneauDepart.text = s; Ecran(s); }

        IEnumerator Arrivee()
        {
            // IF the player crossed the line before the robot -> GG ; ELSE -> LOSER
            bool gagne = !_botArrive;
            float temps = _chrono;
            bool record = HighScores.SauverTempsKart(temps);
            string res = (gagne ? Loc.T("GG! YOU WIN!") : Loc.T("LOSER!")) + "\n" + Loc.F("Time: {0} s", temps.ToString("0.00")) + (record ? "\n" + Loc.T("NEW RECORD!") : "");
            Annonce(res);
            SkyforgeAudio.PlayAt(gagne ? SoundType.Validation : SoundType.Erreur, kartJoueur.position, 1f);
            if (moteur != null) moteur.Arreter();
            if (bulleBot != null) { bulleBot.SetActive(true); if (texteBulle != null) texteBulle.text = gagne ? Loc.T("Well played!") : Loc.T("Too fast for you!"); }
            while (_vJ > 0.1f || _vB > 0.1f) yield return null; // Update keeps slowing both karts
            _course = false;
            if (boutonRetour != null) boutonRetour.SetActive(true);
        }

        void Placer(Transform kart, float d, float voie, float lacet = 0f)
        {
            float t = boucle ? Mathf.Repeat(d / _longueur, 1f) : Mathf.Clamp01(d / _longueur);
            Vector3 p = piste.EvaluatePosition(t);
            Vector3 tan = ((Vector3)piste.EvaluateTangent(t)).normalized;
            Vector3 droite = Vector3.Cross(Vector3.up, tan).normalized;
            kart.SetPositionAndRotation(p + droite * voie, Quaternion.LookRotation(tan, Vector3.up) * Quaternion.Euler(0, lacet, 0));
        }

        /// <summary>Signed curvature (1/m) of the track: positive = left turn.</summary>
        float Courbure(float d)
        {
            const float pas = 2f;
            Vector3 a = piste.EvaluateTangent(Mathf.Repeat(d / _longueur, 1f));
            Vector3 b = piste.EvaluateTangent(Mathf.Repeat((d + pas) / _longueur, 1f));
            a.y = 0; b.y = 0;
            return -Vector3.SignedAngle(a, b, Vector3.up) * Mathf.Deg2Rad / pas;
        }

        // ---------- Grabbable wheel: grab the handles (grip button, like the blasters) and turn
        readonly Dictionary<Transform, float> _prises = new Dictionary<Transform, float>(); // hand -> angle at grab
        float _angleVolant, _angleAuGrab;

        /// <summary>Angle (deg) of a hand around the wheel hub, seen from the driver.</summary>
        float AngleMain(Transform main)
        {
            Vector3 p = volant.parent.InverseTransformPoint(main.position);
            return Mathf.Atan2(p.y, p.x) * Mathf.Rad2Deg;
        }

        public void Attraper(SelectEnterEventArgs a)
        {
            var m = a.interactorObject.transform;
            if (_prises.Count == 0) _angleAuGrab = _angleVolant;
            else { foreach (var k in new List<Transform>(_prises.Keys)) _prises[k] = AngleMain(k); _angleAuGrab = _angleVolant; }
            _prises[m] = AngleMain(m);
        }

        public void Lacher(SelectExitEventArgs a)
        {
            _prises.Remove(a.interactorObject.transform);
            foreach (var k in new List<Transform>(_prises.Keys)) _prises[k] = AngleMain(k);
            _angleAuGrab = _angleVolant;
        }

        /// <summary>Returns -1 (left) .. +1 (right).</summary>
        float LireVolant()
        {
            if (volant == null) return 0f;
            if (_prises.Count > 0)
            {
                // IF the wheel is held -> it follows the hands ; ELSE it springs back to the centre
                float somme = 0f;
                foreach (var kv in _prises) somme += Mathf.DeltaAngle(kv.Value, AngleMain(kv.Key));
                _angleVolant = Mathf.Clamp(_angleAuGrab + somme / _prises.Count, -angleMaxMains * 1.3f, angleMaxMains * 1.3f);
            }
            else _angleVolant = Mathf.MoveTowards(_angleVolant, 0f, 200f * Time.deltaTime);
            float s = (inverserDirection ? 1f : -1f) * _angleVolant / angleMaxMains;
#if ENABLE_INPUT_SYSTEM
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb != null) { if (kb.leftArrowKey.isPressed) s = -1f; if (kb.rightArrowKey.isPressed) s = 1f; }
#endif
            s = Mathf.Clamp(s, -1f, 1f);
            return Mathf.Abs(s) < 0.06f ? 0f : s;
        }

        void LateUpdate()
        {
            _braquage = Mathf.Lerp(_braquage, LireVolant(), Time.deltaTime * 10f);
            if (volant != null) volant.localRotation = Quaternion.Euler(0, 0, _angleVolant);
        }

        void Feux(Material a, Material b, Material c)
        {
            if (feux == null || feux.Length < 3) return;
            feux[0].sharedMaterial = a; feux[1].sharedMaterial = b; feux[2].sharedMaterial = c;
        }

        void Ecran(string s) { if (ecranKart != null) ecranKart.text = s; }
    }
}
