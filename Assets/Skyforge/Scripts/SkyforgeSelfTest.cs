#if UNITY_EDITOR
using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Skyforge
{
    /// <summary>
    /// Test automatique (éditeur uniquement) : lancé par le menu Skyforge > Auto-test.
    /// Parcourt tout le scénario et écrit le résultat dans Temp/skyforge_selftest.log.
    /// </summary>
    public class SkyforgeSelfTest : MonoBehaviour
    {
        public const string RequestFile = "Temp/skyforge_selftest.request";
        public const string LogFile = "Temp/skyforge_selftest.log";
        static readonly StringBuilder Log = new StringBuilder();
        static string _dossierCaptures;
        int _ok, _ko;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Demarrer()
        {
            if (!File.Exists(RequestFile)) return;
            _dossierCaptures = File.ReadAllText(RequestFile).Trim();
            File.Delete(RequestFile);
            Log.Clear();
            var go = new GameObject("SkyforgeSelfTest");
            DontDestroyOnLoad(go);
            go.AddComponent<SkyforgeSelfTest>();
        }

        void Verif(bool cond, string msg)
        {
            if (cond) _ok++; else _ko++;
            Log.AppendLine((cond ? "[OK] " : "[ÉCHEC] ") + msg);
            Debug.Log("[Skyforge Test] " + (cond ? "OK " : "ÉCHEC ") + msg);
        }

        IEnumerator Capture(string nom)
        {
            if (string.IsNullOrEmpty(_dossierCaptures)) yield break;
            ScreenCapture.CaptureScreenshot(Path.Combine(_dossierCaptures, nom + ".png"));
            yield return new WaitForSeconds(0.3f);
        }

        IEnumerator Start()
        {
            yield return new WaitForSeconds(1.5f);
            Verif(SceneManager.GetActiveScene().name == "Skyforge_Hall", "Scène 1 chargée : " + SceneManager.GetActiveScene().name);
            Verif(Camera.main != null, "Caméra XR présente");
            yield return Capture("01_hall_depart");

            var machine = FindFirstObjectByType<TicketMachineUI>();
            var reader = FindFirstObjectByType<TicketReader>();
            var gate = FindFirstObjectByType<Gate>();
            Verif(machine && reader && gate, "Machine à tickets du groupe, lecteur et barrière présents");
            Verif(FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() != null, "EventSystem XR présent (écrans cliquables)");

            // Bouton poke de la machine
            var boutonMachine = machine.transform.root.GetComponentInChildren<PokeButton>();
            Verif(boutonMachine != null, "Le bouton de la machine est un bouton poke");
            boutonMachine.Appuyer();
            yield return new WaitForSeconds(1.5f);
            Ticket ticket = null;
            foreach (var tk in FindObjectsByType<Ticket>(FindObjectsSortMode.None)) if (tk.estValide) ticket = tk;
            Verif(ticket != null, "Bouton de la machine : un ticket est distribué");
            Verif(ticket != null && ticket.transform.position.y > 0.5f, "Le ticket atterrit sur le plateau (hauteur " + (ticket ? ticket.transform.position.y.ToString("0.00") : "-") + " m)");
            Verif(ticket != null && ticket.GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>() != null, "Le ticket est saisissable (XRGrabInteractable)");

            // SINON : ticket périmé
            var perime = GameObject.Find("Ticket_PERIME");
            DeplacerVers(perime, reader.transform.position);
            yield return new WaitForSeconds(0.5f);
            Verif(reader.NbRefus >= 1 && !gate.EstOuverte, "SINON : ticket périmé refusé (voyant rouge + bip), barrière fermée");
            yield return Capture("02_ticket_refuse");
            DeplacerVers(perime, new Vector3(-4.2f, 0.9f, -5f));
            yield return new WaitForSeconds(2.5f);

            // ALORS : ticket valide
            DeplacerVers(ticket.gameObject, reader.transform.position);
            yield return new WaitForSeconds(2f);
            Verif(gate.EstOuverte, "ALORS : ticket valide accepté, barrière ouverte");
            yield return Capture("03_barriere_ouverte");

            // Bouton Embarquer
            var emb = GameObject.Find("Bouton_Embarquer").GetComponent<PokeButton>();
            emb.Appuyer();
            float t0 = Time.time;
            while (SceneManager.GetActiveScene().name != "Skyforge_Vol" && Time.time - t0 < 10) yield return null;
            Verif(SceneManager.GetActiveScene().name == "Skyforge_Vol", "Bouton EMBARQUER : scène 2 chargée");
            yield return new WaitForSeconds(4.5f);

            var ride = FindFirstObjectByType<RideController>();
            var anim = ride.animationTrajet;
            Vector3 p0 = ride.transform.position;
            yield return new WaitForSeconds(2f);
            Verif(Vector3.Distance(p0, ride.transform.position) > 1f, "Le véhicule avance sur le trajet (Spline)");
            Verif(Camera.main != null && Camera.main.transform.IsChildOf(ride.transform), "Le joueur est embarqué dans le véhicule");
            yield return Capture("04_vol");

            var bras = FindFirstObjectByType<RobotArmSwing>();
            Verif(bras != null, "Giant robot with a swinging arm is present");
            if (bras != null)
            {
                var r0 = bras.transform.localRotation;
                yield return new WaitForSeconds(0.7f);
                Verif(Quaternion.Angle(r0, bras.transform.localRotation) > 5f, "The robot's arm moves");
                var tAvant = anim.NormalizedTime;
                anim.Pause();
                anim.NormalizedTime = 0.43f;
                Camera.main.transform.localRotation = Quaternion.Euler(0, 55, 0);
                yield return new WaitForSeconds(0.5f);
                yield return Capture("04b_robot");
                Camera.main.transform.localRotation = Quaternion.identity;
                anim.NormalizedTime = tAvant;
                anim.Play();
            }

            // Blaster : tir sur une cible (ALORS) puis dans le vide (SINON)
            var blaster = FindFirstObjectByType<Blaster>();
            Target cible = null;
            // On vise le drone visible le plus proche (rien entre le canon et lui)
            float meilleure = float.MaxValue;
            foreach (var c in FindObjectsByType<Target>(FindObjectsSortMode.None))
            {
                if (c.EstDetruite) continue;
                var d = Vector3.Distance(c.transform.position, blaster.canon.position);
                if (d < meilleure && Physics.Raycast(blaster.canon.position, (c.transform.position - blaster.canon.position).normalized, out var h, 200f, ~0, QueryTriggerInteraction.Ignore)
                    && h.collider.GetComponentInParent<Target>() == c) { meilleure = d; cible = c; }
            }
            Verif(cible != null, "Au moins un drone est visible depuis la navette");
            Viser(blaster, cible.transform.position);
            blaster.Tirer();
            yield return new WaitForSeconds(0.6f);
            Verif(ScoreManager.Instance.Score > 0, "ALORS : cible touchée → score = " + ScoreManager.Instance.Score);
            int avant = ScoreManager.Instance.Score;
            int manquesAvant = blaster.TirsManques;
            Viser(blaster, blaster.canon.position + Vector3.up * 50f);
            blaster.Tirer();
            yield return new WaitForSeconds(0.3f);
            Verif(ScoreManager.Instance.Score == avant && blaster.TirsManques == manquesAvant + 1, "SINON : tir manqué → rien ne change");

            // Photo avant la fin → refusée ; puis fin du trajet → photo
            var booth = FindFirstObjectByType<PhotoBooth>();
            booth.PrendrePhoto();
            Verif(booth.DernierePhoto == null, "Photo refusée tant que le vol n'est pas fini");
            ride.AllerALaFin();
            yield return new WaitForSeconds(1f);
            GameObject.Find("Bouton_Photo").GetComponent<PokeButton>().Appuyer();
            yield return new WaitForSeconds(1f);
            Verif(booth.DernierePhoto != null, "Bouton PHOTO : capture affichée avec le score (" + booth.DernierFichier + ")");
            Verif(booth.borne == null || booth.borne.photos[0] == booth.borne.screenImages[0].sprite, "La photo apparaît sur la borne photo du groupe");
            yield return Capture("05_photo");
            if (booth.DernierePhoto != null && !string.IsNullOrEmpty(_dossierCaptures))
                File.WriteAllBytes(Path.Combine(_dossierCaptures, "05b_photo_prise.png"), booth.DernierePhoto.EncodeToPNG());

            // Audio 3D
            bool tout3D = true;
            foreach (var s in FindObjectsByType<AudioSource>(FindObjectsSortMode.None)) if (s.spatialBlend < 1f) tout3D = false;
            Verif(tout3D, "Toutes les sources audio sont en 3D (spatialBlend = 1)");

            // Retour
            GameObject.Find("Bouton_Retour").GetComponent<PokeButton>().Appuyer();
            t0 = Time.time;
            while (SceneManager.GetActiveScene().name != "Skyforge_Hall" && Time.time - t0 < 10) yield return null;
            Verif(SceneManager.GetActiveScene().name == "Skyforge_Hall", "Bouton RETOUR : retour à la scène 1");

            Log.AppendLine($"FIN : {_ok} OK, {_ko} échec(s)");
            File.WriteAllText(LogFile, Log.ToString());
            Debug.Log("[Skyforge Test] FIN " + _ok + " OK / " + _ko + " échecs");
        }

        static void DeplacerVers(GameObject go, Vector3 pos)
        {
            var rb = go.GetComponent<Rigidbody>();
            rb.linearVelocity = Vector3.zero;
            rb.position = pos;
            go.transform.position = pos;
        }

        static void Viser(Blaster b, Vector3 cible)
        {
            var dir = (cible - b.canon.position).normalized;
            b.transform.rotation = Quaternion.FromToRotation(b.canon.forward, dir) * b.transform.rotation;
        }
    }
}
#endif
