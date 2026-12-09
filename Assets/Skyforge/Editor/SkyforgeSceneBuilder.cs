using System.Collections.Generic;
using System.IO;
using Unity.Mathematics;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.Splines;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Filtering;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;
using UnityEngine.XR.Management;

namespace Skyforge.EditorTools
{
    /// <summary>
    /// Génère automatiquement les deux scènes du projet (menu Skyforge > Construire les scènes).
    /// Relancer ce menu ÉCRASE les scènes Skyforge_Hall et Skyforge_Vol.
    /// </summary>
    [InitializeOnLoad]
    public static partial class SkyforgeSceneBuilder
    {
        public const string Root = "Assets/Skyforge";
        public const string ScenesDir = Root + "/Scenes";
        public const string HallScene = ScenesDir + "/Skyforge_Hall.unity";
        public const string VolScene = ScenesDir + "/Skyforge_Vol.unity";
        const string MatDir = Root + "/Materials";
        const string PrefabDir = Root + "/Prefabs";
        const string Samples = "Assets/Samples/XR Interaction Toolkit/3.7.0";
        const string RigPrefab = Samples + "/Starter Assets/Prefabs/XR Origin (XR Rig).prefab";
        const string SimPrefab = Samples + "/XR Interaction Simulator/XR Interaction Simulator.prefab";
        const string RequestFile = "Temp/skyforge_build.request";

        static Font _font;
        static readonly Dictionary<string, Material> Mats = new Dictionary<string, Material>();

        static SkyforgeSceneBuilder()
        {
            // Permet de lancer la construction sans cliquer (fichier "Temp/skyforge_build.request").
            EditorApplication.delayCall += () =>
            {
                if (!File.Exists(RequestFile)) return;
                File.Delete(RequestFile);
                ConstruireTout();
            };
        }

        [MenuItem("Skyforge/Construire les scènes (écrase les scènes existantes)")]
        public static void ConstruireTout()
        {
            if (EditorApplication.isPlaying) { Debug.LogWarning("[Skyforge] Quittez le mode Play avant."); return; }
            Directory.CreateDirectory(ScenesDir);
            Directory.CreateDirectory(MatDir);
            Directory.CreateDirectory(PrefabDir);
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Mats.Clear();

            ConfigurerOpenXR();
            PlayerSettings.runInBackground = true;
            ImporterTMPEssentials();
            var ticketPrefab = CreerPrefabTicket();
            ConstruireHall(ticketPrefab);
            ConstruireVol();
            ConstruirePhoto();
            ConstruireManege2();

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(HallScene, true),
                new EditorBuildSettingsScene(VolScene, true),
                new EditorBuildSettingsScene(PhotoScene, true),
                new EditorBuildSettingsScene(Manege2Scene, true),
            };
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(HallScene);
            Debug.Log("[Skyforge] Scènes construites : " + HallScene + " et " + VolScene);
        }

