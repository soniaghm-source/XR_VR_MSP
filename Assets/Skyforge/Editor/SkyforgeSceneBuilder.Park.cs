using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Splines;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;
using Unity.Mathematics;

namespace Skyforge.EditorTools
{
    // Theme-park hall decor and the karting ride (ride 2).
    public static partial class SkyforgeSceneBuilder
    {
        // ================================================================== HALL : THEME-PARK PLAZA AT DUSK
        /// <summary>Builds floors, facades, entrance portal, lamps, garlands... Returns the boarding teleport area.</summary>
        static TeleportationArea ConstruireDecorParc(Transform env)
        {
            Lumieres(new Color(0.32f, 0.28f, 0.4f));
            var lune = GameObject.Find("Soleil").GetComponent<Light>();
            lune.intensity = 0.45f; lune.color = new Color(0.75f, 0.8f, 1f);
            CielEtoile();

            var or = MatBrillant("Or", new Color(1f, 0.78f, 0.3f), 0.8f, 1f);
            var metalSombre = MatBrillant("Metal_Parc", new Color(0.12f, 0.12f, 0.15f), 0.6f, 0.8f);
            var ampouleOn = Mat("Ampoule_Marquise", new Color(1f, 0.9f, 0.6f), new Color(1f, 0.8f, 0.4f) * 3f);
            var ampouleOff = Mat("Ampoule_Eteinte", new Color(0.35f, 0.3f, 0.25f));

            // ---------- Floors: warm paving on the plaza, metal deck in the boarding bay
            var paves = MatTex("Sol_Paves", Paves(), new Vector2(8, 7.5f), Color.white, 0.35f);
            var solHall = Box("Sol_Hall", env, new Vector3(0, -0.05f, -7.5f), new Vector3(16, 0.1f, 15), paves);
            solHall.AddComponent<TeleportationArea>().interactionLayers = 1 << 31;
            var deck = MatTex("Sol_Deck", Damier("Damier_Deck", new Color(0.2f, 0.21f, 0.24f), new Color(0.16f, 0.17f, 0.2f)), new Vector2(8, 6), Color.white, 0.6f, 0.6f);
            var solEmb = Box("Sol_Embarquement", env, new Vector3(0, -0.05f, 6f), new Vector3(16, 0.1f, 12), deck);
            var tpEmb = solEmb.AddComponent<TeleportationArea>();
            tpEmb.interactionLayers = 1 << 31;
            tpEmb.enabled = false;
            // Central path inlay (gold stars) leading to the portal
            for (int i = 0; i < 6; i++)
                Box("Etoile_Sol", env, new Vector3(0, 0.003f, -13f + i * 2.1f), new Vector3(0.5f, 0.004f, 0.5f), or, false, PrimitiveType.Cylinder);

            // ---------- Shop facades on both sides of the plaza
            var couleurs = new[] { new Color(0.08f, 0.32f, 0.38f), new Color(0.42f, 0.09f, 0.16f), new Color(0.12f, 0.14f, 0.36f),
                                   new Color(0.36f, 0.2f, 0.42f), new Color(0.1f, 0.3f, 0.2f), new Color(0.45f, 0.25f, 0.08f) };
            string[] enseignes = { "SPACE SNACKS", "ASTRO GIFTS", "STAR CAFE", "ROBOT REPAIR", "COMET CANDY", "PHOTO LAB" };
            float[] hauteurs = { 5.5f, 7f, 6f };
            for (int side = 0; side < 2; side++)
                for (int k = 0; k < 3; k++)
                {
                    int idx = side * 3 + k;
                    Facade(env, side == 0 ? -1f : 1f, -12.5f + k * 5f, 5f, hauteurs[(k + side) % 3], couleurs[idx], enseignes[idx], or, ampouleOn, ampouleOff);
                }

            // ---------- Park entrance behind the spawn
            var entree = Empty("Entree_Parc", env, new Vector3(0, 0, -15.4f));
            Box("Mur", entree.transform, new Vector3(0, 3.5f, 0), new Vector3(16.8f, 7f, 0.8f), MatBrillant("Facade_Entree", new Color(0.14f, 0.1f, 0.3f), 0.3f, 0f));
            Box("Arche_Interieur", entree.transform, new Vector3(0, 2.2f, 0.41f), new Vector3(4.5f, 4.4f, 0.02f), Mat("Arche_Nuit", new Color(0.05f, 0.04f, 0.12f), new Color(0.08f, 0.05f, 0.2f)), false);
            Box("Arche_Cadre", entree.transform, new Vector3(0, 4.45f, 0.42f), new Vector3(4.9f, 0.2f, 0.06f), or, false);
            Box("Arche_G", entree.transform, new Vector3(-2.35f, 2.2f, 0.42f), new Vector3(0.2f, 4.4f, 0.06f), or, false);
            Box("Arche_D", entree.transform, new Vector3(2.35f, 2.2f, 0.42f), new Vector3(0.2f, 4.4f, 0.06f), or, false);
            // Welcome banner on a gantry just in front of the spawn point (the player starts at z = -13.5 looking at it)
            var banniere = Empty("Portique_Bienvenue", env, new Vector3(0, 0, -10.8f));
            foreach (float sx in new[] { -1f, 1f })
            {
                Box("Pilier", banniere.transform, new Vector3(sx * 4.3f, 2.6f, 0), new Vector3(0.3f, 2.6f, 0.3f), or, true, PrimitiveType.Cylinder);
                Box("Boule", banniere.transform, new Vector3(sx * 4.3f, 5.35f, 0), Vector3.one * 0.45f, or, false, PrimitiveType.Sphere);
            }
            Box("Fond", banniere.transform, new Vector3(0, 4.4f, 0.05f), new Vector3(8.2f, 1.6f, 0.1f), Mat("Noir_Laque", Color.black), false);
            Texte("Bienvenue", banniere.transform, "WELCOME TO\n<size=200>SKYFORGE PARK</size>", new Vector3(0, 4.4f, -0.02f), Quaternion.identity, new Vector2(8f, 1.5f), 110, new Color(1f, 0.85f, 0.45f));
            Marquise(banniere.transform, new Vector3(0, 4.4f, -0.04f), 8.3f, 1.7f, Quaternion.identity, ampouleOn, ampouleOff);

            // ---------- Boarding station facade with the gate portal
            var station = MatBrillant("Facade_Station", new Color(0.18f, 0.12f, 0.32f), 0.3f, 0f);
            Box("Cloison_Gauche", env, new Vector3(-4.6f, 1.75f, 0), new Vector3(6.8f, 3.5f, 0.3f), station);
            Box("Cloison_Droite", env, new Vector3(4.6f, 1.75f, 0), new Vector3(6.8f, 3.5f, 0.3f), station);
            Box("Corniche_G", env, new Vector3(-4.6f, 3.55f, -0.05f), new Vector3(6.9f, 0.15f, 0.45f), or, false);
            Box("Corniche_D", env, new Vector3(4.6f, 3.55f, -0.05f), new Vector3(6.9f, 0.15f, 0.45f), or, false);
            Box("Neon_Station_G", env, new Vector3(-4.6f, 3.3f, -0.17f), new Vector3(6.6f, 0.05f, 0.03f), Mat("Neon_Rose", new Color(1f, 0.3f, 0.7f), new Color(1f, 0.2f, 0.6f) * 3f), false);
            Box("Neon_Station_D", env, new Vector3(4.6f, 3.3f, -0.17f), new Vector3(6.6f, 0.05f, 0.03f), Mat("Neon_Rose", Color.magenta), false);
            foreach (float sx in new[] { -1f, 1f })
            {
                var tour = Empty("Tour_Portail", env, new Vector3(sx * 1.75f, 0, 0));
                Box("Fut", tour.transform, new Vector3(0, 2.8f, 0), new Vector3(0.6f, 2.8f, 0.6f), station, true, PrimitiveType.Cylinder);
                for (int r = 0; r < 4; r++)
                    Box("Anneau", tour.transform, new Vector3(0, 0.6f + r * 1.3f, 0), new Vector3(0.68f, 0.05f, 0.68f), or, false, PrimitiveType.Cylinder);
                Box("Dome", tour.transform, new Vector3(0, 5.7f, 0), new Vector3(0.75f, 0.75f, 0.75f), or, false, PrimitiveType.Sphere);
                Box("Pointe", tour.transform, new Vector3(0, 6.3f, 0), new Vector3(0.12f, 0.5f, 0.12f), Mat("Neon_Cyan", Color.cyan, new Color(0.2f, 0.9f, 1f) * 3f), false, PrimitiveType.Cylinder);
                // Flag
                Box("Mat_Drapeau", tour.transform, new Vector3(0, 7.1f, 0), new Vector3(0.03f, 0.6f, 0.03f), or, false, PrimitiveType.Cylinder);
                Box("Drapeau", tour.transform, new Vector3(sx * 0.35f, 7.45f, 0), new Vector3(0.65f, 0.4f, 0.02f), Mat("Drapeau_Orange", new Color(1f, 0.5f, 0.1f), new Color(0.5f, 0.2f, 0.02f)), false);
            }
            Box("Arche_Portail", env, new Vector3(0, 5.0f, -0.05f), new Vector3(3.9f, 0.25f, 0.5f), or, false);
            Box("Fond_Enseigne", env, new Vector3(0, 4.55f, -0.25f), new Vector3(4.4f, 1.25f, 0.1f), Mat("Noir_Laque", new Color(0.03f, 0.03f, 0.03f)), false);
            Marquise(env, new Vector3(0, 4.55f, -0.31f), 4.5f, 1.35f, Quaternion.identity, ampouleOn, ampouleOff);

            // ---------- Queue lane with brass railings and an overhead sign
            void Rampe(float x, float z0, float z1)
            {
                for (float z = z0; z <= z1 + 0.01f; z += 1.2f)
                    Box("Poteau", env, new Vector3(x, 0.5f, z), new Vector3(0.07f, 0.5f, 0.07f), or, false, PrimitiveType.Cylinder);
                Box("Main_Courante", env, new Vector3(x, 0.95f, (z0 + z1) / 2), new Vector3(0.05f, 0.05f, z1 - z0), or, true);
                Box("Lisse", env, new Vector3(x, 0.55f, (z0 + z1) / 2), new Vector3(0.03f, 0.03f, z1 - z0), metalSombre, false);
            }
            Rampe(1.45f, -6f, -0.6f);
            Rampe(-2.05f, -2.4f, -1.0f);
            var portique = Empty("Panneau_File", env, new Vector3(-0.3f, 0, -6.3f));
            Box("Poteau_G", portique.transform, new Vector3(-1.75f, 1.35f, 0), new Vector3(0.08f, 1.35f, 0.08f), or, true, PrimitiveType.Cylinder);
            Box("Poteau_D", portique.transform, new Vector3(1.75f, 1.35f, 0), new Vector3(0.08f, 1.35f, 0.08f), or, true, PrimitiveType.Cylinder);
            Box("Panneau", portique.transform, new Vector3(0, 2.75f, 0), new Vector3(3.7f, 0.45f, 0.06f), Mat("Noir_Laque", Color.black), false);
            Texte("Texte", portique.transform, "QUEUE   •   WAIT TIME: 5 MIN", new Vector3(0, 2.75f, -0.04f), Quaternion.identity, new Vector2(3.6f, 0.4f), 150, new Color(1f, 0.85f, 0.4f));

            // ---------- Lamp posts
            var globe = Mat("Globe_Lampadaire", new Color(1f, 0.9f, 0.7f), new Color(1f, 0.8f, 0.5f) * 2.5f);
            foreach (var p in new[] { new Vector3(-6.3f, 0, -13f), new Vector3(6.3f, 0, -13f), new Vector3(-6.3f, 0, -8f), new Vector3(6.3f, 0, -8f), new Vector3(-6.3f, 0, -3f), new Vector3(6.3f, 0, -3f) })
            {
                var lp = Empty("Lampadaire", env, p);
                Box("Socle", lp.transform, new Vector3(0, 0.2f, 0), new Vector3(0.35f, 0.2f, 0.35f), metalSombre, true, PrimitiveType.Cylinder);
                Box("Mat", lp.transform, new Vector3(0, 1.8f, 0), new Vector3(0.1f, 1.6f, 0.1f), metalSombre, true, PrimitiveType.Cylinder);
                Box("Couronne", lp.transform, new Vector3(0, 3.35f, 0), new Vector3(0.4f, 0.05f, 0.4f), or, false, PrimitiveType.Cylinder);
                Box("Globe", lp.transform, new Vector3(0, 3.6f, 0), Vector3.one * 0.42f, globe, false, PrimitiveType.Sphere);
                Box("Chapeau", lp.transform, new Vector3(0, 3.85f, 0), new Vector3(0.3f, 0.08f, 0.3f), or, false, PrimitiveType.Sphere);
                var l = Empty("Lumiere", lp.transform, new Vector3(0, 3.5f, 0)).AddComponent<Light>();
                l.type = LightType.Point; l.range = 7f; l.intensity = 2.6f; l.color = new Color(1f, 0.82f, 0.55f);
            }

            // ---------- Festoon light garlands across the plaza
            Color[] guirlande = { new Color(1f, 0.3f, 0.3f), new Color(1f, 0.85f, 0.2f), new Color(0.3f, 0.8f, 1f), new Color(0.5f, 1f, 0.4f), new Color(1f, 0.5f, 0.9f) };
            var matsG = new Material[guirlande.Length];
            for (int c = 0; c < guirlande.Length; c++) matsG[c] = Mat("Guirlande_" + c, guirlande[c], guirlande[c] * 2.5f);
            foreach (float z in new[] { -8.6f, -5.8f, -3f })
            {
                int n = 26;
                for (int i = 0; i <= n; i++)
                {
                    float u = i / (float)n;
                    float x = Mathf.Lerp(-7.6f, 7.6f, u);
                    float y = 4.9f - Mathf.Sin(u * Mathf.PI) * 0.9f;
                    Box("Ampoule", env, new Vector3(x, y, z), Vector3.one * 0.11f, matsG[i % matsG.Length], false, PrimitiveType.Sphere);
                }
            }

            // ---------- Alien planters
            var pot = MatBrillant("Pot_Planteur", new Color(0.25f, 0.2f, 0.35f), 0.4f, 0.2f);
            var feuille = Mat("Plante_Alien", new Color(0.1f, 0.6f, 0.5f), new Color(0.05f, 0.3f, 0.25f));
            var bourgeon = Mat("Plante_Bourgeon", new Color(1f, 0.4f, 0.8f), new Color(1f, 0.3f, 0.7f) * 2f);
            foreach (var p in new[] { new Vector3(-5.6f, 0, -10.6f), new Vector3(5.6f, 0, -10.6f), new Vector3(-5.6f, 0, -6.2f), new Vector3(5.8f, 0, -1.4f) })
            {
                var pl = Empty("Jardiniere", env, p);
                Box("Pot", pl.transform, new Vector3(0, 0.3f, 0), new Vector3(1.1f, 0.3f, 1.1f), pot, true, PrimitiveType.Cylinder);
                Box("Rebord", pl.transform, new Vector3(0, 0.6f, 0), new Vector3(1.15f, 0.03f, 1.15f), or, false, PrimitiveType.Cylinder);
                for (int k = 0; k < 5; k++)
                {
                    float a = k * 72f * Mathf.Deg2Rad;
                    var tige = Box("Tige", pl.transform, new Vector3(Mathf.Cos(a) * 0.25f, 1.05f, Mathf.Sin(a) * 0.25f), new Vector3(0.12f, 0.45f + 0.1f * k % 3, 0.12f), feuille, false, PrimitiveType.Sphere);
                    tige.transform.localRotation = Quaternion.Euler(Mathf.Sin(a) * 20f, 0, -Mathf.Cos(a) * 20f);
                    Box("Bourgeon", pl.transform, new Vector3(Mathf.Cos(a) * 0.4f, 1.45f + 0.05f * k, Mathf.Sin(a) * 0.4f), Vector3.one * 0.12f, bourgeon, false, PrimitiveType.Sphere);
                }
            }

            // ---------- Fountain ring around the rocket sculpture
            var fontaine = Empty("Fontaine", env, new Vector3(3.2f, 0, -4f));
            Box("Bassin", fontaine.transform, new Vector3(0, 0.2f, 0), new Vector3(2.4f, 0.2f, 2.4f), MatBrillant("Pierre_Claire", new Color(0.55f, 0.5f, 0.6f), 0.3f, 0f), true, PrimitiveType.Cylinder);
            Box("Eau", fontaine.transform, new Vector3(0, 0.41f, 0), new Vector3(2.2f, 0.01f, 2.2f), Mat("Eau_Lumineuse", new Color(0.2f, 0.6f, 1f), new Color(0.1f, 0.4f, 0.9f) * 1.5f), false, PrimitiveType.Cylinder);

            // ---------- Boarding bay: hangar walls with hazard stripes and a big launch door
            var hangar = MatBrillant("Hangar_Metal", new Color(0.2f, 0.21f, 0.25f), 0.5f, 0.7f);
            var hazard = MatTex("Hazard", Rayures(), new Vector2(12, 1), Color.white, 0.4f);
            foreach (float sx in new[] { -1f, 1f })
            {
                Box("Hangar_Mur", env, new Vector3(sx * 8.2f, 3f, 6f), new Vector3(0.4f, 6f, 12f), hangar);
                Box("Hangar_Bande", env, new Vector3(sx * 7.99f, 0.35f, 6f), new Vector3(0.02f, 0.5f, 12f), hazard, false);
                for (int k = 0; k < 4; k++)
                    Box("Hangar_Pilier", env, new Vector3(sx * 7.9f, 3f, 1.5f + k * 3f), new Vector3(0.25f, 6f, 0.35f), metalSombre, false);
            }
            Box("Porte_Lancement", env, new Vector3(0, 3f, 12.2f), new Vector3(16.8f, 6f, 0.4f), hangar);
            for (int k = 0; k < 9; k++)
                Box("Nervure", env, new Vector3(-6.4f + k * 1.6f, 3f, 11.98f), new Vector3(0.12f, 5.6f, 0.06f), metalSombre, false);
            Box("Porte_Bande", env, new Vector3(0, 0.35f, 11.97f), new Vector3(16f, 0.5f, 0.02f), hazard, false);
            Texte("Baie", env, "LAUNCH BAY 1", new Vector3(0, 4.8f, 11.95f), Quaternion.identity, new Vector2(6f, 0.8f), 300, new Color(1f, 0.6f, 0.2f));
            foreach (float sx in new[] { -1f, 1f })
            {
                var gyro = Empty("Gyrophare", env, new Vector3(sx * 4f, 5.9f, 11.9f));
                Box("Lampe", gyro.transform, Vector3.zero, new Vector3(0.3f, 0.25f, 0.3f), Mat("Gyro_Orange", new Color(1f, 0.5f, 0.1f), new Color(1f, 0.45f, 0.05f) * 3f), false, PrimitiveType.Sphere);
                var lg = Empty("Lumiere", gyro.transform, new Vector3(0, -0.4f, -0.4f)).AddComponent<Light>();
                lg.type = LightType.Point; lg.range = 8f; lg.intensity = 2f; lg.color = new Color(1f, 0.55f, 0.2f);
            }
            return tpEmb;
        }

