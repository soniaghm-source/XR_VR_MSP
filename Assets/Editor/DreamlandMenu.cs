#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Clique direito na Hierarchy (ou menu GameObject) > Dreamland > ...
// Coloca os prefabs do parque na cena que estiver aberta, no sitio para onde o Scene esta a olhar.
public static class DreamlandMenu
{
    const string PhotoKioskPath = "Assets/Prefabs/PhotoKiosk.prefab";
    const string TicketMachinePath = "Assets/Prefabs/Machine.prefab";

    [MenuItem("GameObject/Dreamland/Photo Kiosk", false, 10)]
    static void AddPhotoKiosk()
    {
        if (AssetDatabase.LoadAssetAtPath<GameObject>(PhotoKioskPath) == null)
            PhotoKioskBuilder.Build();
        Place(PhotoKioskPath, "Photo Kiosk");
    }

    [MenuItem("GameObject/Dreamland/Ticket Machine", false, 11)]
    static void AddTicketMachine() => Place(TicketMachinePath, "Ticket Machine");

    [MenuItem("GameObject/Dreamland/Hero Statue", false, 13)]
    static void AddHeroStatue()
    {
        if (AssetDatabase.LoadAssetAtPath<GameObject>(HeroStatueBuilder.StatuePath) == null)
            HeroStatueBuilder.BuildStatue();
        Place(HeroStatueBuilder.StatuePath, "Hero Statue");
    }

    static void Place(string path, string label)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab == null)
        {
            Debug.LogError($"Nao encontrei {path}");
            return;
        }
        var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        var view = SceneView.lastActiveSceneView;
        Vector3 pos = view != null ? view.pivot : Vector3.zero;
        pos.y = 0f;
        inst.transform.position = pos;
        Undo.RegisterCreatedObjectUndo(inst, "Add " + label);
        Selection.activeGameObject = inst;
        PhotoKioskBuilder.EnsureEventSystemPublic();
        EditorSceneManager.MarkSceneDirty(inst.scene);
    }
}
#endif