        // ------------------------------------------------------------------ OpenXR
        [MenuItem("Skyforge/Configurer OpenXR (PC + Quest)")]
        public static void ConfigurerOpenXR()
        {
            try
            {
                if (!EditorBuildSettings.TryGetConfigObject(XRGeneralSettings.k_SettingsKey, out XRGeneralSettingsPerBuildTarget perTarget) || perTarget == null)
                {
                    Directory.CreateDirectory("Assets/XR");
                    perTarget = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
                    AssetDatabase.CreateAsset(perTarget, "Assets/XR/XRGeneralSettingsPerBuildTarget.asset");
                    AssetDatabase.SaveAssets();
                    EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey, perTarget, true);
                }
                foreach (var g in new[] { BuildTargetGroup.Standalone, BuildTargetGroup.Android })
                {
                    if (!perTarget.HasManagerSettingsForBuildTarget(g)) perTarget.CreateDefaultManagerSettingsForBuildTarget(g);
                    var mgr = perTarget.ManagerSettingsForBuildTarget(g);
                    XRPackageMetadataStore.AssignLoader(mgr, "UnityEngine.XR.OpenXR.OpenXRLoader", g);
                    var s = perTarget.SettingsForBuildTarget(g);
                    // PC : désactivé par défaut pour tester dans l'éditeur avec le XR Interaction Simulator.
                    // Pour jouer avec un casque branché au PC (Quest Link), cochez "Initialize XR on Startup" (onglet PC).
                    if (s != null) s.InitManagerOnStart = g == BuildTargetGroup.Android;
                    EditorUtility.SetDirty(perTarget);
                }
                ActiverProfilsOpenXR();
                AssetDatabase.SaveAssets();
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("[Skyforge] Configuration OpenXR automatique incomplète : " + e.Message +
                                 "\nFaites-le à la main : Edit > Project Settings > XR Plug-in Management > cocher OpenXR (onglets PC et Android).");
            }
        }

        static void ActiverProfilsOpenXR()
        {
            foreach (var g in new[] { BuildTargetGroup.Standalone, BuildTargetGroup.Android })
            {
                var settings = UnityEngine.XR.OpenXR.OpenXRSettings.GetSettingsForBuildTargetGroup(g);
                if (settings == null) continue;
                foreach (var f in settings.GetFeatures())
                {
                    var n = f.GetType().Name;
                    if (n == "OculusTouchControllerProfile" || n == "KHRSimpleControllerProfile" ||
                        n == "MetaQuestTouchPlusControllerProfile" || (g == BuildTargetGroup.Android && n == "MetaQuestFeature"))
                    {
                        f.enabled = true;
                        EditorUtility.SetDirty(f);
                    }
                }
                EditorUtility.SetDirty(settings);
            }
        }

        static void ImporterTMPEssentials()
        {
            if (Directory.Exists("Assets/TextMesh Pro")) return;
            foreach (var f in Directory.GetFiles("Library/PackageCache", "TMP Essential Resources.unitypackage", SearchOption.AllDirectories))
            {
                AssetDatabase.ImportPackage(f, false);
                return;
            }
        }

        // ------------------------------------------------------------------ Matériaux
        static Material Mat(string name, Color color, Color? emission = null, bool unlit = false)
        {
            if (Mats.TryGetValue(name, out var cached)) return cached;
            var path = $"{MatDir}/{name}.mat";
            var shader = Shader.Find(unlit ? "Universal Render Pipeline/Unlit" : "Universal Render Pipeline/Lit");
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null) { mat = new Material(shader); AssetDatabase.CreateAsset(mat, path); }
            mat.shader = shader;
            mat.SetColor("_BaseColor", color);
            if (emission.HasValue)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", emission.Value);
                mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            }
            EditorUtility.SetDirty(mat);
            Mats[name] = mat;
            return mat;
        }

        // ------------------------------------------------------------------ Helpers
        static GameObject Box(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat, bool collider = true, PrimitiveType type = PrimitiveType.Cube)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            if (!collider) Object.DestroyImmediate(go.GetComponent<Collider>());
            return go;
        }

        static GameObject Empty(string name, Transform parent, Vector3 pos, Quaternion? rot = null)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = rot ?? Quaternion.identity;
            return go;
        }

        /// <summary>Texte en espace monde (le texte se lit depuis le côté -Z local).</summary>
        static Text Texte(string name, Transform parent, string content, Vector3 pos, Quaternion rot, Vector2 tailleM, int taillePolice, Color couleur)
        {
            var cgo = new GameObject(name, typeof(RectTransform), typeof(Canvas));
            cgo.transform.SetParent(parent, false);
            var crt = (RectTransform)cgo.transform;
            crt.localPosition = pos;
            crt.localRotation = rot;
            crt.sizeDelta = tailleM * 1000f;
            crt.localScale = Vector3.one * 0.001f;
            cgo.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
            var tgo = new GameObject("Texte", typeof(RectTransform), typeof(Text));
            tgo.transform.SetParent(cgo.transform, false);
            var trt = (RectTransform)tgo.transform;
            trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
            trt.offsetMin = trt.offsetMax = Vector2.zero;
            var t = tgo.GetComponent<Text>();
            t.font = _font;
            t.text = content;
            t.fontSize = taillePolice;
            t.color = couleur;
            t.alignment = TextAnchor.MiddleCenter;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            if (Loc.Existe(content)) tgo.AddComponent<LocalizedText>().cle = content;
            return t;
        }

        static SpatialSound Son(string name, Transform parent, Vector3 pos, SoundType type, bool loop = false, bool auto = false, float volume = 1f, float maxDist = 25f)
        {
            var go = Empty(name, parent, pos);
            go.AddComponent<AudioSource>();
            var s = go.AddComponent<SpatialSound>();
            s.clipPerso = null; // ignore the script's default clip: each sound is set explicitly
            s.sonParDefaut = type;
            s.enBoucle = loop;
            s.jouerAuDemarrage = auto;
            s.volume = volume;
            s.distanceMax = maxDist;
            return s;
        }

        /// <summary>Bouton poke. L'avant du bouton (+Z local) pointe vers l'intérieur du panneau.</summary>
        static PokeButton Bouton(string name, Transform parent, string label, Vector3 pos, Quaternion rot, Material couleur)
        {
            var root = Empty("Bouton_" + name, parent, pos, rot);
            Box("Socle", root.transform, new Vector3(0, 0, 0.02f), new Vector3(0.16f, 0.16f, 0.04f), Mat("Metal_Sombre", new Color(0.12f, 0.13f, 0.16f)), false);
            var cap = Box("Capuchon", root.transform, new Vector3(0, 0, -0.015f), new Vector3(0.11f, 0.11f, 0.04f), couleur, true, PrimitiveType.Cylinder);
            cap.transform.localRotation = Quaternion.Euler(90, 0, 0);
            cap.transform.localScale = new Vector3(0.11f, 0.02f, 0.11f);
            Object.DestroyImmediate(cap.GetComponent<Collider>());
            var bc = cap.AddComponent<BoxCollider>();
            bc.size = new Vector3(1f, 2f, 1f);
            // Le capuchon doit être enfant direct pour bouger : on le met dans un pivot non tourné
            var pivot = Empty("Pivot_Capuchon", root.transform, Vector3.zero);
            cap.transform.SetParent(pivot.transform, true);

            var inter = root.AddComponent<XRSimpleInteractable>();
            var filtre = root.AddComponent<XRPokeFilter>();
            filtre.pokeInteractable = inter;
            filtre.pokeCollider = bc;
            var pb = root.AddComponent<PokeButton>();
            pb.capuchon = pivot.transform;
            Texte("Etiquette", root.transform, label, new Vector3(0, 0.14f, -0.005f), Quaternion.identity, new Vector2(0.4f, 0.1f), 50, Color.white);
            return pb;
        }

        static void AjouterSimulateur()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(SimPrefab);
            if (prefab == null) { Debug.LogWarning("[Skyforge] Prefab XR Interaction Simulator introuvable."); return; }
            var sim = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            sim.name = "XR Interaction Simulator (éditeur seulement)";
            sim.tag = "EditorOnly"; // retiré automatiquement des builds casque
        }

        static GameObject AjouterRig(Vector3 pos, Quaternion rot, Transform parent = null)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(RigPrefab);
            var rig = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            if (parent != null) rig.transform.SetParent(parent, false);
            rig.transform.localPosition = pos;
            rig.transform.localRotation = rot;
            return rig;
        }

        static void Lumieres(Color ambiance)
        {
            var sun = new GameObject("Soleil").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.2f;
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(45, -30, 0);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = ambiance;
        }

        static void Note(string name, Transform parent, Vector3 pos, Quaternion rot, string texte)
        {
            var panel = Empty(name, parent, pos, rot);
            Box("Fond", panel.transform, new Vector3(0, 0, 0.01f), new Vector3(1.6f, 0.9f, 0.02f), Mat("Panneau", new Color(0.05f, 0.08f, 0.12f), new Color(0.02f, 0.05f, 0.08f)), false);
            Texte("Texte", panel.transform, texte, Vector3.zero, Quaternion.identity, new Vector2(1.5f, 0.85f), 55, new Color(0.7f, 0.95f, 1f));
        }

        // ------------------------------------------------------------------ Ticket
        static GameObject CreerPrefabTicket()
        {
            var go = new GameObject("Ticket");
            Box("Visuel", go.transform, Vector3.zero, new Vector3(0.14f, 0.004f, 0.07f), Mat("Ticket_Or", new Color(1f, 0.75f, 0.2f), new Color(0.4f, 0.25f, 0.02f)), false);
            Box("Bande", go.transform, new Vector3(-0.045f, 0.0025f, 0), new Vector3(0.02f, 0.002f, 0.07f), Mat("Ticket_Bande", new Color(0.1f, 0.6f, 0.8f), new Color(0.05f, 0.4f, 0.6f)), false);
            var bc = go.AddComponent<BoxCollider>();
            bc.size = new Vector3(0.14f, 0.02f, 0.07f);
            var rb = go.AddComponent<Rigidbody>();
            rb.mass = 0.05f;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            var grab = go.AddComponent<XRGrabInteractable>();
            grab.useDynamicAttach = true;
            grab.throwOnDetach = true;
            go.AddComponent<Ticket>();
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, PrefabDir + "/Ticket.prefab");
            Object.DestroyImmediate(go);
            return prefab;
        }

        // ================================================================== SCÈNE 1 : HALL
        static void ConstruireHall(GameObject ticketPrefab)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Lumieres(new Color(0.22f, 0.23f, 0.28f));
            GameObject.Find("Soleil").GetComponent<Light>().intensity = 0.5f;

            var env = new GameObject("Environnement").transform;
            // Dark, plain colours (dark universe)
            var sol = MatBrillant("Sol_Hall_Sombre", new Color(0.06f, 0.065f, 0.08f), 0.7f, 0.2f);
            var mur = MatBrillant("Mur_Hall_Sombre", new Color(0.07f, 0.075f, 0.1f), 0.3f, 0f);
            var murLong = mur;
            var murCloison = mur;
            var plafond = Mat("Plafond_Hall_Sombre", new Color(0.03f, 0.03f, 0.04f));
            var accent = Mat("Accent_Turquoise", new Color(0.1f, 0.8f, 0.9f), new Color(0.1f, 0.9f, 1f) * 1.5f);
            var orange = Mat("Accent_Orange", new Color(1f, 0.5f, 0.1f), new Color(1f, 0.45f, 0.05f) * 1.5f);

            // Sol du hall (téléportation libre)
            var solHall = Box("Sol_Hall", env, new Vector3(0, -0.05f, -7.5f), new Vector3(16, 0.1f, 15), sol);
            solHall.AddComponent<TeleportationArea>().interactionLayers = 1 << 31; // couche "Teleport" du rig Starter Assets
            // Sol d'embarquement : téléportation activée seulement quand la barrière est ouverte
            var solEmb = Box("Sol_Embarquement", env, new Vector3(0, -0.05f, 6f), new Vector3(16, 0.1f, 12), MatBrillant("Sol_Emb_Sombre", new Color(0.05f, 0.055f, 0.07f), 0.7f, 0.2f));
            var tpEmb = solEmb.AddComponent<TeleportationArea>();
            tpEmb.interactionLayers = 1 << 31;
            tpEmb.enabled = false;

            Box("Mur_Gauche", env, new Vector3(-8, 2.5f, -1.5f), new Vector3(0.3f, 5, 27), murLong);
            Box("Mur_Droit", env, new Vector3(8, 2.5f, -1.5f), new Vector3(0.3f, 5, 27), murLong);
            Box("Mur_Fond", env, new Vector3(0, 2.5f, 12), new Vector3(16, 5, 0.3f), mur);
            Box("Mur_Entree", env, new Vector3(0, 2.5f, -15), new Vector3(16, 5, 0.3f), mur);
            Box("Plafond", env, new Vector3(0, 5.05f, -1.5f), new Vector3(16, 0.1f, 27), plafond);
            // Thin cold neon lines
            Box("Neon_Gauche", env, new Vector3(-7.8f, 4.5f, -1.5f), new Vector3(0.05f, 0.05f, 26), accent, false);
            Box("Neon_Droit", env, new Vector3(7.8f, 4.5f, -1.5f), new Vector3(0.05f, 0.05f, 26), accent, false);
            Box("Neon_Sol_G", env, new Vector3(-7.8f, 0.05f, -1.5f), new Vector3(0.05f, 0.03f, 26), accent, false);
            Box("Neon_Sol_D", env, new Vector3(7.8f, 0.05f, -1.5f), new Vector3(0.05f, 0.03f, 26), accent, false);
            // Cloison avec l'ouverture de la barrière (x entre -1.2 et 1.2)
            Box("Cloison_Gauche", env, new Vector3(-4.6f, 1.25f, 0), new Vector3(6.8f, 2.5f, 0.2f), murCloison);
            Box("Cloison_Droite", env, new Vector3(4.6f, 1.25f, 0), new Vector3(6.8f, 2.5f, 0.2f), murCloison);
            for (int i = 0; i < 4; i++)
            {
                var l = new GameObject("Lumiere_Hall_" + i).AddComponent<Light>();
                l.type = LightType.Point; l.range = 10; l.intensity = 3f;
                l.color = i % 2 == 0 ? new Color(0.6f, 0.9f, 1f) : new Color(1f, 0.75f, 0.5f);
                l.transform.position = new Vector3(i % 2 == 0 ? -4 : 4, 4.2f, i < 2 ? -8 : 5);
                l.transform.SetParent(env, true);
            }

            // Titre de l'attraction
            Texte("Titre_Attraction", env, "SKYFORGE\n<size=60>MISSION ASTER</size>", new Vector3(0, 3.6f, 0.12f), Quaternion.identity, new Vector2(8, 1.6f), 160, new Color(1f, 0.7f, 0.25f));

            // Panneau d'instructions
            Note("Panneau_Instructions", env, new Vector3(0, 1.8f, -11f), Quaternion.identity,
                "WELCOME, RECRUIT!\n1. Get a ticket from the machine\n2. Place it on the reader\n3. Go through the gate and BOARD");

            // ---------- Machine à tickets du groupe (Assets/Prefabs/Machine.prefab), sinon distributeur de secours
            if (!PlacerMachineDuGroupe(ticketPrefab))
            {
            var distrib = Empty("Distributeur_Tickets", null, new Vector3(-2.6f, 0, -3.5f));
            Box("Corps", distrib.transform, new Vector3(0, 0.75f, 0), new Vector3(0.7f, 1.5f, 0.5f), Mat("Distributeur", new Color(0.15f, 0.3f, 0.45f)));
            Box("Bandeau", distrib.transform, new Vector3(0, 1.42f, -0.255f), new Vector3(0.66f, 0.1f, 0.01f), orange, false);
            Texte("Ecran", distrib.transform, "TICKETS\nPress the button", new Vector3(0, 1.28f, -0.26f), Quaternion.identity, new Vector2(0.6f, 0.18f), 50, Color.white);
            var btnTicket = Bouton("Ticket", distrib.transform, "TICKET", new Vector3(0, 1.05f, -0.27f), Quaternion.identity, orange);
            Box("Plateau", distrib.transform, new Vector3(0, 0.78f, -0.4f), new Vector3(0.4f, 0.03f, 0.3f), Mat("Metal_Sombre", Color.black));
            Box("Rebord", distrib.transform, new Vector3(0, 0.82f, -0.54f), new Vector3(0.4f, 0.06f, 0.02f), Mat("Metal_Sombre", Color.black));
            var sortie = Empty("Point_Sortie_Ticket", distrib.transform, new Vector3(0, 0.88f, -0.38f));
            var disp = distrib.AddComponent<TicketDispenser>();
            disp.prefabTicket = ticketPrefab;
            disp.pointDeSortie = sortie.transform;
            disp.sonImpression = Son("Son_Impression", distrib.transform, new Vector3(0, 0.9f, -0.3f), SoundType.Bip);
            UnityEventTools.AddPersistentListener(btnTicket.onPressed, disp.DistribuerTicket);

            }

            // Table avec un ticket périmé (pour tester le "SINON")
            var table = Empty("Table_Objets_Trouves", null, new Vector3(-4.2f, 0, -5f));
            Box("Plateau", table.transform, new Vector3(0, 0.75f, 0), new Vector3(0.9f, 0.05f, 0.6f), Mat("Bois", new Color(0.4f, 0.28f, 0.18f)));
            Box("Pied", table.transform, new Vector3(0, 0.37f, 0), new Vector3(0.1f, 0.74f, 0.1f), Mat("Metal_Sombre", Color.black));
            Texte("Etiquette", table.transform, "Lost and found", new Vector3(0, 0.95f, 0.25f), Quaternion.identity, new Vector2(0.8f, 0.12f), 60, Color.white);
            var perime = (GameObject)PrefabUtility.InstantiatePrefab(ticketPrefab);
            perime.name = "Ticket_PERIME";
            perime.transform.position = new Vector3(-4.2f, 0.80f, -5f);
            perime.GetComponent<Ticket>().estValide = false;
            foreach (var r in perime.GetComponentsInChildren<Renderer>()) r.sharedMaterial = Mat("Ticket_Perime", new Color(0.45f, 0.45f, 0.45f));
            var boite = Box("Canette_Vide", table.transform, new Vector3(0.25f, 0.84f, 0.1f), new Vector3(0.07f, 0.06f, 0.07f), orange, true, PrimitiveType.Cylinder);
            boite.AddComponent<Rigidbody>().mass = 0.1f;
            boite.AddComponent<XRGrabInteractable>().useDynamicAttach = true;

            // ---------- Barrière + lecteur
            var gateGo = Empty("Barriere_Acces", null, new Vector3(-1.2f, 0, 0));
            Box("Poteau", gateGo.transform, new Vector3(0, 0.55f, 0), new Vector3(0.2f, 1.1f, 0.2f), Mat("Metal_Clair", new Color(0.6f, 0.62f, 0.66f)));
            var pivot = Empty("Bras_Pivot", gateGo.transform, new Vector3(0, 1.0f, 0));
            Box("Bras", pivot.transform, new Vector3(1.2f, 0, 0), new Vector3(2.3f, 0.08f, 0.08f), orange, false);
            var bloqueur = gateGo.AddComponent<BoxCollider>();
            bloqueur.center = new Vector3(1.2f, 1.25f, 0);
            bloqueur.size = new Vector3(2.4f, 2.5f, 0.2f);
            var gate = gateGo.AddComponent<Gate>();
            gate.brasPivot = pivot.transform;
            gate.colliderBloquant = bloqueur;
            gate.sonOuverture = Son("Son_Barriere", gateGo.transform, new Vector3(0, 1, 0), SoundType.Souffle);
            gate.activerALOuverture = new Behaviour[] { tpEmb };

            var lecteurGo = Empty("Lecteur_Ticket", null, new Vector3(-1.75f, 0, -0.6f));
            Box("Pied", lecteurGo.transform, new Vector3(0, 0.5f, 0), new Vector3(0.3f, 1.0f, 0.3f), Mat("Metal_Clair", Color.gray));
            Box("Fente", lecteurGo.transform, new Vector3(0, 1.02f, 0), new Vector3(0.34f, 0.04f, 0.3f), accent);
            var voyant = Box("Voyant", lecteurGo.transform, new Vector3(0, 1.25f, 0.1f), Vector3.one * 0.1f, null, false, PrimitiveType.Sphere);
            var zone = Empty("Zone_Detection", lecteurGo.transform, new Vector3(0, 1.12f, 0));
            var trig = zone.AddComponent<BoxCollider>();
            trig.isTrigger = true;
            trig.size = new Vector3(0.36f, 0.2f, 0.34f);
            var reader = zone.AddComponent<TicketReader>();
            reader.barriere = gate;
            reader.voyant = voyant.GetComponent<Renderer>();
            reader.matVoyantAttente = Mat("Voyant_Attente", new Color(0.9f, 0.7f, 0.1f), new Color(0.8f, 0.6f, 0.05f) * 2f);
            reader.matVoyantOk = Mat("Voyant_Vert", new Color(0.1f, 1f, 0.2f), new Color(0.1f, 1f, 0.2f) * 3f);
            reader.matVoyantErreur = Mat("Voyant_Rouge", new Color(1f, 0.1f, 0.1f), new Color(1f, 0.05f, 0.05f) * 3f);
            voyant.GetComponent<Renderer>().sharedMaterial = reader.matVoyantAttente;
            reader.ecran = Texte("Ecran_Lecteur", lecteurGo.transform, "PLACE YOUR TICKET HERE", new Vector3(0, 1.45f, 0.1f), Quaternion.identity, new Vector2(0.6f, 0.25f), 45, Color.white);
            reader.sonValidation = Son("Son_Validation", lecteurGo.transform, new Vector3(0, 1.1f, 0), SoundType.Validation);
            reader.sonErreur = Son("Son_Erreur", lecteurGo.transform, new Vector3(0, 1.1f, 0), SoundType.Erreur);

            // ---------- Small colourful rocket sculpture in the hall
            ConstruireMiniFusee(new Vector3(3.2f, 0, -4f));

            // ---------- Zone d'embarquement
            var navette = Empty("Navette_Apercu", null, new Vector3(0, 0, 7.5f));
            Box("Coque", navette.transform, new Vector3(0, 0.7f, 0), new Vector3(2.2f, 1f, 3.5f), Mat("Wagon_Noir", new Color(0.03f, 0.03f, 0.04f)));
            Box("Verriere", navette.transform, new Vector3(0, 1.35f, -0.4f), new Vector3(1.6f, 0.6f, 1.6f), Mat("Verre", new Color(0.2f, 0.6f, 0.9f), new Color(0.05f, 0.2f, 0.4f)), false, PrimitiveType.Sphere);
            Box("Reacteur_G", navette.transform, new Vector3(-1.3f, 0.6f, 1.2f), new Vector3(0.4f, 0.6f, 0.4f), orange, false, PrimitiveType.Cylinder);
            Box("Reacteur_D", navette.transform, new Vector3(1.3f, 0.6f, 1.2f), new Vector3(0.4f, 0.6f, 0.4f), orange, false, PrimitiveType.Cylinder);
            Son("Son_Moteur_Navette", navette.transform, new Vector3(0, 0.7f, 1.2f), SoundType.Ronronnement, true, true, 0.5f, 15f);

            var pupitre = Empty("Pupitre_Embarquement", null, new Vector3(0, 0, 4f));
            Box("Pied", pupitre.transform, new Vector3(0, 0.5f, 0.1f), new Vector3(0.6f, 1.0f, 0.3f), Mat("Metal_Clair", Color.gray));
            Box("Plateau", pupitre.transform, new Vector3(0, 1.1f, 0.05f), new Vector3(0.7f, 0.4f, 0.1f), Mat("Distributeur", Color.blue));
            var btnEmb = Bouton("Embarquer", pupitre.transform, "BOARD", new Vector3(0, 1.05f, -0.01f), Quaternion.identity, Mat("Bouton_Vert", new Color(0.1f, 0.9f, 0.3f), new Color(0.05f, 0.6f, 0.15f)));
            var loaderGo = new GameObject("Gestion_Scenes");
            var loader = loaderGo.AddComponent<SceneLoader>();
            UnityEventTools.AddStringPersistentListener(btnEmb.onPressed, loader.ChargerScene, "Skyforge_Vol");

            // ---------- Audio d'ambiance 3D
            Son("Ambiance_HautParleur_1", env, new Vector3(-6, 4, -10), SoundType.Ambiance, true, true, 0.5f, 20f);
            Son("Ambiance_HautParleur_2", env, new Vector3(6, 4, 2), SoundType.Ambiance, true, true, 0.5f, 20f);
            // Musique d'ambiance originale générée par code, audio 3D à faible volume.
            // Pour la remplacer : glissez un fichier dans "Clip Perso".
            var musique = Son("MusiqueHall", env, new Vector3(0, 3.5f, -6f), SoundType.Musique, true, true, 0.55f, 45f);
            musique.distanceMin = 10f;

            // ---------- Language kiosk (near the spawn)
            {
                var posL = new Vector3(2.2f, 0, -7.6f);
                var borneL = Empty("Borne_Langues", null, posL, Quaternion.LookRotation(posL - new Vector3(0, 0, -9.5f)));
                Box("Pied", borneL.transform, new Vector3(0, 0.5f, 0.05f), new Vector3(0.85f, 1f, 0.12f), Mat("Metal_Sombre", Color.black));
                Box("Ecran", borneL.transform, new Vector3(0, 1.45f, 0.06f), new Vector3(0.85f, 0.45f, 0.05f), Mat("Metal_Sombre", Color.black));
                Texte("Titre", borneL.transform, "LANGUAGE", new Vector3(0, 1.5f, 0.03f), Quaternion.identity, new Vector2(0.8f, 0.15f), 80, new Color(0.4f, 0.9f, 1f));
                Texte("Sous_Titre", borneL.transform, "Language / Langue / Idioma", new Vector3(0, 1.36f, 0.03f), Quaternion.identity, new Vector2(0.8f, 0.1f), 40, Color.white);
                var sel = borneL.AddComponent<LanguageSelector>();
                var bEn = Bouton("English", borneL.transform, "ENGLISH", new Vector3(-0.27f, 1.05f, -0.01f), Quaternion.identity, Mat("Bouton_Bleu", new Color(0.2f, 0.5f, 1f), new Color(0.1f, 0.3f, 0.8f)));
                var bFr = Bouton("Francais", borneL.transform, "FRANÇAIS", new Vector3(0f, 1.05f, -0.01f), Quaternion.identity, Mat("Bouton_Blanc", new Color(0.95f, 0.95f, 1f), new Color(0.4f, 0.4f, 0.45f)));
                var bPt = Bouton("Portugues", borneL.transform, "PORTUGUÊS", new Vector3(0.27f, 1.05f, -0.01f), Quaternion.identity, Mat("Bouton_Rouge", new Color(1f, 0.25f, 0.2f), new Color(0.6f, 0.1f, 0.05f)));
                UnityEventTools.AddPersistentListener(bEn.onPressed, sel.ChoisirAnglais);
                UnityEventTools.AddPersistentListener(bFr.onPressed, sel.ChoisirFrancais);
                UnityEventTools.AddPersistentListener(bPt.onPressed, sel.ChoisirPortugais);
            }

            // ---------- Joueur
            AjouterRig(new Vector3(0, 0, -9f), Quaternion.identity);
            AjouterEventSystemXR();
            AjouterSimulateur();

            EditorSceneManager.SaveScene(scene, HallScene);
        }

        // ================================================================== SCÈNE 2 : VOL
        static void ConstruireVol()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Lumieres(new Color(0.12f, 0.11f, 0.16f));
            GameObject.Find("Soleil").GetComponent<Light>().intensity = 0.55f;
            var accent = Mat("Accent_Turquoise", Color.cyan);
            var orange = Mat("Accent_Orange", new Color(1f, 0.5f, 0.1f));

            // ---------- Trajet (Spline)
            var trajetGo = new GameObject("Trajet_Spline");
            var container = trajetGo.AddComponent<SplineContainer>();
            var spline = container.Spline;
            spline.Clear();
            const float H = 0.3f;
            var points = new[]
            {
                // Trajet plat (même hauteur partout), seuls les virages restent
                new float3(0, H, 0), new float3(0, H, 25), new float3(15, H, 50), new float3(45, H, 62),
                new float3(65, H, 40), new float3(55, H, 12), new float3(30, H, -5), new float3(5, H, -15), new float3(-15, H, -15)
            };
            foreach (var p in points) spline.Add(new BezierKnot(p), TangentMode.AutoSmooth);

            // Échantillons du trajet (pour dégager les tours et dessiner la piste)
            _trajet.Clear();
            for (int i = 0; i <= 200; i++) _trajet.Add((Vector3)container.EvaluatePosition(i / 200f));

            // ---------- Décor : espace (ciel étoilé, planètes, astéroïdes)
            var env = new GameObject("Environnement_Espace").transform;
            CielEtoile();
            var rng = new System.Random(42);
            Box("Planete_Geante", env, new Vector3(-180, 40, 220), Vector3.one * 160, Mat("Planete_Violette", new Color(0.45f, 0.2f, 0.7f), new Color(0.25f, 0.08f, 0.4f)), false, PrimitiveType.Sphere);
            var anneau = Box("Anneau_Planete", env, new Vector3(-180, 40, 220), new Vector3(300, 0.5f, 300), Mat("Anneau", new Color(0.8f, 0.7f, 0.5f), new Color(0.3f, 0.25f, 0.15f)), false, PrimitiveType.Cylinder);
            anneau.transform.rotation = Quaternion.Euler(20, 0, 15);
            Box("Planete_Bleue", env, new Vector3(220, -30, -120), Vector3.one * 90, Mat("Planete_Bleue", new Color(0.1f, 0.4f, 0.9f), new Color(0.05f, 0.2f, 0.5f)), false, PrimitiveType.Sphere);
            Box("Lune", env, new Vector3(120, 70, 180), Vector3.one * 30, Mat("Lune", new Color(0.7f, 0.7f, 0.75f), new Color(0.15f, 0.15f, 0.18f)), false, PrimitiveType.Sphere);
            Box("Etoile_Lointaine", env, new Vector3(60, 90, -250), Vector3.one * 40, Mat("Soleil_Orange", new Color(1f, 0.6f, 0.2f), new Color(1f, 0.5f, 0.1f) * 3f, true), false, PrimitiveType.Sphere);
            var roche = Mat("Asteroide", new Color(0.35f, 0.32f, 0.3f));
            for (int i = 0; i < 90; i++)
            {
                var p = new Vector3((float)(rng.NextDouble() * 200 - 75), (float)(rng.NextDouble() * 40 - 12), (float)(rng.NextDouble() * 200 - 70));
                if (ProcheDuTrajet(p, 9f)) continue; // ne bloque pas le trajet
                float sz = 0.8f + (float)rng.NextDouble() * 5f;
                var a = Box("Asteroide_" + i, env, p, new Vector3(sz, sz * (0.6f + (float)rng.NextDouble() * 0.6f), sz * (0.7f + (float)rng.NextDouble() * 0.5f)), roche, false, i % 2 == 0 ? PrimitiveType.Sphere : PrimitiveType.Cube);
                a.transform.rotation = Quaternion.Euler((float)rng.NextDouble() * 360, (float)rng.NextDouble() * 360, (float)rng.NextDouble() * 360);
            }
            // Lumières colorées type "nébuleuse"
            foreach (var (pos, col) in new[] { (new Vector3(20, 15, 40), new Color(0.4f, 0.3f, 1f)), (new Vector3(50, 12, 10), new Color(1f, 0.3f, 0.7f)), (new Vector3(0, 12, -10), new Color(0.2f, 1f, 0.8f)) })
            {
                var l = new GameObject("Lumiere_Nebuleuse").AddComponent<Light>();
                l.type = LightType.Point; l.range = 60; l.intensity = 4f; l.color = col;
                l.transform.SetParent(env); l.transform.position = pos;
            }

            // Piste lumineuse au sol qui suit le trajet
            var piste = new GameObject("Piste").transform;
            var matPiste = Mat("Piste", new Color(0.08f, 0.08f, 0.12f));
            var matBord = Mat("Piste_Bord", new Color(0.3f, 1f, 0.4f), new Color(0.2f, 1f, 0.3f) * 1.5f);
            for (int i = 0; i < _trajet.Count - 1; i++)
            {
                Vector3 a = _trajet[i], b = _trajet[i + 1];
                a.y = b.y = 0f;
                var seg = Empty("Segment_" + i, piste, (a + b) / 2f, Quaternion.LookRotation(b - a));
                float l = Vector3.Distance(a, b) + 0.1f;
                Box("Sol", seg.transform, new Vector3(0, 0.01f, 0), new Vector3(2.6f, 0.02f, l), matPiste, false);
                Box("Bord_G", seg.transform, new Vector3(-1.35f, 0.03f, 0), new Vector3(0.1f, 0.04f, l), matBord, false);
                Box("Bord_D", seg.transform, new Vector3(1.35f, 0.03f, 0), new Vector3(0.1f, 0.04f, l), matBord, false);
            }

            // ---------- Véhicule
            var veh = new GameObject("Vehicule_Navette");
            var anim = veh.AddComponent<SplineAnimate>();
            anim.Container = container;
            anim.Loop = SplineAnimate.LoopMode.Once;
            anim.PlayOnAwake = false;
            anim.Duration = 55f;
            anim.Alignment = SplineAnimate.AlignmentMode.SplineElement;
            var coque = Mat("Wagon_Noir", new Color(0.03f, 0.03f, 0.04f));
            coque.SetFloat("_Smoothness", 0.85f);
            // Placeholder visuel du véhicule (le groupe peut aussi le remplacer)
            var visuel = Empty("Visuel_Vehicule", veh.transform, Vector3.zero);
            Box("Plancher", visuel.transform, new Vector3(0, -0.05f, 0.2f), new Vector3(1.6f, 0.1f, 2.4f), coque, false);
            Box("Flanc_G", visuel.transform, new Vector3(-0.8f, 0.3f, 0.2f), new Vector3(0.08f, 0.6f, 2.4f), coque, false);
            Box("Flanc_D", visuel.transform, new Vector3(0.8f, 0.3f, 0.2f), new Vector3(0.08f, 0.6f, 2.4f), coque, false);
            Box("Nez", visuel.transform, new Vector3(0, 0.15f, 1.6f), new Vector3(1.6f, 0.4f, 0.6f), coque, false);
            Box("Reacteur_G", visuel.transform, new Vector3(-1f, 0.2f, -0.8f), new Vector3(0.35f, 0.5f, 0.35f), orange, false, PrimitiveType.Cylinder).transform.localRotation = Quaternion.Euler(90, 0, 0);
            Box("Reacteur_D", visuel.transform, new Vector3(1f, 0.2f, -0.8f), new Vector3(0.35f, 0.5f, 0.35f), orange, false, PrimitiveType.Cylinder).transform.localRotation = Quaternion.Euler(90, 0, 0);
            Box("Siege", visuel.transform, new Vector3(0, 0.25f, -0.35f), new Vector3(0.6f, 0.5f, 0.5f), Mat("Siege", new Color(0.2f, 0.2f, 0.25f)), false);

            // Console de bord (face au joueur)
            var console = Empty("Console", veh.transform, new Vector3(0, 0, 0.75f));
            Box("Pupitre", console.transform, new Vector3(0, 0.45f, 0.05f), new Vector3(1.2f, 0.9f, 0.12f), Mat("Metal_Sombre", Color.black), false);
            var scoreTxt = Texte("Ecran_Score", console.transform, "SCORE: 0", new Vector3(-0.3f, 1.2f, 0.1f), Quaternion.identity, new Vector2(0.5f, 0.25f), 55, new Color(0.4f, 1f, 1f));
            var infoTxt = Texte("Ecran_Info", console.transform, "Get ready...", new Vector3(0.3f, 1.2f, 0.1f), Quaternion.identity, new Vector2(0.55f, 0.25f), 45, new Color(1f, 0.8f, 0.4f));

            // Blaster sur son support
            var support = Empty("Support_Blaster", console.transform, new Vector3(0.5f, 0.95f, -0.15f));
            var blasterGo = CreerBlaster(support.transform, accent, orange);
            // Second blaster for the left hand
            var supportG = Empty("Support_Blaster_Gauche", console.transform, new Vector3(-0.5f, 0.95f, -0.15f));
            CreerBlaster(supportG.transform, accent, orange).name = "Blaster_Gauche";

            // Joueur assis dans le véhicule
            var rig = AjouterRig(new Vector3(0, 0, -0.35f), Quaternion.identity, veh.transform);
            rig.AddComponent<RideRigSetup>();

            // Sons du véhicule
            var moteur = Son("Son_Moteur", veh.transform, new Vector3(0, 0.2f, -0.9f), SoundType.Ronronnement, true, false, 0.4f, 20f);
            // Musique du manège : musique générée par défaut, remplaçable via "Clip Perso".
            var musique = Son("MusiqueManege", veh.transform, new Vector3(0, 1.2f, 0.9f), SoundType.Musique, true, true, 1f, 40f);
            musique.distanceMin = 6f;
            musique.clipPerso = TrouverMusique();

            var ride = veh.AddComponent<RideController>();
            ride.animationTrajet = anim;
            ride.ecranInfo = infoTxt;
            ride.moteur = moteur;


            // ---------- Cibles le long du trajet
            var cibles = new GameObject("Cibles").transform;
            var rouge = Mat("Cible_Rouge", new Color(1f, 0.15f, 0.1f), new Color(1f, 0.1f, 0.05f) * 2f);
            for (int i = 0; i < 26; i++)
            {
                float t = 0.05f + i * 0.033f;
                Vector3 pos = (Vector3)container.EvaluatePosition(t);
                Vector3 tan = ((Vector3)container.EvaluateTangent(t)).normalized;
                Vector3 cote = Vector3.Cross(Vector3.up, tan).normalized;
                pos += cote * ((i % 2 == 0 ? 1 : -1) * (5f + (i % 3) * 2f)) + Vector3.up * (1.5f + (i % 4));
                pos += tan * 10f; // un peu en avant, pour avoir le temps de viser
                var cible = Empty("Drone_Cible_" + (i + 1), cibles, pos);
                Box("Corps", cible.transform, Vector3.zero, Vector3.one * 1.2f, rouge, true, PrimitiveType.Sphere);
                Box("Anneau", cible.transform, Vector3.zero, new Vector3(2f, 0.08f, 2f), Mat("Metal_Clair", Color.gray), false, PrimitiveType.Cylinder);
                var tg = cible.AddComponent<Target>();
                tg.points = i % 4 == 3 ? 250 : 100;
            }

            // ---------- Giant robot (the group's HeroStatue) with a swinging arm that blocks shots
            var heroPrefabVol = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/HeroStatue.prefab");
            if (heroPrefabVol != null)
            {
                const float tRobot = 0.45f;
                Vector3 pT = (Vector3)container.EvaluatePosition(tRobot);
                Vector3 tanR = ((Vector3)container.EvaluateTangent(tRobot)).normalized;
                Vector3 cote = Vector3.Cross(Vector3.up, tanR).normalized;
                Vector3 posR = pT + cote * 13f + tanR * 10f;
                posR.y = -1.5f;
                var robot = (GameObject)PrefabUtility.InstantiatePrefab(heroPrefabVol);
                PrefabUtility.UnpackPrefabInstance(robot, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
                robot.name = "Giant_Robot";
                Vector3 vers = posR - pT; vers.y = 0;
                robot.transform.SetPositionAndRotation(posR, Quaternion.LookRotation(vers));
                robot.transform.localScale = Vector3.one * 4f;
                // clear asteroids around the robot
                var aSupprimer = new List<GameObject>();
                foreach (Transform c in env) if (c.name.StartsWith("Asteroide_") && Vector3.Distance(c.position, posR + Vector3.up * 6f) < 16f) aSupprimer.Add(c.gameObject);
                foreach (var g in aSupprimer) Object.DestroyImmediate(g);

                var armR = Chercher(robot.transform, "ArmR");
                var fistR = Chercher(robot.transform, "FistR");
                if (armR != null)
                {
                    var epaule = new Vector3(0.55f, 2.57f, 0f);
                    var pivotBras = Empty("Arm_Pivot", robot.transform, epaule);
                    armR.SetParent(pivotBras.transform, true);
                    if (fistR != null) fistR.SetParent(pivotBras.transform, true);
                    foreach (var part in new[] { armR, fistR })
                        if (part != null && part.GetComponent<Collider>() == null) part.gameObject.AddComponent<BoxCollider>();
                    pivotBras.AddComponent<RobotArmSwing>();

                    // Targets placed in the arm's arc, just behind it: the arm sweeps in front of them
                    var cyan = Mat("Cible_Bonus", new Color(1f, 0.85f, 0.1f), new Color(1f, 0.7f, 0f) * 2f);
                    float[] angles = { 20f, 55f, 90f };
                    for (int k = 0; k < angles.Length; k++)
                    {
                        float a = angles[k] * Mathf.Deg2Rad;
                        var local = epaule + new Vector3(Mathf.Sin(a), Mathf.Cos(a), 0f) * 0.8f + new Vector3(0, 0, 0.3f);
                        var cible = Empty("Drone_Robot_" + (k + 1), cibles, robot.transform.TransformPoint(local));
                        Box("Corps", cible.transform, Vector3.zero, Vector3.one * 1.1f, cyan, true, PrimitiveType.Sphere);
                        Box("Anneau", cible.transform, Vector3.zero, new Vector3(1.8f, 0.08f, 1.8f), Mat("Metal_Clair", Color.gray), false, PrimitiveType.Cylinder);
                        var tg = cible.AddComponent<Target>();
                        tg.points = 500;
                        tg.amplitudeFlottement = 0.1f;
                    }
                }
            }

            // ---------- Enemy robots throwing moon rocks
            var prefabRoche = CreerPrefabRoche();
            var ennemis = new GameObject("Robots_Ennemis").transform;
            float[] tRobots = { 0.12f, 0.25f, 0.36f, 0.55f, 0.66f, 0.78f, 0.88f };
            for (int i = 0; i < tRobots.Length; i++)
            {
                Vector3 p = (Vector3)container.EvaluatePosition(tRobots[i]);
                Vector3 tg = ((Vector3)container.EvaluateTangent(tRobots[i])).normalized;
                Vector3 cote = Vector3.Cross(Vector3.up, tg).normalized * (i % 2 == 0 ? -1f : 1f);
                Vector3 pos = p + cote * (9f + (i % 3) * 3f) + tg * 12f + Vector3.up * (2f + (i % 3) * 1.5f);
                CreerRobotEnnemi(ennemis, pos, prefabRoche, i);
            }

            // ---------- Companion drone "Bip" (the group's drone model)
            ConstruireCompagnon(veh.transform, ride);

            // ---------- Final challenge: giant planet + automatic photo + EXIT
            ConstruireDefiFinal((Vector3)container.EvaluatePosition(1f), ((Vector3)container.EvaluateTangent(1f)).normalized, infoTxt, console.transform, ride);

            // ---------- Score
            var gestion = new GameObject("Gestion_Jeu");
            gestion.AddComponent<ScoreManager>().affichageScore = scoreTxt;

            AjouterEventSystemXR();
            AjouterSimulateur();
            EditorSceneManager.SaveScene(scene, VolScene);
        }

        /// <summary>Crée un ciel étoilé (texture panoramique générée) et l'applique comme skybox.</summary>
        static void CielEtoile()
        {
            const string texPath = MatDir + "/Ciel_Etoile.png";
            const int W = 4096, Hh = 2048;
            var tex = new Texture2D(W, Hh, TextureFormat.RGB24, false);
            var px = new Color32[W * Hh];
            var rng = new System.Random(7);
            for (int y = 0; y < Hh; y++)
                for (int x = 0; x < W; x++)
                {
                    // Nébuleuse très discrète (bandes de couleur)
                    float u = x / (float)W, v = y / (float)Hh;
                    float neb = Mathf.PerlinNoise(u * 6f, v * 6f) * Mathf.PerlinNoise(u * 2f + 3f, v * 2f);
                    px[y * W + x] = new Color(0.02f + neb * 0.18f, 0.01f + neb * 0.05f, 0.05f + neb * 0.25f);
                }
            for (int i = 0; i < 9000; i++)
            {
                int x = rng.Next(W), y = rng.Next(Hh);
                float b = (float)rng.NextDouble();
                b = b * b * b;
                px[y * W + x] = Color.Lerp(new Color(0.5f, 0.5f, 0.6f), Color.white, b);
                if (b > 0.6f && x + 1 < W && y + 1 < Hh) { px[y * W + x + 1] = px[(y + 1) * W + x] = px[y * W + x]; }
            }
            tex.SetPixels32(px);
            File.WriteAllBytes(texPath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(texPath);
            var imp = (TextureImporter)AssetImporter.GetAtPath(texPath);
            imp.mipmapEnabled = false; imp.wrapModeU = TextureWrapMode.Repeat; imp.wrapModeV = TextureWrapMode.Clamp;
            imp.maxTextureSize = 4096;
            imp.SaveAndReimport();
            var skyPath = MatDir + "/Ciel_Espace.mat";
            var sky = AssetDatabase.LoadAssetAtPath<Material>(skyPath);
            if (sky == null) { sky = new Material(Shader.Find("Skybox/Panoramic")); AssetDatabase.CreateAsset(sky, skyPath); }
            sky.SetTexture("_MainTex", AssetDatabase.LoadAssetAtPath<Texture2D>(texPath));
            sky.SetFloat("_Exposure", 0.6f);
            sky.SetFloat("_Mapping", 1f); // latitude-longitude
            sky.SetFloat("_ImageType", 0f); // 360°
            EditorUtility.SetDirty(sky);
            RenderSettings.skybox = sky;
        }

        /// <summary>The group's own music file (first audio file found in Assets/Audio or Assets/Skyforge).</summary>
        static AudioClip TrouverMusique()
        {
            var choisie = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Musique_Manege_MainTheme.mp3");
            if (choisie != null) return choisie;
            foreach (var guid in AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets/Audio", "Assets/Skyforge" }))
                return AssetDatabase.LoadAssetAtPath<AudioClip>(AssetDatabase.GUIDToAssetPath(guid));
            return null;
        }

        static void ConstruireMiniFusee(Vector3 pos)
        {
            var root = Empty("Mini_Rocket_Sculpture", null, pos, Quaternion.Euler(0, -20, 0));
            Box("Pedestal", root.transform, new Vector3(0, 0.2f, 0), new Vector3(0.9f, 0.2f, 0.9f), Mat("Pastel_Turquoise", new Color(0.3f, 0.85f, 0.8f)), true, PrimitiveType.Cylinder);
            Box("Pedestal_Ring", root.transform, new Vector3(0, 0.41f, 0), new Vector3(0.95f, 0.02f, 0.95f), Mat("Gold_Shiny", new Color(1f, 0.8f, 0.25f), new Color(0.4f, 0.3f, 0.05f)), false, PrimitiveType.Cylinder);
            var fusee = Empty("Rocket", root.transform, new Vector3(0, 0.55f, 0));
            var sp = fusee.AddComponent<Spinner>();
            sp.degreesPerSecond = new Vector3(0, 30, 0);
            var rouge = Mat("Candy_Red", new Color(1f, 0.25f, 0.35f), new Color(0.3f, 0.02f, 0.05f));
            var blanc = Mat("Cream_White", new Color(1f, 0.97f, 0.9f));
            var violet = Mat("Pastel_Purple", new Color(0.65f, 0.45f, 1f), new Color(0.15f, 0.08f, 0.3f));
            var jaune = Mat("Sun_Yellow", new Color(1f, 0.85f, 0.2f), new Color(0.5f, 0.35f, 0f));
            var bleu = Mat("Window_Blue", new Color(0.3f, 0.75f, 1f), new Color(0.1f, 0.5f, 1f) * 1.5f);
            Box("Body", fusee.transform, new Vector3(0, 0.45f, 0), new Vector3(0.32f, 0.35f, 0.32f), blanc, false, PrimitiveType.Cylinder);
            Box("Stripe", fusee.transform, new Vector3(0, 0.3f, 0), new Vector3(0.33f, 0.04f, 0.33f), rouge, false, PrimitiveType.Cylinder);
            Box("Nose", fusee.transform, new Vector3(0, 0.88f, 0), new Vector3(0.32f, 0.4f, 0.32f), rouge, false, PrimitiveType.Sphere);
            Box("Window", fusee.transform, new Vector3(0, 0.55f, -0.15f), new Vector3(0.14f, 0.14f, 0.05f), bleu, false, PrimitiveType.Sphere);
            for (int i = 0; i < 3; i++)
            {
                var aile = Empty("Fin_" + i, fusee.transform, new Vector3(0, 0.18f, 0), Quaternion.Euler(0, i * 120, 0));
                Box("Fin", aile.transform, new Vector3(0, 0, -0.2f), new Vector3(0.03f, 0.22f, 0.16f), violet, false);
            }
            Box("Flame", fusee.transform, new Vector3(0, 0.03f, 0), new Vector3(0.16f, 0.12f, 0.16f), Mat("Flame_Orange", new Color(1f, 0.55f, 0.1f), new Color(1f, 0.45f, 0f) * 3f), false, PrimitiveType.Sphere);
            // Little planets orbiting the rocket
            var orbite = Empty("Orbit", root.transform, new Vector3(0, 1.0f, 0));
            orbite.AddComponent<Spinner>().degreesPerSecond = new Vector3(0, -60, 0);
            Box("Planet_Yellow", orbite.transform, new Vector3(0.45f, 0, 0), Vector3.one * 0.1f, jaune, false, PrimitiveType.Sphere);
            Box("Planet_Purple", orbite.transform, new Vector3(-0.4f, 0.15f, 0.2f), Vector3.one * 0.08f, violet, false, PrimitiveType.Sphere);
            Box("Planet_Blue", orbite.transform, new Vector3(0.1f, -0.1f, -0.45f), Vector3.one * 0.07f, bleu, false, PrimitiveType.Sphere);
            var spot = new GameObject("Spot_Rocket").AddComponent<Light>();
            spot.type = LightType.Point; spot.range = 3f; spot.intensity = 2f; spot.color = new Color(1f, 0.8f, 0.95f);
            spot.transform.SetParent(root.transform, false);
            spot.transform.localPosition = new Vector3(0, 2f, -0.6f);
        }

        /// <summary>Simple cartoon avatar: head at the origin, body below, 4 hair styles.</summary>
        static GameObject ConstruireAvatar(Transform parent, Vector3 pos, Quaternion rot)
        {
            var root = Empty("Avatar", parent, pos, rot);
            var peau = Mat("Avatar_Peau", Color.white);
            var tshirt = Mat("Avatar_Tshirt", new Color(0.15f, 0.15f, 0.2f));
            var blanc = Mat("Avatar_Blanc", Color.white);
            var noir = Mat("Avatar_Noir", new Color(0.05f, 0.05f, 0.05f));
            var r = new System.Collections.Generic.List<Renderer>();
            r.Add(Box("Tete", root.transform, Vector3.zero, Vector3.one * 0.26f, peau, false, PrimitiveType.Sphere).GetComponent<Renderer>());
            r.Add(Box("Nez", root.transform, new Vector3(0, -0.02f, 0.13f), Vector3.one * 0.05f, peau, false, PrimitiveType.Sphere).GetComponent<Renderer>());
            for (int s = -1; s <= 1; s += 2)
            {
                Box("Oeil", root.transform, new Vector3(0.055f * s, 0.035f, 0.105f), Vector3.one * 0.065f, blanc, false, PrimitiveType.Sphere);
                Box("Pupille", root.transform, new Vector3(0.055f * s, 0.035f, 0.135f), Vector3.one * 0.03f, noir, false, PrimitiveType.Sphere);
                r.Add(Box("Bras", root.transform, new Vector3(0.26f * s, -0.5f, 0), new Vector3(0.1f, 0.42f, 0.1f), peau, false).GetComponent<Renderer>());
            }
            Box("Sourire", root.transform, new Vector3(0, -0.075f, 0.115f), new Vector3(0.09f, 0.018f, 0.02f), noir, false);
            r.Add(Box("Cou", root.transform, new Vector3(0, -0.17f, 0), new Vector3(0.09f, 0.08f, 0.09f), peau, false, PrimitiveType.Cylinder).GetComponent<Renderer>());
            Box("Corps", root.transform, new Vector3(0, -0.46f, 0), new Vector3(0.4f, 0.5f, 0.22f), tshirt, false);
            var pantalon = Mat("Avatar_Pantalon", new Color(0.2f, 0.25f, 0.5f));
            Box("Jambe_G", root.transform, new Vector3(-0.1f, -0.96f, 0), new Vector3(0.14f, 0.5f, 0.15f), pantalon, false);
            Box("Jambe_D", root.transform, new Vector3(0.1f, -0.96f, 0), new Vector3(0.14f, 0.5f, 0.15f), pantalon, false);

            var coiffures = new GameObject[4];
            // 0: pink afro
            var c0 = Empty("Coiffure_Afro", root.transform, Vector3.zero);
            Box("Afro", c0.transform, new Vector3(0, 0.08f, -0.03f), Vector3.one * 0.38f, Mat("Cheveux_Rose", new Color(1f, 0.35f, 0.75f)), false, PrimitiveType.Sphere);
            coiffures[0] = c0;
            // 1: green mohawk
            var c1 = Empty("Coiffure_Crete", root.transform, Vector3.zero);
            Box("Crete", c1.transform, new Vector3(0, 0.17f, -0.01f), new Vector3(0.06f, 0.2f, 0.32f), Mat("Cheveux_Vert", new Color(0.2f, 1f, 0.3f)), false);
            coiffures[1] = c1;
            // 2: blue spikes
            var c2 = Empty("Coiffure_Pics", root.transform, Vector3.zero);
            var bleu = Mat("Cheveux_Bleu", new Color(0.2f, 0.85f, 1f));
            for (int k = 0; k < 5; k++)
            {
                float a = -50f + k * 25f;
                var pic = Box("Pic", c2.transform, Quaternion.Euler(0, 0, a) * new Vector3(0, 0.15f, 0), new Vector3(0.07f, 0.16f, 0.07f), bleu, false);
                pic.transform.localRotation = Quaternion.Euler(0, 45, a);
            }
            coiffures[2] = c2;
            // 3: yellow pigtails
            var c3 = Empty("Coiffure_Couettes", root.transform, Vector3.zero);
            var jaune = Mat("Cheveux_Jaune", new Color(1f, 0.9f, 0.15f));
            Box("Calotte", c3.transform, new Vector3(0, 0.06f, -0.01f), new Vector3(0.28f, 0.18f, 0.28f), jaune, false, PrimitiveType.Sphere);
            Box("Couette_G", c3.transform, new Vector3(-0.17f, 0.02f, -0.04f), Vector3.one * 0.12f, jaune, false, PrimitiveType.Sphere);
            Box("Couette_D", c3.transform, new Vector3(0.17f, 0.02f, -0.04f), Vector3.one * 0.12f, jaune, false, PrimitiveType.Sphere);
            coiffures[3] = c3;

            var look = root.AddComponent<AvatarLook>();
            look.peau = r.ToArray();
            look.coiffures = coiffures;
            return root;
        }

        static GameObject CreerPrefabRoche()
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "Moon_Rock";
            go.transform.localScale = new Vector3(0.45f, 0.38f, 0.42f);
            go.GetComponent<Renderer>().sharedMaterial = Mat("Moon_Rock", new Color(0.75f, 0.73f, 0.7f), new Color(0.15f, 0.12f, 0.1f));
            go.AddComponent<MoonRock>();
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, PrefabDir + "/Moon_Rock.prefab");
            Object.DestroyImmediate(go);
            return prefab;
        }

        static void CreerRobotEnnemi(Transform parent, Vector3 pos, GameObject prefabRoche, int i)
        {
            var root = Empty("Enemy_Robot_" + (i + 1), parent, pos);
            var corps = Mat("Enemy_Body", new Color(0.18f, 0.18f, 0.22f));
            var oeil = Mat("Enemy_Eye", new Color(1f, 0.1f, 0.1f), new Color(1f, 0.05f, 0.05f) * 3f);
            Box("Body", root.transform, Vector3.zero, new Vector3(0.9f, 1.1f, 0.6f), corps, true);
            Box("Head", root.transform, new Vector3(0, 0.85f, 0), Vector3.one * 0.6f, corps, true, PrimitiveType.Sphere);
            Box("Eye", root.transform, new Vector3(0, 0.88f, 0.26f), new Vector3(0.35f, 0.1f, 0.1f), oeil, false);
            Box("Jet", root.transform, new Vector3(0, -0.7f, 0), new Vector3(0.4f, 0.25f, 0.4f), Mat("Accent_Orange", Color.yellow), false, PrimitiveType.Sphere);
            var epaule = Empty("Arm_Pivot", root.transform, new Vector3(0.55f, 0.4f, 0));
            Box("Arm", epaule.transform, new Vector3(0, -0.35f, 0), new Vector3(0.18f, 0.7f, 0.18f), corps, false);
            var main = Empty("Hand", epaule.transform, new Vector3(0, -0.75f, 0.1f));
            Box("Rock_In_Hand", main.transform, Vector3.zero, Vector3.one * 0.3f, Mat("Moon_Rock", Color.gray), false, PrimitiveType.Sphere);
            var lanceur = root.AddComponent<RockThrower>();
            lanceur.main = main.transform;
            lanceur.bras = epaule.transform;
            lanceur.prefabRoche = prefabRoche;
            lanceur.vitesseRoche = 4.5f + (i % 3) * 0.8f;
            var sp = root.AddComponent<Spinner>();
            sp.degreesPerSecond = Vector3.zero;
            sp.bob = 0.4f;
        }

        static void AjouterEventSystemXR()
        {
            // Nécessaire pour cliquer sur les écrans UI (machine à tickets, borne photo) avec le rayon ou le doigt.
            new GameObject("EventSystem", typeof(UnityEngine.EventSystems.EventSystem), typeof(UnityEngine.XR.Interaction.Toolkit.UI.XRUIInputModule));
        }

        static Transform Chercher(Transform t, string nom)
        {
            if (t.name == nom) return t;
            foreach (Transform c in t) { var r = Chercher(c, nom); if (r != null) return r; }
            return null;
        }

        static bool PlacerMachineDuGroupe(GameObject ticketPrefab)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Machine.prefab");
            if (prefab == null) return false;
            var m = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            m.name = "Machine_Tickets";
            m.transform.SetPositionAndRotation(new Vector3(-2.6f, 0, -3.5f), Quaternion.identity);
            var ui = m.GetComponentInChildren<TicketMachineUI>();
            if (ui != null)
            {
                ui.ticketPrefab = ticketPrefab;
                EditorUtility.SetDirty(ui);
            }
            // Plateau pour récupérer les tickets qui sortent de la fente
            var metal = Mat("Metal_Sombre", Color.black);
            Box("Plateau_Tickets", m.transform, new Vector3(0, 0.7f, -0.5f), new Vector3(0.45f, 0.03f, 0.28f), metal);
            Box("Rebord_Tickets", m.transform, new Vector3(0, 0.74f, -0.63f), new Vector3(0.45f, 0.06f, 0.02f), metal);
            // Le bouton physique de la machine devient un bouton "poke" qui achète un ticket
            var bouton = Chercher(m.transform, "Button");
            if (bouton != null && ui != null)
            {
                var col = bouton.GetComponent<Collider>();
                if (col == null) col = bouton.gameObject.AddComponent<BoxCollider>();
                var inter = bouton.gameObject.AddComponent<XRSimpleInteractable>();
                var filtre = bouton.gameObject.AddComponent<XRPokeFilter>();
                filtre.pokeInteractable = inter;
                filtre.pokeCollider = col;
                filtre.pokeConfiguration = new PokeThresholdDatumProperty(new PokeThresholdData { pokeDirection = PokeAxis.Y });
                var pb = bouton.gameObject.AddComponent<PokeButton>();
                UnityEventTools.AddPersistentListener(pb.onPressed, ui.Buy);
            }
            // One ticket per press: hide + / - and the people counter, title becomes BUY TICKET
            foreach (var nom in new[] { "PlusButton", "MinusButton", "PeopleText" })
            {
                var t = Chercher(m.transform, nom);
                if (t != null) t.gameObject.SetActive(false);
            }
            if (ui != null) ui.peopleText = null;
            var titre = Chercher(m.transform, "Title");
            if (titre != null && titre.GetComponent<TMPro.TMP_Text>() is TMPro.TMP_Text tt) { tt.text = "BUY TICKET"; EditorUtility.SetDirty(tt); }
            var son = Son("Son_Impression", m.transform, new Vector3(0, 0.8f, -0.4f), SoundType.Bip);
            return true;
        }

        static readonly List<Vector3> _trajet = new List<Vector3>();

        static bool ProcheDuTrajet(Vector3 p, float distance)
        {
            foreach (var q in _trajet)
                if (new Vector2(p.x - q.x, p.z - q.z).magnitude < distance) return true;
            return false;
        }

        static GameObject CreerBlaster(Transform support, Material accent, Material orange)
        {
            var go = new GameObject("Blaster");
            go.transform.SetParent(support, false);
            var corps = Mat("Blaster_Corps", new Color(0.85f, 0.85f, 0.9f));
            // Le blaster pointe vers +Z
            Box("Corps", go.transform, new Vector3(0, 0.03f, 0.04f), new Vector3(0.05f, 0.07f, 0.22f), corps, false);
            var crosse = Box("Poignee", go.transform, new Vector3(0, -0.04f, -0.03f), new Vector3(0.04f, 0.11f, 0.05f), Mat("Metal_Sombre", Color.black), false);
            crosse.transform.localRotation = Quaternion.Euler(15, 0, 0);
            var canonVis = Box("Canon", go.transform, new Vector3(0, 0.04f, 0.18f), new Vector3(0.03f, 0.04f, 0.03f), accent, false, PrimitiveType.Cylinder);
            canonVis.transform.localRotation = Quaternion.Euler(90, 0, 0);
            Box("Ligne", go.transform, new Vector3(0, 0.068f, 0.04f), new Vector3(0.02f, 0.005f, 0.18f), orange, false);
            var bc = go.AddComponent<BoxCollider>();
            bc.center = new Vector3(0, 0.01f, 0.05f);
            bc.size = new Vector3(0.06f, 0.14f, 0.28f);
            var rb = go.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;
            var canon = Empty("Bout_Canon", go.transform, new Vector3(0, 0.04f, 0.23f));
            var attache = Empty("Point_Prise", go.transform, new Vector3(0, -0.04f, -0.03f));

            var grab = go.AddComponent<XRGrabInteractable>();
            grab.attachTransform = attache.transform;
            grab.movementType = XRBaseInteractable.MovementType.Instantaneous;
            grab.throwOnDetach = false;

            var lr = go.AddComponent<LineRenderer>();
            lr.positionCount = 2;
            lr.useWorldSpace = true;
            lr.startWidth = lr.endWidth = 0.02f;
            lr.sharedMaterial = Mat("Laser", new Color(0.3f, 1f, 1f), null, true);
            lr.shadowCastingMode = ShadowCastingMode.Off;

            var blaster = go.AddComponent<Blaster>();
            blaster.canon = canon.transform;
            blaster.laser = lr;
            blaster.support = support;
            blaster.sonTir = Son("Son_Tir", go.transform, new Vector3(0, 0.04f, 0.2f), SoundType.Laser, false, false, 0.8f, 20f);
            return go;
        }
    }
}