        /// <summary>One shop facade on the side of the plaza (side = -1 left, +1 right).</summary>
        static void Facade(Transform env, float side, float z, float largeur, float hauteur, Color couleur, string enseigne, Material or, Material on, Material off)
        {
            var f = Empty("Facade_" + enseigne.Replace(' ', '_'), env, new Vector3(side * 8.4f, 0, z), Quaternion.Euler(0, side < 0 ? 90f : -90f, 0));
            // Local frame: +Z points to the plaza, the shop front is at local z = +0.6
            var mur = MatBrillant("Facade_" + enseigne.Replace(' ', '_'), couleur, 0.35f, 0f);
            Box("Bloc", f.transform, new Vector3(0, hauteur / 2, 0), new Vector3(largeur, hauteur, 1.2f), mur);
            Box("Corniche", f.transform, new Vector3(0, hauteur, 0.1f), new Vector3(largeur + 0.1f, 0.25f, 1.4f), or, false);
            Box("Pilastre_G", f.transform, new Vector3(-largeur / 2 + 0.15f, hauteur / 2, 0.62f), new Vector3(0.3f, hauteur, 0.06f), Mat("Pilastre_Clair", Color.Lerp(couleur, Color.white, 0.35f)), false);
            Box("Pilastre_D", f.transform, new Vector3(largeur / 2 - 0.15f, hauteur / 2, 0.62f), new Vector3(0.3f, hauteur, 0.06f), Mat("Pilastre_Clair", Color.white), false);
            // Lit shop window and door
            var vitrine = Mat("Vitrine_Chaude", new Color(0.9f, 0.7f, 0.4f), new Color(0.9f, 0.55f, 0.25f) * 1.2f);
            Box("Vitrine", f.transform, new Vector3(-0.7f, 1.4f, 0.61f), new Vector3(2.2f, 1.8f, 0.02f), vitrine, false);
            Box("Porte", f.transform, new Vector3(1.3f, 1.15f, 0.61f), new Vector3(1f, 2.3f, 0.02f), Mat("Porte_Sombre", new Color(0.08f, 0.06f, 0.06f)), false);
            Box("Cadre_Vitrine", f.transform, new Vector3(-0.7f, 2.35f, 0.63f), new Vector3(2.3f, 0.08f, 0.04f), or, false);
            // Striped awning
            var auvent = Empty("Auvent", f.transform, new Vector3(-0.2f, 2.75f, 0.95f), Quaternion.Euler(25f, 0, 0));
            var c1 = Mat("Auvent_Blanc", new Color(0.95f, 0.92f, 0.85f));
            var c2 = MatBrillant("Auvent_" + enseigne.Replace(' ', '_'), Color.Lerp(couleur, Color.white, 0.15f), 0.2f, 0f);
            for (int i = 0; i < 8; i++)
                Box("Bande", auvent.transform, new Vector3(-1.6f + i * 0.4f + 0.2f, 0, 0), new Vector3(0.4f, 0.04f, 0.8f), i % 2 == 0 ? c1 : c2, false);
            // Sign with bulbs
            Box("Enseigne_Fond", f.transform, new Vector3(0, 3.65f, 0.65f), new Vector3(3.6f, 0.7f, 0.08f), Mat("Noir_Laque", Color.black), false);
            Texte("Enseigne", f.transform, enseigne, new Vector3(0, 3.65f, 0.7f), Quaternion.Euler(0, 180, 0), new Vector2(3.4f, 0.6f), 220, new Color(1f, 0.85f, 0.45f));
            Marquise(f.transform, new Vector3(0, 3.65f, 0.7f), 3.7f, 0.8f, Quaternion.Euler(0, 180, 0), on, off);
            // Upper windows
            for (int i = 0; i < 3 && hauteur > 5f; i++)
                Box("Fenetre", f.transform, new Vector3(-1.4f + i * 1.4f, hauteur - 1.1f, 0.61f), new Vector3(0.7f, 0.9f, 0.02f), i == 1 ? vitrine : Mat("Fenetre_Nuit", new Color(0.1f, 0.12f, 0.25f), new Color(0.05f, 0.08f, 0.2f)), false);
        }

