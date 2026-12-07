#if UNITY_EDITOR
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;

// Menu: Tools > Build Hero Statue
// Cria o prefab Assets/Prefabs/HeroStatue.prefab com o heroi original "Steel Titan".
public static class HeroStatueBuilder
{
    const string MatFolder = "Assets/Art/Materials";
    const string MeshFolder = "Assets/Art/Meshes";
    public const string StatuePath = "Assets/Prefabs/HeroStatue.prefab";

    static Material blue, silver, gold, red, visor;
    static Mesh starMesh;

    // ---------------------------------------------------------------- comum
    static void Prepare()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Art")) AssetDatabase.CreateFolder("Assets", "Art");
        if (!AssetDatabase.IsValidFolder(MatFolder)) AssetDatabase.CreateFolder("Assets/Art", "Materials");
        if (!AssetDatabase.IsValidFolder(MeshFolder)) AssetDatabase.CreateFolder("Assets/Art", "Meshes");
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs")) AssetDatabase.CreateFolder("Assets", "Prefabs");

        blue   = Mat("Mat_HeroBlue",   new Color(0.13f, 0.28f, 0.75f), 0.6f);
        silver = Mat("Mat_HeroSilver", new Color(0.78f, 0.8f, 0.85f), 0.85f, 0.8f);
        gold   = Mat("Mat_HeroGold",   new Color(1f, 0.8f, 0.2f), 0.7f, 0.6f);
        red    = Mat("Mat_HeroCape",   new Color(0.82f, 0.12f, 0.2f), 0.3f);
        visor  = Mat("Mat_HeroVisor",  new Color(0.3f, 0.9f, 1f), 0.9f, 0f, new Color(0.2f, 0.8f, 1f) * 2f);

