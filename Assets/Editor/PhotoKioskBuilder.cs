#if UNITY_EDITOR
using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Menu: Tools > Build Photo Kiosk
// Cria o prefab Assets/Prefabs/PhotoKiosk.prefab (ecra horizontal com 6 fotos numeradas,
// tablet com teclado numerico e ranhura de impressao) e coloca-o na cena aberta.
public static class PhotoKioskBuilder
{
    const string PhotosFolder = "Assets/Art/Photos";
    const string MatFolder = "Assets/Art/Materials";
    const string PrefabPath = "Assets/Prefabs/PhotoKiosk.prefab";

    [MenuItem("Tools/Build Photo Kiosk")]
    public static void Build()
    {
        // 1. Fotos como Sprites
        var paths = AssetDatabase.FindAssets("t:Texture2D", new[] { PhotosFolder })
            .Select(AssetDatabase.GUIDToAssetPath).OrderBy(p => p).ToArray();
        foreach (var p in paths)
        {
            var ti = AssetImporter.GetAtPath(p) as TextureImporter;
            if (ti != null && ti.textureType != TextureImporterType.Sprite)
            {
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.SaveAndReimport();
            }
        }
        var photos = paths.Select(p => AssetDatabase.LoadAssetAtPath<Sprite>(p)).Where(s => s != null).ToArray();

        // 2. Materiais
        if (!AssetDatabase.IsValidFolder(MatFolder)) AssetDatabase.CreateFolder("Assets/Art", "Materials");
        var bodyMat   = GetOrCreateMat("Mat_KioskBody",    "Universal Render Pipeline/Lit",   new Color(0.12f, 0.14f, 0.22f));
        var accentMat = GetOrCreateMat("Mat_KioskAccent",  "Universal Render Pipeline/Lit",   new Color(1f, 0.78f, 0.25f));
        var printMat  = GetOrCreateMat("Mat_PrintedPhoto", "Universal Render Pipeline/Unlit", Color.white);

        // 3. Modelo (frente virada para -Z, como a maquina de bilhetes)
        var root = new GameObject("PhotoKiosk");
        try
        {
            Box("Cabinet", root.transform, new Vector3(0, 0.5f, 0), new Vector3(1f, 1f, 0.5f), bodyMat);
            Box("Pole", root.transform, new Vector3(0, 1.45f, 0.15f), new Vector3(0.12f, 0.9f, 0.12f), bodyMat);
            Box("ScreenFrame", root.transform, new Vector3(0, 2.25f, 0.1f), new Vector3(1.75f, 0.8f, 0.06f), bodyMat);
            var tablet = Box("Tablet", root.transform, new Vector3(0, 1.18f, -0.05f), new Vector3(0.56f, 0.4f, 0.03f), accentMat);
            tablet.localRotation = Quaternion.Euler(35f, 0f, 0f);
            Box("PrintSlot", root.transform, new Vector3(0, 0.75f, -0.26f), new Vector3(0.32f, 0.03f, 0.04f), accentMat);
            var spawn = new GameObject("PrintSpawn").transform;
            spawn.SetParent(root.transform, false);
            spawn.localPosition = new Vector3(0, 0.75f, -0.2f);

            var kiosk = root.AddComponent<PhotoKiosk>();
            kiosk.photos = photos;
            kiosk.printSpawn = spawn;
            kiosk.printMaterial = printMat;

            // 4. Ecra grande: 6 fotos (3 x 2) com numero por baixo
            var screen = CreateCanvas("ScreenCanvas", root.transform, new Vector2(1600, 700),
                new Vector3(0, 2.25f, 0.064f), Quaternion.identity);
            var bg = CreateUI<Image>("Background", screen, Vector2.zero, new Vector2(1600, 700));
            bg.color = new Color(0.08f, 0.1f, 0.2f);
            var images = new Image[6];
            var labels = new TMP_Text[6];
            float[] xs = { -510f, 0f, 510f };
            float[] imgY = { 180f, -150f };
            float[] lblY = { 35f, -295f };
            for (int i = 0; i < 6; i++)
            {
                int c = i % 3, r = i / 3;
                images[i] = CreateUI<Image>($"Photo_{i + 1}", screen, new Vector2(xs[c], imgY[r]), new Vector2(450, 240));
                images[i].preserveAspect = true;
                if (i < photos.Length) images[i].sprite = photos[i];
                labels[i] = CreateText($"Number_{i + 1}", screen, (2081 + i).ToString(), 36,
                    new Vector2(xs[c], lblY[r]), new Vector2(300, 45), new Color(1f, 0.85f, 0.35f));
                labels[i].fontStyle = FontStyles.Bold;
            }
            kiosk.screenImages = images;
            kiosk.screenLabels = labels;

            // 5. Tablet: visor + teclado numerico
            var tabletRot = Quaternion.Euler(35f, 0f, 0f);
            var tabletCanvas = CreateCanvas("TabletCanvas", root.transform, new Vector2(500, 350),
                new Vector3(0, 1.18f, -0.05f) + tabletRot * new Vector3(0, 0, -0.02f), tabletRot);
            var tbg = CreateUI<Image>("Background", tabletCanvas, Vector2.zero, new Vector2(500, 350));
            tbg.color = new Color(0.08f, 0.08f, 0.1f);
            var displayBg = CreateUI<Image>("DisplayBackground", tabletCanvas, new Vector2(0, 130), new Vector2(460, 60));
            displayBg.color = Color.white;
            kiosk.display = CreateText("Display", tabletCanvas, "Enter photo number", 30,
                new Vector2(0, 130), new Vector2(440, 60), Color.black);

            string[] keys = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "C", "0", "OK" };
            float[] kx = { -130f, 0f, 130f };
            float[] ky = { 55f, -10f, -75f, -140f };
            for (int i = 0; i < keys.Length; i++)
            {
                string k = keys[i];
                Color col = k == "OK" ? new Color(0.2f, 0.65f, 0.3f)
                          : k == "C"  ? new Color(0.85f, 0.25f, 0.25f)
                          : new Color(0.25f, 0.3f, 0.45f);
                var btn = CreateButton($"Key_{k}", tabletCanvas, k, new Vector2(kx[i % 3], ky[i / 3]), new Vector2(110, 55), col);
                if (k == "OK") UnityEventTools.AddPersistentListener(btn.onClick, kiosk.PressOK);
                else if (k == "C") UnityEventTools.AddPersistentListener(btn.onClick, kiosk.PressClear);
                else UnityEventTools.AddIntPersistentListener(btn.onClick, kiosk.PressDigit, int.Parse(k));
            }

            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(root);
        }