        /// <summary>Rectangle of chasing light bulbs around a sign.</summary>
        static void Marquise(Transform parent, Vector3 centre, float l, float h, Quaternion rot, Material on, Material off)
        {
            var m = Empty("Marquise_Ampoules", parent, centre, rot);
            var liste = new List<Renderer>();
            int nx = Mathf.Max(4, Mathf.RoundToInt(l / 0.22f)), ny = Mathf.Max(2, Mathf.RoundToInt(h / 0.22f));
            for (int i = 0; i <= nx; i++)
                foreach (float y in new[] { -h / 2, h / 2 })
                    liste.Add(Box("Ampoule", m.transform, new Vector3(-l / 2 + l * i / nx, y, 0), Vector3.one * 0.07f, on, false, PrimitiveType.Sphere).GetComponent<Renderer>());
            for (int j = 1; j < ny; j++)
                foreach (float x in new[] { -l / 2, l / 2 })
                    liste.Add(Box("Ampoule", m.transform, new Vector3(x, -h / 2 + h * j / ny, 0), Vector3.one * 0.07f, on, false, PrimitiveType.Sphere).GetComponent<Renderer>());
            var cl = m.AddComponent<ChaseLights>();
            cl.ampoules = liste.ToArray();
            cl.allume = on; cl.eteint = off;
        }

        static Texture2D Paves()
        {
            const int N = 512;
            var px = new Color32[N * N];
            var rng = new System.Random(5);
            Color[] tons = { new Color(0.42f, 0.36f, 0.33f), new Color(0.5f, 0.42f, 0.36f), new Color(0.36f, 0.32f, 0.32f), new Color(0.46f, 0.4f, 0.38f) };
            int bw = 128, bh = 64;
            var couleurBrique = new Dictionary<(int, int), Color>();
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    int row = y / bh;
                    int xs = (x + (row % 2) * bw / 2) % N;
                    int col = xs / bw;
                    bool joint = y % bh < 4 || xs % bw < 4;
                    if (!couleurBrique.TryGetValue((row, col), out var c)) { c = tons[rng.Next(tons.Length)]; couleurBrique[(row, col)] = c; }
                    float bruit = (float)rng.NextDouble() * 0.04f;
                    px[y * N + x] = joint ? new Color(0.15f, 0.13f, 0.13f) : new Color(c.r + bruit, c.g + bruit, c.b + bruit);
                }
            return SauverTexture("Paves_Parc", px, N);
        }