        starMesh = AssetDatabase.LoadAssetAtPath<Mesh>(MeshFolder + "/Star.asset");
        if (starMesh == null)
        {
            starMesh = BuildStarMesh(0.5f, 0.2f, 0.08f);
            AssetDatabase.CreateAsset(starMesh, MeshFolder + "/Star.asset");
        }
    }

    static Material Mat(string name, Color c, float smooth, float metallic = 0f, Color? emission = null)
    {
        string path = $"{MatFolder}/{name}.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m != null) return m;
        m = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c); else m.color = c;
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smooth);
        if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", metallic);
        if (emission.HasValue)
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", emission.Value);
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        }
        AssetDatabase.CreateAsset(m, path);
        return m;
    }

    static Transform Part(PrimitiveType type, string name, Transform parent, Vector3 pos, Vector3 scale, Material mat,
                          Vector3? euler = null, bool keepCollider = false)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        if (euler.HasValue) go.transform.localEulerAngles = euler.Value;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        if (!keepCollider) Object.DestroyImmediate(go.GetComponent<Collider>());
        return go.transform;
    }

    static Transform Star(string name, Transform parent, Vector3 pos, float size, Vector3? euler = null)
    {
        var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = Vector3.one * size;
        if (euler.HasValue) go.transform.localEulerAngles = euler.Value;
        go.GetComponent<MeshFilter>().sharedMesh = starMesh;
        go.GetComponent<MeshRenderer>().sharedMaterial = gold;
        return go.transform;
    }

    static TextMeshPro Label(string name, Transform parent, string text, Vector3 pos, Vector2 box, Color color)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var t = go.AddComponent<TextMeshPro>();
        t.rectTransform.sizeDelta = box;
        go.transform.localPosition = pos;
        t.text = text;
        t.enableAutoSizing = true;
        t.fontSizeMin = 0.1f;
        t.fontSizeMax = 30f;
        t.fontStyle = FontStyles.Bold;
        t.color = color;
        t.alignment = TextAlignmentOptions.Center;
        return t;
    }

    static Mesh BuildStarMesh(float outer, float inner, float depth)
    {
        var outline = new Vector3[10];
        for (int k = 0; k < 10; k++)
        {
            float a = Mathf.PI / 2f + k * Mathf.PI / 5f;
            float r = k % 2 == 0 ? outer : inner;
            outline[k] = new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, 0f);
        }
        var v = new List<Vector3>();
        var tri = new List<int>();
        float hz = depth / 2f;
        // frente (-Z) e tras (+Z)
        int fc = v.Count; v.Add(new Vector3(0, 0, -hz)); foreach (var p in outline) v.Add(p + new Vector3(0, 0, -hz));
        int bc = v.Count; v.Add(new Vector3(0, 0, hz));  foreach (var p in outline) v.Add(p + new Vector3(0, 0, hz));
        for (int k = 0; k < 10; k++)
        {
            int a = k + 1, b = (k + 1) % 10 + 1;
            tri.Add(fc); tri.Add(fc + b); tri.Add(fc + a);
            tri.Add(bc); tri.Add(bc + a); tri.Add(bc + b);
        }
        // lados
        for (int k = 0; k < 10; k++)
        {
            Vector3 p0 = outline[k], p1 = outline[(k + 1) % 10];
            int s = v.Count;
            v.Add(p0 + new Vector3(0, 0, -hz)); v.Add(p1 + new Vector3(0, 0, -hz));
            v.Add(p1 + new Vector3(0, 0, hz));  v.Add(p0 + new Vector3(0, 0, hz));
            tri.Add(s); tri.Add(s + 1); tri.Add(s + 2);
            tri.Add(s); tri.Add(s + 2); tri.Add(s + 3);
        }
        var m = new Mesh { name = "Star" };
        m.SetVertices(v);
        m.SetTriangles(tri, 0);
        m.RecalculateNormals();
        m.RecalculateBounds();
        return m;
    }

    // ---------------------------------------------------------------- estatua
    [MenuItem("Tools/Build Hero Statue")]
    public static void BuildStatue()
    {
        Prepare();
        var root = new GameObject("HeroStatue");
        try
        {
            var t = root.transform;
            Part(PrimitiveType.Cylinder, "Pedestal", t, new Vector3(0, 0.3f, 0), new Vector3(1.6f, 0.3f, 1.6f), silver, null, true);
            Label("Plaque", t, "STEEL TITAN", new Vector3(0, 0.3f, -0.81f), new Vector2(1.4f, 0.35f), new Color(0.13f, 0.2f, 0.5f));

            float y0 = 0.6f;
            foreach (float x in new[] { -0.2f, 0.2f })
            {
                Part(PrimitiveType.Cube, "Boot", t, new Vector3(x, y0 + 0.175f, -0.05f), new Vector3(0.3f, 0.35f, 0.45f), silver);
                Part(PrimitiveType.Cube, "Leg", t, new Vector3(x, y0 + 0.75f, 0), new Vector3(0.28f, 0.8f, 0.3f), blue);
            }
            Part(PrimitiveType.Cube, "Belt", t, new Vector3(0, y0 + 1.2f, 0), new Vector3(0.75f, 0.15f, 0.4f), gold);
            Part(PrimitiveType.Cube, "Torso", t, new Vector3(0, y0 + 1.65f, 0), new Vector3(0.8f, 0.75f, 0.45f), blue);
            Part(PrimitiveType.Cube, "ChestPlate", t, new Vector3(0, y0 + 1.75f, -0.24f), new Vector3(0.6f, 0.45f, 0.06f), silver);
            Star("ChestStar", t, new Vector3(0, y0 + 1.75f, -0.29f), 0.5f);
            foreach (float x in new[] { -0.5f, 0.5f })
                Part(PrimitiveType.Sphere, "Shoulder", t, new Vector3(x, y0 + 1.97f, 0), Vector3.one * 0.38f, silver);

            // braco direito levantado (pose de heroi), esquerdo em baixo
            Part(PrimitiveType.Cube, "ArmR", t, new Vector3(0.55f, y0 + 2.35f, 0), new Vector3(0.22f, 0.75f, 0.22f), blue);
            Part(PrimitiveType.Sphere, "FistR", t, new Vector3(0.55f, y0 + 2.8f, 0), Vector3.one * 0.27f, silver);
            Part(PrimitiveType.Cube, "ArmL", t, new Vector3(-0.55f, y0 + 1.5f, 0), new Vector3(0.22f, 0.75f, 0.22f), blue);
            Part(PrimitiveType.Sphere, "FistL", t, new Vector3(-0.55f, y0 + 1.07f, 0), Vector3.one * 0.27f, silver);

            Part(PrimitiveType.Cube, "Neck", t, new Vector3(0, y0 + 2.07f, 0), new Vector3(0.2f, 0.12f, 0.2f), silver);
            Part(PrimitiveType.Sphere, "Helmet", t, new Vector3(0, y0 + 2.32f, 0), Vector3.one * 0.48f, blue);
            Part(PrimitiveType.Cube, "Visor", t, new Vector3(0, y0 + 2.34f, -0.2f), new Vector3(0.36f, 0.1f, 0.1f), visor);
            Part(PrimitiveType.Cube, "Crest", t, new Vector3(0, y0 + 2.58f, 0.02f), new Vector3(0.06f, 0.18f, 0.42f), gold);
            Part(PrimitiveType.Cube, "Cape", t, new Vector3(0, y0 + 1.35f, 0.3f), new Vector3(0.85f, 1.6f, 0.05f), red, new Vector3(8, 0, 0));

            PrefabUtility.SaveAsPrefabAsset(root, StatuePath);
        }
        finally { Object.DestroyImmediate(root); }

        AssetDatabase.SaveAssets();
        Selection.activeObject = AssetDatabase.LoadAssetAtPath<GameObject>(StatuePath);
        Debug.Log("Hero Statue prefab criado: " + StatuePath);
    }
}
#endif
