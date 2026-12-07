#if UNITY_EDITOR
using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.UI;

// Menu: Tools > Build Ticket Machine UI
// Cria (ou recria) o ecra com logo, titulo, numero de pessoas e botoes dentro do prefab Machine.
public static class TicketMachineUIBuilder
{
    const string PrefabPath = "Assets/Prefabs/Machine.prefab";
    const string LogoPath = "Assets/Art/DreamlandPark_logo.png";
    const string CanvasName = "TicketCanvas";

    [MenuItem("Tools/Build Ticket Machine UI")]
    public static void Build()
    {
        // 1. Logo como Sprite
        var importer = AssetImporter.GetAtPath(LogoPath) as TextureImporter;
        if (importer != null && importer.textureType != TextureImporterType.Sprite)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
        }
        var logo = AssetDatabase.LoadAssetAtPath<Sprite>(LogoPath);

        // 2. Abrir o prefab
        var root = PrefabUtility.LoadPrefabContents(PrefabPath);
        try
        {
            // apagar texto 3D antigo e ecra antigo (para poder correr varias vezes)
            foreach (var t in root.GetComponentsInChildren<Transform>(true).ToArray())
            {
                if (t == null) continue;
                if ((t.name == "TICKETS" && t.GetComponent<TextMeshPro>() != null) || t.name == CanvasName)
                    UnityEngine.Object.DestroyImmediate(t.gameObject);
            }

            var screen = root.transform.Find("Screen");
            Vector3 screenPos = screen != null ? screen.localPosition : new Vector3(0, 1.5f, -0.31f);

            // 3. Canvas world space do tamanho do ecra (0.7 x 0.5)
            var canvasGO = new GameObject(CanvasName, typeof(RectTransform));
            canvasGO.layer = LayerMask.NameToLayer("UI") >= 0 ? LayerMask.NameToLayer("UI") : 0;
            canvasGO.transform.SetParent(root.transform, false);
            var canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            var crt = (RectTransform)canvasGO.transform;
            crt.sizeDelta = new Vector2(700, 500);
            crt.localScale = Vector3.one * 0.001f;
            crt.localPosition = screenPos + new Vector3(0, 0, -0.04f);
            crt.localRotation = Quaternion.identity;
            canvasGO.AddComponent<CanvasScaler>().dynamicPixelsPerUnit = 10;
            canvasGO.AddComponent<GraphicRaycaster>();
            AddXRRaycasterIfAvailable(canvasGO);

            // 4. Conteudo
            if (logo != null)
            {
                var img = CreateUI<Image>("Logo", crt, new Vector2(0, 150), new Vector2(180, 180));
                img.sprite = logo;
                img.preserveAspect = true;
            }

            var title = CreateText("Title", crt, "TICKETS", 60, new Vector2(0, 30), new Vector2(600, 80));
            title.fontStyle = FontStyles.Bold;

            var people = CreateText("PeopleText", crt, "People: 1", 44, new Vector2(0, -70), new Vector2(300, 80));

            var minus = CreateButton("MinusButton", crt, "-", new Vector2(-210, -70), new Vector2(90, 80), new Color(0.85f, 0.2f, 0.2f));
            var plus  = CreateButton("PlusButton",  crt, "+", new Vector2( 210, -70), new Vector2(90, 80), new Color(0.85f, 0.2f, 0.2f));
            var buy   = CreateButton("BuyButton",   crt, "BUY", new Vector2(0, -180), new Vector2(260, 80), new Color(0.2f, 0.65f, 0.3f));

            // 5. Script + ligacoes dos botoes
            var ui = canvasGO.AddComponent<TicketMachineUI>();
            ui.peopleText = people;
            var slot = root.transform.Find("TicketSlot");
            if (slot != null) ui.ticketSpawnPoint = slot;

            UnityEventTools.AddPersistentListener(plus.onClick, ui.AddPerson);
            UnityEventTools.AddPersistentListener(minus.onClick, ui.RemovePerson);
            UnityEventTools.AddPersistentListener(buy.onClick, ui.Buy);

            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            Debug.Log("Ticket Machine UI criado no prefab " + PrefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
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

    static TextMeshProUGUI CreateText(string name, RectTransform parent, string text, float size, Vector2 pos, Vector2 box)
    {
        var t = CreateUI<TextMeshProUGUI>(name, parent, pos, box);
        t.text = text;
        t.fontSize = size;
        t.color = Color.black;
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
        var txt = CreateText("Text", (RectTransform)img.transform, label, 44, Vector2.zero, size);
        txt.color = Color.white;
        txt.fontStyle = FontStyles.Bold;
        return btn;
    }

    // Se o XR Interaction Toolkit estiver instalado, adiciona o raycaster para os comandos VR.
    static void AddXRRaycasterIfAvailable(GameObject go)
    {
        var type = AppDomain.CurrentDomain.GetAssemblies()
            .Select(a => a.GetType("UnityEngine.XR.Interaction.Toolkit.UI.TrackedDeviceGraphicRaycaster"))
            .FirstOrDefault(t => t != null);
        if (type != null) go.AddComponent(type);
    }
}
#endif