        static Texture2D Rayures()
        {
            const int N = 128;
            var px = new Color32[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                    px[y * N + x] = ((x + y) / 32) % 2 == 0 ? new Color(1f, 0.75f, 0.05f) : new Color(0.08f, 0.08f, 0.08f);
            return SauverTexture("Rayures_Danger", px, N);
        }

        /// <summary>
        /// Secret track: starts where the normal ride ends, goes through the planet and turns into a
        /// roller coaster (climbs, drops, tight turns) with more targets and robots.
        /// </summary>
        static void ConstruireNiveauSecret(SplineContainer principal, RideController ride, GameObject prefabRoche)
        {
            Vector3 fin = principal.EvaluatePosition(1f);
            Vector3 f = ((Vector3)principal.EvaluateTangent(1f)); f.y = 0; f.Normalize();
            Vector3 r = Vector3.Cross(Vector3.up, f).normalized, u = Vector3.up;
            Vector3 P(float av, float haut, float cote) => fin + f * av + u * haut + r * cote;

            var go = new GameObject("Trajet_Secret");
            var c = go.AddComponent<SplineContainer>();
            var s = c.Spline; s.Clear();
            var pts = new[] { P(0, 0, 0), P(22, 4, 0), P(40, 5, 0), P(58, 14, -6), P(74, 20, 4), P(86, 8, 18), P(84, 2, 38),
                              P(70, 12, 52), P(48, 22, 56), P(26, 9, 48), P(14, 16, 30), P(-4, 6, 22), P(-22, 2, 8) };
            foreach (var p in pts) s.Add(new BezierKnot((float3)p), TangentMode.AutoSmooth);

            // Clear the asteroids that would sit on the secret track
            var echantillons = new List<Vector3>();
            for (int i = 0; i <= 150; i++) echantillons.Add(c.EvaluatePosition(i / 150f));
            var env = GameObject.Find("Environnement_Espace");
            if (env != null)
            {
                var aSupprimer = new List<GameObject>();
                foreach (Transform a in env.transform)
                    if (a.name.StartsWith("Asteroide_"))
                        foreach (var e in echantillons) if (Vector3.Distance(a.position, e) < 9f) { aSupprimer.Add(a.gameObject); break; }
                foreach (var g in aSupprimer) Object.DestroyImmediate(g);
            }

            // Glowing rails with ties (the rails "go on" after the planet)
            var rails = new GameObject("Rails_Secret").transform;
            var matRail = Mat("Rail_Secret", new Color(1f, 0.3f, 0.8f), new Color(1f, 0.2f, 0.7f) * 2.5f);
            var matTraverse = Mat("Traverse_Secret", new Color(0.15f, 0.15f, 0.2f));
            const int N = 260;
            for (int i = 0; i < N; i++)
            {
                Vector3 a = c.EvaluatePosition(i / (float)N), b = c.EvaluatePosition((i + 1) / (float)N);
                Vector3 up = c.EvaluateUpVector(i / (float)N);
                var seg = Empty("Seg", rails, (a + b) / 2 - up * 0.35f, Quaternion.LookRotation(b - a, up));
                float l = Vector3.Distance(a, b) + 0.05f;
                Box("Rail_G", seg.transform, new Vector3(-0.7f, 0, 0), new Vector3(0.08f, 0.08f, l), matRail, false);
                Box("Rail_D", seg.transform, new Vector3(0.7f, 0, 0), new Vector3(0.08f, 0.08f, l), matRail, false);
                if (i % 2 == 0) Box("Traverse", seg.transform, new Vector3(0, -0.06f, 0), new Vector3(1.7f, 0.05f, 0.18f), matTraverse, false);
            }

            rails.gameObject.SetActive(false); // appear only when the planet is destroyed
            ride.railsSecret = rails.gameObject;

            // Targets and robots, hidden until the level is unlocked
            var groupe = new GameObject("Niveau_Secret");
            var rouge = Mat("Cible_Secret", new Color(0.7f, 0.2f, 1f), new Color(0.6f, 0.1f, 1f) * 2.5f);
            for (int i = 0; i < 22; i++)
            {
                float t = 0.06f + i * 0.04f;
                Vector3 p = c.EvaluatePosition(t);
                Vector3 tg = ((Vector3)c.EvaluateTangent(t)).normalized;
                Vector3 cote = Vector3.Cross(Vector3.up, tg).normalized;
                p += tg * 9f + cote * ((i % 2 == 0 ? 1 : -1) * (4f + (i % 3) * 2f)) + Vector3.up * (1f + (i % 4) * 1.2f);
                var cible = Empty("Drone_Secret_" + (i + 1), groupe.transform, p);
                Box("Corps", cible.transform, Vector3.zero, Vector3.one * 1.1f, rouge, true, PrimitiveType.Sphere);
                Box("Anneau", cible.transform, Vector3.zero, new Vector3(1.9f, 0.08f, 1.9f), Mat("Metal_Clair", Color.gray), false, PrimitiveType.Cylinder);
                cible.AddComponent<Target>().points = i % 3 == 2 ? 300 : 150;
            }
            // No robots here: small planets to shoot instead (with rings), and big planets all around
            Color[] couleursP = { new Color(1f, 0.5f, 0.2f), new Color(0.3f, 0.7f, 1f), new Color(0.5f, 1f, 0.5f), new Color(1f, 0.4f, 0.8f), new Color(1f, 0.9f, 0.3f), new Color(0.6f, 0.4f, 1f) };
            for (int i = 0; i < 12; i++)
            {
                float t = 0.08f + i * 0.075f;
                Vector3 p = c.EvaluatePosition(t);
                Vector3 tg = ((Vector3)c.EvaluateTangent(t)).normalized;
                Vector3 cote = Vector3.Cross(Vector3.up, tg).normalized * (i % 2 == 0 ? -1f : 1f);
                var col = couleursP[i % couleursP.Length];
                var pl = Empty("Planete_Cible_" + (i + 1), groupe.transform, p + cote * (7f + (i % 3) * 2f) + tg * 14f + Vector3.up * (2f + (i % 3) * 1.5f));
                Box("Surface", pl.transform, Vector3.zero, Vector3.one * 2.4f, Mat("Mini_Planete_" + (i % couleursP.Length), col, col * 0.6f), true, PrimitiveType.Sphere);
                var an = Box("Anneau", pl.transform, Vector3.zero, new Vector3(4f, 0.05f, 4f), Mat("Anneau_Planete", Color.white), false, PrimitiveType.Cylinder);
                an.transform.localRotation = Quaternion.Euler(20 + i * 7, 0, 15);
                pl.AddComponent<Target>().points = 400;
            }
            var rngP = new System.Random(7);
            for (int i = 0; i < 9; i++)
            {
                float t = i / 9f;
                Vector3 p = c.EvaluatePosition(t);
                Vector3 tg = ((Vector3)c.EvaluateTangent(t)).normalized;
                Vector3 cote = Vector3.Cross(Vector3.up, tg).normalized * (i % 2 == 0 ? 1f : -1f);
                var col = couleursP[(i + 2) % couleursP.Length];
                float taille = 14f + (float)rngP.NextDouble() * 22f;
                var big = Box("Planete_Decor_" + i, groupe.transform, p + cote * (45f + (float)rngP.NextDouble() * 30f) + Vector3.up * ((float)rngP.NextDouble() * 40f - 10f), Vector3.one * taille, Mat("Planete_Decor_" + (i % couleursP.Length), col, col * 0.35f), false, PrimitiveType.Sphere);
                if (i % 3 == 0)
                {
                    var an = Box("Anneau", big.transform, Vector3.zero, new Vector3(1.8f, 0.01f, 1.8f), Mat("Anneau", new Color(0.8f, 0.7f, 0.5f)), false, PrimitiveType.Cylinder);
                    an.transform.localRotation = Quaternion.Euler(25, 0, 10);
                }
            }
            groupe.SetActive(false);

            ride.trajetSecret = c;
            ride.dureeSecret = 45f;
            ride.niveauSecret = groupe;
        }

        /// <summary>High-score board (best score ride 1, best time ride 2).</summary>
        static void ConstruireTableauScores(Vector3 pos, Quaternion rot)
        {
            var or = MatBrillant("Or", new Color(1f, 0.78f, 0.3f), 0.8f, 1f);
            var a = Empty("Tableau_Scores", null, pos, rot);
            foreach (float sx in new[] { -1f, 1f })
                Box("Pied", a.transform, new Vector3(sx * 1.1f, 1.3f, 0.05f), new Vector3(0.08f, 1.3f, 0.08f), or, true, PrimitiveType.Cylinder);
            Box("Cadre", a.transform, new Vector3(0, 1.75f, 0.03f), new Vector3(2.3f, 1.6f, 0.06f), or, true);
            Box("Fond", a.transform, new Vector3(0, 1.75f, 0f), new Vector3(2.16f, 1.46f, 0.02f), Mat("Tableau_Fond", new Color(0.02f, 0.05f, 0.08f), new Color(0.01f, 0.04f, 0.06f)), false);
            Marquise(a.transform, new Vector3(0, 1.75f, -0.03f), 2.3f, 1.6f, Quaternion.identity, Mat("Ampoule_Marquise", Color.white), Mat("Ampoule_Eteinte", Color.gray));
            Texte("Titre", a.transform, "HIGH SCORES", new Vector3(0, 2.33f, -0.02f), Quaternion.identity, new Vector2(2f, 0.25f), 160, new Color(1f, 0.82f, 0.35f));
            Texte("Label_1", a.transform, "RIDE 1 - BEST SCORE", new Vector3(0, 2.05f, -0.02f), Quaternion.identity, new Vector2(2f, 0.12f), 60, new Color(0.3f, 0.9f, 1f));
            var t1 = Texte("Valeur_1", a.transform, "", new Vector3(0, 1.8f, -0.02f), Quaternion.identity, new Vector2(2f, 0.3f), 95, Color.white);
            Texte("Label_2", a.transform, "RIDE 2 - BEST TIME", new Vector3(0, 1.45f, -0.02f), Quaternion.identity, new Vector2(2f, 0.12f), 60, new Color(1f, 0.6f, 0.25f));
            var t2 = Texte("Valeur_2", a.transform, "", new Vector3(0, 1.22f, -0.02f), Quaternion.identity, new Vector2(2f, 0.2f), 95, Color.white);
            var hs = a.AddComponent<HighScores>();
            hs.texteManege1 = t1; hs.texteManege2 = t2;
        }

        /// <summary>Poster on a stand: a short "how to play" for each ride.</summary>
        static void ConstruireAfficheModeEmploi(Vector3 pos, Quaternion rot)
        {
            var or = MatBrillant("Or", new Color(1f, 0.78f, 0.3f), 0.8f, 1f);
            var a = Empty("Affiche_Mode_Emploi", null, pos, rot);
            foreach (float sx in new[] { -1f, 1f })
                Box("Pied", a.transform, new Vector3(sx * 1.3f, 1.25f, 0.05f), new Vector3(0.08f, 1.25f, 0.08f), or, true, PrimitiveType.Cylinder);
            Box("Cadre", a.transform, new Vector3(0, 1.65f, 0.03f), new Vector3(2.7f, 1.95f, 0.06f), or, true);
            Box("Fond", a.transform, new Vector3(0, 1.65f, 0f), new Vector3(2.56f, 1.81f, 0.02f), Mat("Affiche_Fond", new Color(0.07f, 0.06f, 0.16f), new Color(0.03f, 0.02f, 0.08f)), false);
            var lum = Empty("Lumiere", a.transform, new Vector3(0, 2.9f, -0.8f)).AddComponent<Light>();
            lum.type = LightType.Spot; lum.spotAngle = 70; lum.range = 4f; lum.intensity = 3f; lum.color = new Color(1f, 0.9f, 0.75f);
            lum.transform.LookAt(a.transform.TransformPoint(new Vector3(0, 1.65f, 0)));

            Texte("Titre", a.transform, "HOW TO PLAY", new Vector3(0, 2.38f, -0.02f), Quaternion.identity, new Vector2(2.4f, 0.22f), 150, new Color(1f, 0.82f, 0.35f));
            string[] titres = { "RIDE 1\nMISSION ASTER", "PHOTO ROOM", "RIDE 2\nGRAND PRIX" };
            string[] corps = {
                "1. Buy a ticket at the machine.\n2. Scan it at the gate.\n3. Press BOARD.\n4. Grab the blasters (side button).\n5. Trigger = shoot targets and robots.\n6. Shoot the moon rocks to send them back!\n7. Final planet: shoot it fast!",
                "1. Grab your photo at the kiosk.\n2. Find the glowing seat.\n3. Sit on it to launch... ride 2!",
                "1. Look to your right: the robot is your rival.\n2. Grab the wheel with BOTH hands (side buttons).\n3. Turn it like a real wheel.\n4. Trigger = accelerate.\n5. Beat the robot to the finish line!" };
            Color[] couleurs = { new Color(0.3f, 0.9f, 1f), new Color(1f, 0.55f, 0.85f), new Color(1f, 0.6f, 0.25f) };
            for (int i = 0; i < 3; i++)
            {
                float x = -0.84f + i * 0.84f;
                if (i > 0) Box("Separateur", a.transform, new Vector3(x - 0.42f, 1.5f, -0.012f), new Vector3(0.01f, 1.3f, 0.005f), or, false);
                Texte("Titre_" + i, a.transform, titres[i], new Vector3(x, 2.05f, -0.02f), Quaternion.identity, new Vector2(0.78f, 0.25f), 55, couleurs[i]);
                var t = Texte("Corps_" + i, a.transform, corps[i], new Vector3(x, 1.3f, -0.02f), Quaternion.identity, new Vector2(0.76f, 1.15f), 36, Color.white);
                t.alignment = TextAnchor.UpperLeft;
                t.lineSpacing = 1.15f;
            }
        }

        // ================================================================== SCENE 4 : RIDE 2 = KARTING
        static void ConstruireKarting()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Lumieres(new Color(0.35f, 0.33f, 0.45f));
            GameObject.Find("Soleil").GetComponent<Light>().intensity = 0.9f;
            CielEtoile();

            // ---------- Track (closed spline, ~300 m)
            var pisteGo = new GameObject("Piste_Karting");
            var container = pisteGo.AddComponent<SplineContainer>();
            var spline = container.Spline;
            spline.Clear();
            // One long, mostly straight track (no loop) with small left/right bends
            var pts = new[] { new float3(0, 0, 0), new float3(0, 0, 60), new float3(7, 0, 130), new float3(-5, 0, 200), new float3(6, 0, 270),
                              new float3(-7, 0, 340), new float3(4, 0, 410), new float3(-6, 0, 480), new float3(3, 0, 550), new float3(0, 0, 620), new float3(0, 0, 680) };
            foreach (var p in pts) spline.Add(new BezierKnot(p), TangentMode.AutoSmooth);
            spline.Closed = false;

            var asphalte = MatBrillant("Asphalte", new Color(0.09f, 0.09f, 0.11f), 0.45f, 0f);
            var vibreurR = Mat("Vibreur_Rouge", new Color(0.9f, 0.15f, 0.15f), new Color(0.3f, 0.02f, 0.02f));
            var vibreurB = Mat("Vibreur_Blanc", new Color(0.95f, 0.95f, 0.95f));
            var neonC = Mat("Neon_Cyan", Color.cyan, new Color(0.2f, 0.9f, 1f) * 3f);
            var neonM = Mat("Neon_Rose", Color.magenta, new Color(1f, 0.2f, 0.6f) * 3f);
            const int N = 340;
            var segs = new GameObject("Revetement").transform;
            for (int i = 0; i < N; i++)
            {
                Vector3 a = container.EvaluatePosition(i / (float)N), b = container.EvaluatePosition((i + 1) / (float)N);
                var seg = Empty("Seg_" + i, segs, (a + b) / 2, Quaternion.LookRotation(b - a));
                float l = Vector3.Distance(a, b) + 0.12f;
                Box("Route", seg.transform, new Vector3(0, -0.15f, 0), new Vector3(7.4f, 0.3f, l), asphalte, false);
                Box("Vibreur_G", seg.transform, new Vector3(-3.9f, 0.01f, 0), new Vector3(0.5f, 0.05f, l), i % 2 == 0 ? vibreurR : vibreurB, false);
                Box("Vibreur_D", seg.transform, new Vector3(3.9f, 0.01f, 0), new Vector3(0.5f, 0.05f, l), i % 2 == 0 ? vibreurB : vibreurR, false);
                Box("Neon_G", seg.transform, new Vector3(-4.2f, -0.2f, 0), new Vector3(0.06f, 0.06f, l), neonC, false);
                Box("Neon_D", seg.transform, new Vector3(4.2f, -0.2f, 0), new Vector3(0.06f, 0.06f, l), neonM, false);
                if (i % 4 == 0) Box("Ligne_Centre", seg.transform, new Vector3(0, 0.005f, 0), new Vector3(0.12f, 0.01f, l * 0.6f), vibreurB, false);
            }

            // ---------- Start / finish line + light gantry
            Vector3 p0 = container.EvaluatePosition(0f);
            Vector3 t0 = ((Vector3)container.EvaluateTangent(0f)).normalized;
            var ligne = Box("Ligne_Arrivee", null, p0 + t0 * 1.2f + Vector3.up * 0.012f, new Vector3(7.4f, 0.01f, 1f),
                MatTex("Damier_Course", Damier("Damier_NB", Color.white, Color.black), new Vector2(7, 1), Color.white), false);
            ligne.transform.rotation = Quaternion.LookRotation(t0);
            var portique = Empty("Portique_Depart", null, p0 + t0 * 7f, Quaternion.LookRotation(t0));
            var metal = MatBrillant("Metal_Parc", new Color(0.12f, 0.12f, 0.15f), 0.6f, 0.8f);
            Box("Pilier_G", portique.transform, new Vector3(-4.6f, 2.3f, 0), new Vector3(0.35f, 4.6f, 0.35f), metal, false);
            Box("Pilier_D", portique.transform, new Vector3(4.6f, 2.3f, 0), new Vector3(0.35f, 4.6f, 0.35f), metal, false);
            Box("Poutre", portique.transform, new Vector3(0, 4.6f, 0), new Vector3(9.6f, 0.9f, 0.4f), metal, false);
            var eteint = Mat("Feu_Eteint", new Color(0.15f, 0.15f, 0.15f));
            var rouge = Mat("Feu_Rouge", Color.red, new Color(1f, 0.05f, 0.05f) * 4f);
            var vert = Mat("Feu_Vert", Color.green, new Color(0.1f, 1f, 0.2f) * 4f);
            var feux = new Renderer[3];
            for (int i = 0; i < 3; i++)
                feux[i] = Box("Feu_" + i, portique.transform, new Vector3(-0.8f + i * 0.8f, 4.6f, -0.25f), Vector3.one * 0.5f, eteint, false, PrimitiveType.Sphere).GetComponent<Renderer>();
            var panneau = Texte("Panneau_Depart", portique.transform, "", new Vector3(0, 3.3f, -0.25f), Quaternion.identity, new Vector2(8.5f, 1.6f), 230, new Color(1f, 0.85f, 0.3f));
            Texte("Titre", portique.transform, "SKYFORGE GRAND PRIX", new Vector3(3f, 5.4f, -0.21f), Quaternion.identity, new Vector2(3.5f, 0.5f), 160, Color.white);

            // ---------- Neon arches along the track
            foreach (float t in new[] { 0.2f, 0.4f, 0.6f, 0.8f })
            {
                Vector3 p = container.EvaluatePosition(t);
                Vector3 tg = ((Vector3)container.EvaluateTangent(t)).normalized;
                var arche = Empty("Arche_Neon", null, p, Quaternion.LookRotation(tg));
                var m = t == 0.5f ? neonM : neonC;
                Box("G", arche.transform, new Vector3(-4.6f, 2.5f, 0), new Vector3(0.2f, 5f, 0.2f), m, false);
                Box("D", arche.transform, new Vector3(4.6f, 2.5f, 0), new Vector3(0.2f, 5f, 0.2f), m, false);
                Box("H", arche.transform, new Vector3(0, 5f, 0), new Vector3(9.4f, 0.2f, 0.2f), m, false);
            }
            // ---------- Tyre stacks on the outside of the corners
            var pneu = Mat("Pneu", new Color(0.05f, 0.05f, 0.05f));
            foreach (float t in new[] { 0.12f, 0.33f, 0.45f, 0.62f, 0.83f })
            {
                Vector3 p = container.EvaluatePosition(t);
                Vector3 tg = ((Vector3)container.EvaluateTangent(t)).normalized;
                Vector3 dr = Vector3.Cross(Vector3.up, tg).normalized;
                foreach (float s in new[] { -1f, 1f })
                    for (int k = 0; k < 3; k++)
                        for (int h = 0; h < 2; h++)
                            Box("Pneu", null, p + dr * s * 5.2f + tg * (k * 0.9f - 0.9f) + Vector3.up * (0.15f + h * 0.3f), new Vector3(0.8f, 0.15f, 0.8f), pneu, false, PrimitiveType.Cylinder);
            }
            // ---------- Finish line + arch (30 m before the end of the track)
            float longueurPiste = container.CalculateLength();
            float tArrivee = (longueurPiste - 30f) / longueurPiste;
            Vector3 pA = container.EvaluatePosition(tArrivee);
            Vector3 tA = ((Vector3)container.EvaluateTangent(tArrivee)).normalized;
            var ligneA = Box("Ligne_Finish", null, pA + Vector3.up * 0.012f, new Vector3(7.4f, 0.01f, 1.2f),
                MatTex("Damier_Course", Damier("Damier_NB", Color.white, Color.black), new Vector2(7, 1), Color.white), false);
            ligneA.transform.rotation = Quaternion.LookRotation(tA);
            var archeFin = Empty("Portique_Arrivee", null, pA, Quaternion.LookRotation(tA));
            Box("Pilier_G", archeFin.transform, new Vector3(-4.6f, 2.3f, 0), new Vector3(0.35f, 4.6f, 0.35f), metal, false);
            Box("Pilier_D", archeFin.transform, new Vector3(4.6f, 2.3f, 0), new Vector3(0.35f, 4.6f, 0.35f), metal, false);
            Box("Poutre", archeFin.transform, new Vector3(0, 4.6f, 0), new Vector3(9.6f, 0.9f, 0.4f), Mat("Damier_Course", Color.white), false);
            Texte("Finish", archeFin.transform, "FINISH", new Vector3(0, 4.6f, -0.22f), Quaternion.identity, new Vector2(6f, 0.8f), 600, Color.black);

            // ---------- Obstacles on the road (cones and barrels): hitting one slows you down
            var obsD = new List<float>(); var obsL = new List<float>();
            var cone = Mat("Cone_Orange", new Color(1f, 0.45f, 0.05f), new Color(0.5f, 0.15f, 0f));
            var baril = Mat("Baril_Neon", new Color(0.2f, 0.9f, 1f), new Color(0.1f, 0.6f, 0.8f) * 1.5f);
            float[] lats = { -2.4f, -0.6f, -2.0f, 0.2f, -1.4f, -2.6f, -0.2f, -1.8f, 0.4f, -1.0f, -2.5f, -0.4f, -1.6f, 0.0f };
            for (int i = 0; i < lats.Length; i++)
            {
                float d = 70f + i * 40f;
                if (d > longueurPiste - 60f) break;
                float t = d / longueurPiste;
                Vector3 p = container.EvaluatePosition(t);
                Vector3 tg = ((Vector3)container.EvaluateTangent(t)).normalized;
                Vector3 dr = Vector3.Cross(Vector3.up, tg).normalized;
                var o = Empty("Obstacle_" + i, null, p + dr * lats[i], Quaternion.LookRotation(tg));
                if (i % 2 == 0)
                {
                    Box("Cone", o.transform, new Vector3(0, 0.4f, 0), new Vector3(0.5f, 0.4f, 0.5f), cone, false, PrimitiveType.Cylinder);
                    Box("Pointe", o.transform, new Vector3(0, 0.85f, 0), new Vector3(0.25f, 0.15f, 0.25f), cone, false, PrimitiveType.Sphere);
                    Box("Bande", o.transform, new Vector3(0, 0.55f, 0), new Vector3(0.52f, 0.06f, 0.52f), Mat("Vibreur_Blanc", Color.white), false, PrimitiveType.Cylinder);
                }
                else
                {
                    Box("Baril", o.transform, new Vector3(0, 0.5f, 0), new Vector3(0.8f, 0.5f, 0.8f), baril, false, PrimitiveType.Cylinder);
                    Box("Cercle", o.transform, new Vector3(0, 0.7f, 0), new Vector3(0.82f, 0.04f, 0.82f), Mat("Kart_Noir", Color.black), false, PrimitiveType.Cylinder);
                }
                obsD.Add(d); obsL.Add(lats[i]);
            }

            // ---------- Floating planets
            var deco = new GameObject("Decor_Espace").transform;
            Box("Planete_D", deco, new Vector3(-90, 40, 330), Vector3.one * 50f, Mat("Planete_Violette", Color.magenta), false, PrimitiveType.Sphere);
            Box("Planete_E", deco, new Vector3(110, 10, 560), Vector3.one * 35f, Mat("Planete_Orange", Color.red), false, PrimitiveType.Sphere);
            Box("Planete_F", deco, new Vector3(0, 70, 800), Vector3.one * 90f, Mat("Planete_Bleue", Color.blue), false, PrimitiveType.Sphere);
            Box("Planete_A", deco, new Vector3(-50, 25, 120), Vector3.one * 26f, Mat("Planete_Violette", new Color(0.5f, 0.3f, 0.8f), new Color(0.15f, 0.05f, 0.3f)), false, PrimitiveType.Sphere);
            Box("Planete_B", deco, new Vector3(80, 18, 250), Vector3.one * 20f, Mat("Planete_Orange", new Color(1f, 0.5f, 0.2f), new Color(0.35f, 0.12f, 0.02f)), false, PrimitiveType.Sphere);
            Box("Planete_C", deco, new Vector3(30, -30, -80), Vector3.one * 40f, Mat("Planete_Bleue", new Color(0.2f, 0.5f, 1f), new Color(0.05f, 0.15f, 0.4f)), false, PrimitiveType.Sphere);

            // ---------- Karts
            var kartJ = ConstruireKart("Kart_Joueur", new Color(0.1f, 0.6f, 1f), "1");
            var kartB = ConstruireKart("Kart_Robot", new Color(0.9f, 0.15f, 0.15f), "2");
            var rig = AjouterRig(new Vector3(0, 0.12f, -0.3f), Quaternion.identity, kartJ.transform);
            rig.AddComponent<RideRigSetup>();
            // Small dashboard screen in the bottom-right corner (does not block the view)
            Vector3 posEcran = new Vector3(0.5f, 0.95f, 0.2f), oeilJoueur = new Vector3(0, 1.45f, -0.3f);
            var supportEcran = Empty("Ecran_Bas_Droite", kartJ.transform, posEcran, Quaternion.LookRotation(posEcran - oeilJoueur));
            var ecran = Texte("Ecran_Kart", supportEcran.transform, "", new Vector3(0, 0, -0.012f), Quaternion.identity, new Vector2(0.3f, 0.13f), 17, new Color(0.4f, 1f, 1f));
            Box("Fond_Ecran", supportEcran.transform, Vector3.zero, new Vector3(0.33f, 0.15f, 0.02f), Mat("Noir_Laque", Color.black), false);
            // (no help text in front of the player: the training before the start explains the controls)
            var retour = Bouton("Retour", kartJ.transform, "BACK TO THE HALL", new Vector3(-0.55f, 1.0f, 0.6f), Quaternion.identity, Mat("Bouton_Bleu", Color.blue));
            var loader = new GameObject("Gestion_Scenes").AddComponent<SceneLoader>();
            UnityEventTools.AddStringPersistentListener(retour.onPressed, loader.ChargerScene, "Skyforge_Hall");
            var moteur = Son("Son_Moteur_Kart", kartJ.transform, new Vector3(0, 0.3f, -0.8f), SoundType.Ronronnement, true, false, 0.5f, 15f);
            var musique = Son("Musique_Karting", kartJ.transform, new Vector3(0, 1.5f, 1f), SoundType.Musique, true, true, 0.5f, 30f);
            musique.distanceMin = 6f;
            // Long track: stream it instead of decompressing it all in memory on the Quest
            if (AssetImporter.GetAtPath("Assets/Audio/pure_raceway_bpm160.mp3") is AudioImporter ai && ai.defaultSampleSettings.loadType != AudioClipLoadType.Streaming)
            {
                var ss = ai.defaultSampleSettings; ss.loadType = AudioClipLoadType.Streaming; ai.defaultSampleSettings = ss; ai.SaveAndReimport();
            }
            musique.clipPerso = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/pure_raceway_bpm160.mp3");
            musique.volume = 0.4f; // louder file: same perceived level as the other music
            musique.ambiant = true;

            // ---------- The robot driver (the group's Train Bot model)
            Transform tete = null, oeil = null;
            var robot = PlacerRobotPilote(kartB.transform, out tete, out oeil);
            var bulle = Empty("Bulle_Robot", kartB.transform, new Vector3(-0.3f, 2.25f, 0), Quaternion.Euler(0, 90, 0));
            Box("Fond", bulle.transform, new Vector3(0, 0, 0.01f), new Vector3(1.1f, 0.4f, 0.01f), Mat("Bulle_Blanche", Color.white, null, true), false);
            Box("Bord", bulle.transform, new Vector3(0, 0, 0.016f), new Vector3(1.13f, 0.43f, 0.01f), Mat("Bulle_Bord", Color.black, null, true), false);
            var texteBulle = Texte("Texte", bulle.transform, "", Vector3.zero, Quaternion.identity, new Vector2(1.05f, 0.36f), 70, Color.black);
            texteBulle.fontStyle = FontStyle.Bold;

            var course = new GameObject("Course").AddComponent<KartRace>();
            course.piste = container;
            course.kartJoueur = kartJ.transform;
            course.kartBot = kartB.transform;
            course.ecranKart = ecran;
            course.panneauDepart = panneau;
            course.feux = feux;
            course.matFeuEteint = eteint; course.matFeuRouge = rouge; course.matFeuVert = vert;
            course.boutonRetour = retour.gameObject;
            course.teteBot = tete;
            course.oeilDroit = oeil;
            course.bulleBot = bulle;
            course.texteBulle = texteBulle;
            course.moteur = moteur;
            course.boucle = false;
            course.obstaclesDistance = obsD.ToArray();
            course.obstaclesLateral = obsL.ToArray();
            course.volant = kartJ.transform.Find("Volant_Support/Volant");
            var prise = course.volant.gameObject.AddComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable>();
            prise.selectMode = UnityEngine.XR.Interaction.Toolkit.Interactables.InteractableSelectMode.Multiple; // both hands at once
            UnityEventTools.AddPersistentListener(prise.selectEntered, course.Attraper);
            UnityEventTools.AddPersistentListener(prise.selectExited, course.Lacher);
            foreach (var t in rig.GetComponentsInChildren<Transform>(true))
            {
                if (t.name == "Left Controller") course.mainGauche = t;
                if (t.name == "Right Controller") course.mainDroite = t;
            }
            // Put both karts on the grid in the editor too
            kartJ.transform.SetPositionAndRotation(p0 + Vector3.Cross(Vector3.up, t0).normalized * -1.3f, Quaternion.LookRotation(t0));
            kartB.transform.SetPositionAndRotation(p0 + Vector3.Cross(Vector3.up, t0).normalized * 1.3f, Quaternion.LookRotation(t0));

            AjouterEventSystemXR();
            AjouterSimulateur();
            EditorSceneManager.SaveScene(scene, Manege2Scene);
        }

