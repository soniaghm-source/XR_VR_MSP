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

        IEnumerator Attendre(System.Func<bool> cond, float max)
        {
            float t0 = Time.realtimeSinceStartup;
            while (!cond() && Time.realtimeSinceStartup - t0 < max) yield return null;
        }

        static string Txt(string nom) { var go = GameObject.Find(nom); var t = go ? go.GetComponentInChildren<UnityEngine.UI.Text>() : null; return t ? t.text : ""; }

        IEnumerator Start()
        {
            PlayerPrefs.DeleteKey(HighScores.CleScore); PlayerPrefs.DeleteKey(HighScores.ClePrecision); PlayerPrefs.DeleteKey(HighScores.CleTempsKart);
            yield return new WaitForSeconds(1.5f);
            // ================= HALL
            Verif(SceneManager.GetActiveScene().name == "Skyforge_Hall", "Hall chargé");
            var cam = Camera.main;
            Verif(cam != null && cam.transform.position.z < -12f, "Départ en arrière (z = " + (cam ? cam.transform.position.z.ToString("0.0") : "-") + ")");
            var banniere = GameObject.Find("Portique_Bienvenue");
            Verif(banniere != null && cam != null && Vector3.Dot(cam.transform.forward, banniere.transform.position - cam.transform.position) > 0, "Panneau WELCOME devant le joueur");
            Verif(GameObject.Find("Affiche_Mode_Emploi") != null, "Affiche mode d'emploi présente");
            Verif(GameObject.Find("Table_Objets_Trouves") == null, "Table objets perdus retirée");
            var hs = FindFirstObjectByType<HighScores>();
            if (hs != null) hs.Rafraichir();
            Verif(hs != null && hs.texteManege1.text.Contains("No record"), "Tableau des scores vide au départ : " + (hs ? hs.texteManege1.text : "-"));

            var machine = FindFirstObjectByType<TicketMachineUI>();
            var reader = FindFirstObjectByType<TicketReader>();
            var gate = FindFirstObjectByType<Gate>();
            Verif(machine && reader && gate, "Machine, lecteur, barrière présents");
            machine.transform.root.GetComponentInChildren<PokeButton>().Appuyer();
            yield return new WaitForSeconds(1.5f);
            Ticket ticket = null;
            foreach (var tk in FindObjectsByType<Ticket>(FindObjectsSortMode.None)) if (tk.estValide) ticket = tk;
            Verif(ticket != null, "Ticket distribué");
            DeplacerVers(ticket.gameObject, reader.transform.position);
            yield return new WaitForSeconds(2f);
            Verif(gate.EstOuverte, "Ticket accepté, barrière ouverte");
            GameObject.Find("Bouton_Embarquer").GetComponent<PokeButton>().Appuyer();
            yield return Attendre(() => SceneManager.GetActiveScene().name == "Skyforge_Vol", 10);
            Verif(SceneManager.GetActiveScene().name == "Skyforge_Vol", "Manège 1 chargé");

            // ================= RIDE 1
            yield return new WaitForSeconds(3f);
            var ride = FindFirstObjectByType<RideController>();
            Verif(!ride.EnCours, "Tuto manège 1 : le manège attend le joueur (texte : " + ride.ecranInfo.text.Replace("\n", " / ") + ")");
            ride.PasserTuto();
            yield return new WaitForSeconds(7f);
            Verif(ride.EnCours, "Le manège démarre après le tuto");
            var sm = ScoreManager.Instance;
            Verif(sm.Tirs == 0, "Précision remise à zéro après le tuto");
            var blaster = FindFirstObjectByType<Blaster>();
            Target cible = null; float meilleure = float.MaxValue;
            foreach (var c in FindObjectsByType<Target>(FindObjectsSortMode.None))
            {
                if (c.EstDetruite) continue;
                var d = Vector3.Distance(c.transform.position, blaster.canon.position);
                if (d < meilleure && Physics.Raycast(blaster.canon.position, (c.transform.position - blaster.canon.position).normalized, out var h, 200f, ~0, QueryTriggerInteraction.Ignore)
                    && h.collider.GetComponentInParent<Target>() == c) { meilleure = d; cible = c; }
            }
            Verif(cible != null, "Un drone est visible");
            if (cible != null) { Viser(blaster, cible.transform.position); blaster.Tirer(); }
            yield return new WaitForSeconds(0.3f);
            Viser(blaster, blaster.canon.position + Vector3.up * 50f);
            blaster.Tirer();
            yield return new WaitForSeconds(0.3f);
            Verif(sm.Tirs == 2 && sm.Precision == 50, "Précision : 1 touché / 2 tirs = " + sm.Precision + "% ; écran : " + sm.affichageScore.text.Replace("\n", " / "));

            ride.AllerALaFin();
            var defi = FindFirstObjectByType<FinalChallenge>();
            yield return Attendre(() => defi != null && defi.EnCours, 8);
            Verif(defi != null && defi.EnCours, "Défi planète lancé");
            for (int k = 0; k < 5; k++)
            {
                Viser(blaster, defi.planete.position);
                string touche = Physics.Raycast(blaster.canon.position, blaster.canon.forward, out var hh, 120f, ~0, QueryTriggerInteraction.Ignore) ? hh.collider.name + " / " + hh.collider.transform.root.name + " @" + hh.distance.ToString("0") : "rien";
                Log.AppendLine("   tir " + k + " -> " + touche);
                blaster.Tirer(); yield return new WaitForSeconds(0.15f);
            }
            Verif(defi.Tirs == 5 && defi.planete.localScale.x > 0.5f, "5 tirs sur la planète comptés (" + defi.Tirs + "), la planète garde sa taille");
            Verif(GameObject.Find("Rails_Secret") == null, "Rails roses cachés pendant le défi");
            // Secret level: 60 hits in total
            while (defi.Tirs < defi.tirsSecret) defi.Touche();
            yield return Attendre(() => GameObject.Find("Rails_Secret") != null, 20);
            float tRails = Time.realtimeSinceStartup;
            Verif(GameObject.Find("Rails_Secret") != null, "Rails roses visibles quand la planète est détruite");
            yield return Attendre(() => defi.cadenas != null && defi.cadenas.gameObject.activeInHierarchy, 20);
            Verif(Time.realtimeSinceStartup - tRails > 2.5f, "Le cadenas arrive " + (Time.realtimeSinceStartup - tRails).ToString("0.0") + " s après la destruction");
            Verif(defi.cadenas != null && defi.cadenas.gameObject.activeInHierarchy, "100 tirs : le cadenas apparaît");
            Verif(Time.timeScale < 0.5f, "Le jeu est au ralenti (timeScale " + Time.timeScale.ToString("0.00") + ")");
            Verif(!defi.planete.gameObject.activeSelf, "La planète est détruite");
            yield return Attendre(() => ride.EnNiveauSecret, 15);
            Verif(ride.EnNiveauSecret && Time.timeScale == 1f, "Le niveau secret démarre, vitesse normale");
            Verif(GameObject.Find("Niveau_Secret") != null, "Cibles et planètes du niveau secret visibles, sans robots : " + (GameObject.Find("Niveau_Secret") != null && GameObject.Find("Niveau_Secret").GetComponentInChildren<RockThrower>() == null));
            float yMin = 999, yMax = -999;
            for (float tt = 0; tt < 12f; tt += 0.25f) { float y = ride.transform.position.y; yMin = Mathf.Min(yMin, y); yMax = Mathf.Max(yMax, y); yield return new WaitForSeconds(0.25f); }
            Verif(yMax - yMin > 4f, "Montées et descentes sur le circuit secret (dénivelé " + (yMax - yMin).ToString("0.0") + " m)");
            ride.AllerALaFinSecret();
            GameObject sortie = null;
            yield return Attendre(() => (sortie = GameObject.Find("Bouton_Sortie")) != null, 20);
            Verif(sortie != null && sortie.activeInHierarchy, "Bouton EXIT affiché, info : " + ride.ecranInfo.text.Replace("\n", " / "));
            Verif(PlayerPrefs.GetInt(HighScores.CleScore, 0) == sm.Score && sm.Score > 0, "Meilleur score enregistré : " + PlayerPrefs.GetInt(HighScores.CleScore, 0) + " (précision " + PlayerPrefs.GetInt(HighScores.ClePrecision, 0) + "%)");
            sortie.GetComponent<PokeButton>().Appuyer();
            yield return Attendre(() => SceneManager.GetActiveScene().name == "Skyforge_Photo", 10);
            Verif(SceneManager.GetActiveScene().name == "Skyforge_Photo", "Salle photo chargée");

            // ================= PHOTO -> rocket seat
            yield return new WaitForSeconds(1.5f);
            var kiosk = FindFirstObjectByType<PhotoKiosk>();
            Verif(kiosk != null && FindFirstObjectByType<PrintedPhotoGrab>() != null, "Borne photo et prise de photo présentes");
            if (kiosk != null)
            {
                foreach (char ch in kiosk.startNumber.ToString()) kiosk.PressDigit(ch - '0');
                kiosk.PressOK();
                GameObject imprimee = null;
                yield return Attendre(() => { foreach (var bc in FindObjectsByType<BoxCollider>(FindObjectsSortMode.None)) if (bc.name.StartsWith("PrintedPhoto_")) imprimee = bc.gameObject; return imprimee != null && imprimee.GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>() != null; }, 8);
                Verif(imprimee != null && imprimee.GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>() != null, "La photo imprimée sort de la borne et peut être attrapée");
            }
            var siege = FindFirstObjectByType<SeatRocket>();
            Verif(siege != null, "Siège fusée présent");
            var c2 = Camera.main;
            Vector3 dd = siege.siege.position - c2.transform.position; dd.y = 0;
            c2.transform.root.position += dd;
            yield return Attendre(() => SceneManager.GetActiveScene().name == "Skyforge_Manege2", 30);
            Verif(SceneManager.GetActiveScene().name == "Skyforge_Manege2", "Le siège fusée emmène au karting");

            // ================= KARTING
            var course = FindFirstObjectByType<KartRace>();
            yield return new WaitForSeconds(7f);
            var ecranK = GameObject.Find("Ecran_Bas_Droite");
            Verif(ecranK != null && Camera.main.WorldToViewportPoint(ecranK.transform.position).x > 0.55f && Camera.main.WorldToViewportPoint(ecranK.transform.position).y < 0.45f, "Écran du kart en bas à droite de la vue (" + (ecranK ? Camera.main.WorldToViewportPoint(ecranK.transform.position).ToString("0.00") : "-") + ")");
            Verif(course != null && !course.EnCourse, "Tuto karting : la course attend (panneau : " + course.panneauDepart.text.Replace("\n", " / ") + ")");
            var vol = course.volant;
            var mg = new GameObject("MainTestG").transform; mg.position = vol.TransformPoint(new Vector3(-0.2f, 0, 0));
            var md = new GameObject("MainTestD").transform; md.position = vol.TransformPoint(new Vector3(0.2f, 0, 0));
            mg.SetParent(course.kartJoueur, true); md.SetParent(course.kartJoueur, true); // hands ride with the kart
            course.SimulerPrises(mg, md);
            float yAvant = md.position.y;
            Vector3 axe = vol.parent.forward;
            var rot = Quaternion.AngleAxis(-40f, axe);
            mg.position = vol.position + rot * (mg.position - vol.position);
            md.position = vol.position + rot * (md.position - vol.position);
            yield return new WaitForSeconds(0.6f);
            bool horaire = md.position.y < yAvant;
            Verif(horaire && course.Braquage > 0.3f, "Volant tourné dans le sens horaire (main droite descend) → braquage à droite = " + course.Braquage.ToString("0.00"));
            Verif(vol.TransformPoint(new Vector3(0.2f, 0, 0)).y < vol.parent.TransformPoint(new Vector3(0.2f, 0, 0)).y, "Le volant 3D tourne avec les mains");
            course.PasserTuto();
            course.gazTest = 1f;
            yield return Attendre(() => course.EnCourse, 10);
            Verif(course.EnCourse, "Course lancée après le tuto");
            float lat0 = course.Lateral;
            yield return new WaitForSeconds(1.2f);
            Verif(course.Lateral > lat0 + 0.3f, "Braquer à droite déplace le kart vers la droite (" + lat0.ToString("0.0") + " → " + course.Lateral.ToString("0.0") + ")");
            course.LacherTout();
            Time.timeScale = 4f;
            yield return Attendre(() => course.RobotArrive || course.JoueurArrive, 60);
            if (course.RobotArrive && !course.JoueurArrive)
                Verif(course.EnCourse, "Le robot a fini mais la course continue pour le joueur");
            yield return Attendre(() => course.Termine, 60);
            Time.timeScale = 1f;
            Verif(course.Termine, "Le joueur franchit la ligne, résultat : " + course.panneauDepart.text.Replace("\n", " / ") + " (chrono " + course.Chrono.ToString("0.0") + " s)");
            Verif(course.panneauDepart.text.Contains("GG") || course.panneauDepart.text.Contains("LOSER"), "Texte GG / LOSER affiché");
            Verif(PlayerPrefs.GetFloat(HighScores.CleTempsKart, 0) > 0, "Meilleur temps karting enregistré : " + PlayerPrefs.GetFloat(HighScores.CleTempsKart, 0).ToString("0.00") + " s");
            GameObject.Find("Bouton_Retour").GetComponent<PokeButton>().Appuyer();
            yield return Attendre(() => SceneManager.GetActiveScene().name == "Skyforge_Hall", 10);
            yield return new WaitForSeconds(1f);
            hs = FindFirstObjectByType<HighScores>();
            Verif(hs != null && hs.texteManege1.text.Contains("pts") && hs.texteManege2.text.Contains(" s"), "Tableau des scores du hall : " + (hs ? hs.texteManege1.text.Replace("\n", " ") + " | " + hs.texteManege2.text : "-"));

            bool tout3D = true;
            foreach (var src in FindObjectsByType<AudioSource>(FindObjectsSortMode.None)) if (src.spatialBlend < 1f) tout3D = false;
            Verif(tout3D, "Sources audio du hall en 3D");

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
