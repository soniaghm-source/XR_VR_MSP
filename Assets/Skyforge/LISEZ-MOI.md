# SKYFORGE : Mission Aster (projet XR)

Attraction originale inspirée des manèges « vol en armure » : on achète un ticket dans le hall, on passe la barrière, on embarque dans une navette, on détruit des drones avec un blaster, puis on récupère sa photo avec son score.

## Ouvrir et tester

1. Ouvrir la scène `Assets/Skyforge/Scenes/Skyforge_Hall.unity`, puis appuyer sur Play.
2. Sans casque, le **XR Interaction Simulator** (objet « éditeur seulement ») permet de jouer au clavier et à la souris :
   - Clic droit maintenu + souris : tourner la tête ou la manette sélectionnée
   - `WASD` (+ `Q`/`E` pour monter/descendre) : déplacer la tête ou la manette sélectionnée
   - `Tab` : passer de la tête à la manette gauche ou droite (`[` et `]` aussi)
   - `IJKL` : stick de la manette (stick gauche = marcher, stick droit = tourner ou se téléporter)
   - `G` : saisir (grip), `T` : gâchette (tirer avec le blaster)
   - Le panneau d'aide du simulateur (en bas à droite de la vue Game) liste toutes les touches.
3. Le menu **Skyforge > Auto-test du scénario** joue tout le parcours tout seul et affiche le résultat dans la Console (16 vérifications).

## Le parcours

**Scène 1 : Hall (`Skyforge_Hall`)**
- Distributeur de tickets avec un bouton **poke** « TICKET » : un ticket saisissable apparaît sur le plateau.
- Lecteur de ticket, script `TicketReader.cs` en **if / then / else** :
  - SI un ticket valide est posé sur le lecteur, ALORS la barrière s'ouvre, avec un son de validation et un voyant vert.
  - SINON (ticket périmé de la table « Objets trouvés », canette, ticket déjà utilisé), ALORS bip d'erreur et voyant rouge.
- Déplacements : continuous move (stick gauche), snap turn et téléportation (stick droit). La zone d'embarquement ne devient téléportable qu'une fois la barrière ouverte.
- Bouton poke « EMBARQUER » : charge la scène 2.

**Scène 2 : Vol (`Skyforge_Vol`)**
- La navette suit un trajet en **Spline** (composant SplineAnimate, 70 s) après un compte à rebours.
- Blaster saisissable : la gâchette tire. Script `Blaster.cs` en **if / then / else** : SI le rayon touche un drone, ALORS +100 ou +250 points avec une explosion sonore ; SINON rien ne se passe.
- Le score s'affiche sur la console de bord.
- Zone photo finale : le bouton poke « PHOTO » prend une capture depuis la caméra du portique et l'affiche avec le score. La photo est aussi enregistrée en PNG. Avant la fin du vol, la photo est refusée (encore un if / else).
- Bouton poke « RETOUR AU HALL » : retour à la scène 1.

**Audio spatial 3D** : toutes les sources (ambiance, moteur, bips, tirs, explosions, musique) sont en 3D (`SpatialSound.cs`, spatialBlend = 1). Les sons sont générés par code. Pour en remplacer un, glissez un vrai fichier dans le champ « Clip Perso ».

## À faire par le groupe

1. **Modèle 3D fait maison** : remplacer l'objet magenta `PLACEHOLDER_ModeleFaitMaison_Aster` (statue de l'héroïne dans le hall). Importez votre .fbx ou .obj, placez-le comme enfant de cet objet, puis supprimez les formes magenta (Corps, Tete, Reacteur_Torse).
2. **Asset Marketplace / FAB** (au moins un) : je propose le pack gratuit **Low-Poly Sci-Fi Pack** de l'Unity Asset Store (compatible Unity 6) pour décorer le hall et la ville du vol. Autre choix gratuit : **Modular_SciFi_Pack (146 Objects)**.
   - Asset Store : bouton « Add to My Assets », puis dans Unity : Window > Package Manager > My Assets > Import.
   - Si les matériaux apparaissent en rose : Window > Rendering > Render Pipeline Converter > « Material Upgrade ».
3. **Musique** : voir `Assets/Audio/LISEZ-MOI_Musique.txt`. Il faut glisser votre fichier dans le champ « Clip Perso » de l'objet `MusiqueManege` (scène Vol) et/ou `MusiqueHall`.

## Meta Quest 3

- Android + OpenXR sont configurés : Meta Quest Support (Quest 3 coché), profils Oculus Touch, Meta Quest Touch Plus et Khronos Simple, ARM64, IL2CPP, Vulkan, minSdk 32.
- **Skyforge > Construire l'APK Meta Quest 3** produit `Builds/Quest/Skyforge.apk`. Pour l'installer, activez le mode développeur du casque, branchez-le en USB-C, puis File > Build Profiles > Android > « Run Device » = votre Quest > **Build And Run**.
- PC + Quest Link (Windows) : cochez Edit > Project Settings > XR Plug-in Management > onglet PC > « Initialize XR on Startup ». C'est décoché par défaut pour que le simulateur fonctionne dans l'éditeur.

## Régénérer les scènes

**Skyforge > Construire les scènes** reconstruit les deux scènes à partir du code (`Editor/SkyforgeSceneBuilder.cs`). **Attention, cela écrase vos modifications faites à la main dans ces scènes.** Une fois que vous commencez à décorer, ne relancez plus ce menu (ou dupliquez les scènes avant).

## Pourquoi « Skyforge » et pas Iron Man ?

Les noms, logos, personnages et musiques Marvel/Disney sont protégés par le droit d'auteur et le droit des marques. On peut s'inspirer librement d'un *type* d'attraction (vol en armure, tir sur cibles), mais pas reprendre ses éléments reconnaissables. D'où une héroïne originale (Aster) et un nom d'attraction inventé (Skyforge).