        static GameObject ConstruireKart(string nom, Color couleur, string numero)
        {
            var k = new GameObject(nom);
            var carrosserie = MatBrillant("Kart_" + nom, couleur, 0.75f, 0.4f);
            var noir = MatBrillant("Kart_Noir", new Color(0.05f, 0.05f, 0.06f), 0.4f, 0.2f);
            Box("Chassis", k.transform, new Vector3(0, 0.22f, 0), new Vector3(1.2f, 0.14f, 2.0f), noir, false);
            Box("Ponton_G", k.transform, new Vector3(-0.55f, 0.35f, 0), new Vector3(0.25f, 0.3f, 1.3f), carrosserie, false);
            Box("Ponton_D", k.transform, new Vector3(0.55f, 0.35f, 0), new Vector3(0.25f, 0.3f, 1.3f), carrosserie, false);
            Box("Nez", k.transform, new Vector3(0, 0.38f, 0.85f), new Vector3(0.9f, 0.35f, 0.6f), carrosserie, false);
            Box("Pare_Choc", k.transform, new Vector3(0, 0.25f, 1.15f), new Vector3(1.3f, 0.12f, 0.15f), noir, false);
            Box("Aileron", k.transform, new Vector3(0, 0.75f, -0.95f), new Vector3(1.2f, 0.05f, 0.3f), carrosserie, false);
            Box("Aileron_G", k.transform, new Vector3(-0.55f, 0.55f, -0.95f), new Vector3(0.04f, 0.4f, 0.3f), noir, false);
            Box("Aileron_D", k.transform, new Vector3(0.55f, 0.55f, -0.95f), new Vector3(0.04f, 0.4f, 0.3f), noir, false);
            Box("Siege", k.transform, new Vector3(0, 0.42f, -0.35f), new Vector3(0.55f, 0.2f, 0.5f), noir, false);
            Box("Dossier", k.transform, new Vector3(0, 0.7f, -0.6f), new Vector3(0.55f, 0.55f, 0.1f), noir, false);
            // Steering wheel: support tilted towards the driver, the "Volant" child turns around its local Z
            var support = Empty("Volant_Support", k.transform, new Vector3(0, 0.95f, 0.3f), Quaternion.Euler(-35, 0, 0));
            var volant = Empty("Volant", support.transform, Vector3.zero);
            var jante = MatBrillant("Volant_Jante", new Color(0.08f, 0.08f, 0.09f), 0.5f, 0.1f);
            const int nb = 20; const float rayon = 0.2f;
            for (int i = 0; i < nb; i++)
            {
                float a = i * Mathf.PI * 2f / nb;
                var bout = Box("Jante", volant.transform, new Vector3(Mathf.Cos(a) * rayon, Mathf.Sin(a) * rayon, 0), new Vector3(0.035f, 2f * Mathf.PI * rayon / nb + 0.01f, 0.035f), jante, true);
                bout.transform.localRotation = Quaternion.Euler(0, 0, a * Mathf.Rad2Deg);
            }
            var repere = Mat("Volant_Repere", new Color(1f, 0.5f, 0.1f), new Color(1f, 0.45f, 0.05f) * 2f);
            Box("Repere_Haut", volant.transform, new Vector3(0, rayon, -0.005f), new Vector3(0.04f, 0.045f, 0.04f), repere, false);
            Box("Branche_G", volant.transform, new Vector3(-rayon / 2, 0, 0), new Vector3(rayon, 0.035f, 0.02f), jante, false);
            Box("Branche_D", volant.transform, new Vector3(rayon / 2, 0, 0), new Vector3(rayon, 0.035f, 0.02f), jante, false);
            Box("Moyeu", volant.transform, new Vector3(0, 0, 0.01f), new Vector3(0.09f, 0.02f, 0.09f), Mat("Neon_Cyan", Color.cyan), false, PrimitiveType.Cylinder).transform.localRotation = Quaternion.Euler(90, 0, 0);
            // Steering column from the hub down to the kart nose + dashboard
            Vector3 moyeu = new Vector3(0, 0.95f, 0.3f), pied = new Vector3(0, 0.5f, 0.78f);
            var col = Box("Colonne", k.transform, (moyeu + pied) / 2, new Vector3(0.06f, Vector3.Distance(moyeu, pied) / 2, 0.06f), noir, false, PrimitiveType.Cylinder);
            col.transform.localRotation = Quaternion.FromToRotation(Vector3.up, moyeu - pied);
            Box("Tableau_Bord", k.transform, new Vector3(0, 0.55f, 0.8f), new Vector3(0.7f, 0.15f, 0.3f), noir, false);
            // Two handles to grab (grip button)
            var poignee = Mat("Volant_Poignee", new Color(1f, 0.5f, 0.1f), new Color(0.6f, 0.25f, 0.02f));
            foreach (float sx in new[] { -1f, 1f })
                Box(sx < 0 ? "Poignee_G" : "Poignee_D", volant.transform, new Vector3(sx * rayon, 0, 0), new Vector3(0.06f, 0.16f, 0.06f), poignee, true);
            foreach (var w in new[] { new Vector3(-0.7f, 0.2f, 0.7f), new Vector3(0.7f, 0.2f, 0.7f), new Vector3(-0.72f, 0.22f, -0.7f), new Vector3(0.72f, 0.22f, -0.7f) })
            {
                var roue = Box("Roue", k.transform, w, new Vector3(0.42f, 0.14f, 0.42f), Mat("Pneu", Color.black), false, PrimitiveType.Cylinder);
                roue.transform.localRotation = Quaternion.Euler(0, 0, 90);
                Box("Jante", roue.transform, new Vector3(0, 0.55f, 0), new Vector3(0.5f, 0.1f, 0.5f), Mat("Neon_Cyan", Color.cyan), false, PrimitiveType.Cylinder);
            }
            Texte("Numero", k.transform, numero, new Vector3(0, 0.57f, 1.16f), Quaternion.Euler(0, 180, 0), new Vector2(0.3f, 0.25f), 220, Color.white);
            Box("Lueur", k.transform, new Vector3(0, 0.08f, 0), new Vector3(1.3f, 0.02f, 2.1f), Mat("Neon_Sous_" + nom, couleur, couleur * 2f), false);
            return k;
        }