        // O prefab fica pronto em Assets/Prefabs. Para o por numa cena:
        // arrastar o prefab, ou clique direito na Hierarchy > Dreamland > Photo Kiosk.
        AssetDatabase.SaveAssets();
        Selection.activeObject = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        Debug.Log($"Photo Kiosk prefab criado com {photos.Length} fotos: {PrefabPath}");
    }

    public static void EnsureEventSystemPublic() => EnsureEventSystem();

    static Material GetOrCreateMat(string name, string shaderName, Color color)
    {
        string path = $"{MatFolder}/{name}.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat != null) return mat;
        var shader = Shader.Find(shaderName) ?? Shader.Find("Standard");
        mat = new Material(shader);
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        else mat.color = color;
        AssetDatabase.CreateAsset(mat, path);
        return mat;
    }

    static Transform Box(string name, Transform parent, Vector3 pos, Vector3 size, Material mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = size;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        return go.transform;
    }

    static RectTransform CreateCanvas(string name, Transform parent, Vector2 size, Vector3 pos, Quaternion rot)
    {
        var go = new GameObject(name, typeof(RectTransform));
        int uiLayer = LayerMask.NameToLayer("UI");
        if (uiLayer >= 0) go.layer = uiLayer;
        go.transform.SetParent(parent, false);
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        var rt = (RectTransform)go.transform;
        rt.sizeDelta = size;
        rt.localScale = Vector3.one * 0.001f;
        rt.localPosition = pos;
        rt.localRotation = rot;
        go.AddComponent<CanvasScaler>().dynamicPixelsPerUnit = 10;
        go.AddComponent<GraphicRaycaster>();
        var xr = FindType("UnityEngine.XR.Interaction.Toolkit.UI.TrackedDeviceGraphicRaycaster");
        if (xr != null) go.AddComponent(xr);
        return rt;
    }

    static T CreateUI<T>(string name, RectTransform parent, Vector2 pos, Vector2 size) where T : Component
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = parent.gameObject.layer;
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return go.AddComponent<T>();
    }

    static TextMeshProUGUI CreateText(string name, RectTransform parent, string text, float size, Vector2 pos, Vector2 box, Color color)
    {
        var t = CreateUI<TextMeshProUGUI>(name, parent, pos, box);
        t.text = text;
        t.fontSize = size;
        t.color = color;
        t.alignment = TextAlignmentOptions.Center;
        return t;
    }

    static Button CreateButton(string name, RectTransform parent, string label, Vector2 pos, Vector2 size, Color color)
    {
        var img = CreateUI<Image>(name, parent, pos, size);
        img.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        img.type = Image.Type.Sliced;
        img.color = color;
        var btn = img.gameObject.AddComponent<Button>();
        var txt = CreateText("Text", (RectTransform)img.transform, label, 32, Vector2.zero, size, Color.white);
        txt.fontStyle = FontStyles.Bold;
        return btn;
    }

    static void EnsureEventSystem()
    {
        if (UnityEngine.Object.FindFirstObjectByType<EventSystem>() != null) return;
        var es = new GameObject("EventSystem", typeof(EventSystem));
        var module = FindType("UnityEngine.InputSystem.UI.InputSystemUIInputModule");
        if (module != null) es.AddComponent(module);
        else es.AddComponent<StandaloneInputModule>();
        Undo.RegisterCreatedObjectUndo(es, "Create EventSystem");
    }

    static Type FindType(string fullName) =>
        AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType(fullName)).FirstOrDefault(t => t != null);
}
#endif