        /// <summary>Puts the group's robot in the kart seat and adds two glowing eyes on its head (for the wink).</summary>
        static GameObject PlacerRobotPilote(Transform kart, out Transform tete, out Transform oeilDroit)
        {
            tete = null; oeilDroit = null;
            var fbx = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/TrainBot/TrainBot.fbx");
            if (fbx == null) return null;
            var r = (GameObject)PrefabUtility.InstantiatePrefab(fbx);
            r.name = "Robot_Pilote";
            r.transform.SetParent(kart, false);
            foreach (var a in r.GetComponentsInChildren<Animator>()) a.enabled = false;

            // Materials from the textures
            const string T = "Assets/Prefabs/TrainBot/";
            foreach (var n in new[] { "body", "weapon" })
            {
                var imp = AssetImporter.GetAtPath(T + "TrainBot_" + n + "_n.png") as TextureImporter;
                if (imp != null && imp.textureType != TextureImporterType.NormalMap) { imp.textureType = TextureImporterType.NormalMap; imp.SaveAndReimport(); }
            }
            Material MatRobot(string n)
            {
                var m = MatBrillant("TrainBot_" + n, Color.white, 0.6f, 0.5f, Color.white);
                m.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(T + "TrainBot_" + n + "_d.png"));
                var nm = AssetDatabase.LoadAssetAtPath<Texture2D>(T + "TrainBot_" + n + "_n.png");
                if (nm != null) { m.SetTexture("_BumpMap", nm); m.EnableKeyword("_NORMALMAP"); }
                m.SetTexture("_EmissionMap", AssetDatabase.LoadAssetAtPath<Texture2D>(T + "TrainBot_" + n + "_e.png"));
                return m;
            }
            var corps = MatRobot("body");
            var arme = MatRobot("weapon");
            var rends = r.GetComponentsInChildren<Renderer>();
            foreach (var rd in rends)
            {
                var arr = new Material[rd.sharedMaterials.Length];
                for (int i = 0; i < arr.Length; i++)
                {
                    string n = (rd.sharedMaterials[i] != null ? rd.sharedMaterials[i].name : rd.name).ToLower();
                    arr[i] = n.Contains("weapon") ? arme : corps;
                }
                rd.sharedMaterials = arr;
            }

            // Scale to ~1.75 m and seat it: hips at seat height, legs hidden in the kart
            if (rends.Length > 0)
            {
                var b = rends[0].bounds;
                foreach (var rd in rends) b.Encapsulate(rd.bounds);
                float k = 1.75f / Mathf.Max(0.01f, b.size.y);
                r.transform.localScale *= k;
                b = rends[0].bounds;
                foreach (var rd in rends) b.Encapsulate(rd.bounds);
                Vector3 cible = kart.TransformPoint(new Vector3(0, -0.45f, -0.3f));
                Vector3 bas = new Vector3(b.center.x, b.min.y, b.center.z);
                r.transform.position += cible - bas;
            }

            // Head bone (for the head turn) and eyes for the wink
            foreach (var t in r.GetComponentsInChildren<Transform>(true))
            {
                string n = t.name.ToLower();
                if (n.Contains("head") && !n.Contains("nub") && !n.Contains("end")) { tete = t; break; }
            }
            Transform supportYeux = tete != null ? tete : r.transform;
            Vector3 centreTete;
            if (tete != null) centreTete = tete.position;
            else { var b = rends[0].bounds; foreach (var rd in rends) b.Encapsulate(rd.bounds); centreTete = new Vector3(b.center.x, b.max.y - 0.12f, b.center.z); }
            var yeux = Mat("Yeux_Robot", new Color(0.4f, 1f, 1f), new Color(0.3f, 0.9f, 1f) * 4f, true);
            Vector3 avant = kart.forward, droite = kart.right;
            var oeilG = Box("Oeil_Gauche", null, centreTete + avant * 0.14f + Vector3.up * 0.04f - droite * 0.045f, new Vector3(0.05f, 0.025f, 0.02f), yeux, false, PrimitiveType.Sphere);
            var oeilD = Box("Oeil_Droit", null, centreTete + avant * 0.14f + Vector3.up * 0.04f + droite * 0.045f, new Vector3(0.05f, 0.025f, 0.02f), yeux, false, PrimitiveType.Sphere);
            oeilG.transform.rotation = oeilD.transform.rotation = kart.rotation;
            oeilG.transform.SetParent(supportYeux, true);
            oeilD.transform.SetParent(supportYeux, true);
            // The wink is seen from the player's side (on the robot's left), so the "right" eye from the player's view is its left eye
            oeilDroit = oeilG.transform;
            return r;
        }
    }
}
