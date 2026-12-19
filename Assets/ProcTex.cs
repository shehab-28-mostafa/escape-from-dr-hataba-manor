using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

// Shared helpers for the four texture scripts (Room5StorageTextures, Room6BedroomTextures, DoorTextures, CorridorTextures):
// painting tileable textures in code, making materials, laying flat panels, and saving the pictures when you apply
// textures in the editor. It is not a component: there is nothing to add to any object.
// All textures tile seamlessly. u and v run 0..1 (v = 1 is the top / far end).
public static class ProcTex
{
    // With a name, and when used in the editor outside Play mode, the picture is saved as Assets/Generated Textures/<name>.png
    // so the scene keeps it. In Play mode it only lives in memory.
    public static Texture2D Make(int n, System.Func<float, float, Color> paint, string name = null)
    {
        Texture2D tex = new Texture2D(n, n, TextureFormat.RGBA32, true);
        Color32[] px = new Color32[n * n];
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
                px[y * n + x] = paint((x + 0.5f) / n, (y + 0.5f) / n);
        tex.SetPixels32(px);
        tex.wrapMode = TextureWrapMode.Repeat;
        tex.filterMode = FilterMode.Bilinear;
        tex.anisoLevel = 4;
        tex.Apply(true);
        return name == null ? tex : Persist(tex, name);
    }

    public static Texture2D Persist(Texture2D tex, string name)
    {
#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            const string dir = "Assets/Generated Textures";
            if (!AssetDatabase.IsValidFolder(dir)) AssetDatabase.CreateFolder("Assets", "Generated Textures");
            string path = dir + "/" + name + ".png";
            System.IO.File.WriteAllBytes(path, tex.EncodeToPNG());
            AssetDatabase.ImportAsset(path);
            Texture2D saved = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (saved != null)
            {
                Kill(tex);
                return saved;
            }
        }
#endif
        return tex;
    }

    // Destroy works in Play mode, DestroyImmediate in the editor.
    public static void Kill(Object o)
    {
        if (o == null) return;
        if (Application.isPlaying) Object.Destroy(o); else Object.DestroyImmediate(o);
    }

    // Tells the editor the scene changed, so it asks you to save (editor, outside Play mode only).
    public static void MarkDirty()
    {
#if UNITY_EDITOR
        if (!Application.isPlaying) EditorSceneManager.MarkAllScenesDirty();
#endif
    }

#if UNITY_EDITOR
    [MenuItem("Tools/Escape House/Apply ALL Textures (doors, corridor, rooms 5-6)")]
    static void ApplyAll()
    {
        DoorTextures.ApplyInEditor();
        CorridorTextures.ApplyInEditor();
        Room5StorageTextures.ApplyInEditor();
        Room6BedroomTextures.ApplyInEditor();
        Debug.Log("Textures applied. Save the scene (Ctrl+S) to keep them.");
    }
#endif

    // A material that keeps the shader of "source" (so it works in URP or the built-in pipeline).
    public static Material Mat(Material source, Texture2D tex, Color tint, float tileX, float tileY, float offX = 0f, float offY = 0f, float smooth = 0.12f)
    {
        Material m = new Material(source);
        m.color = tint;
        m.mainTexture = tex;
        m.mainTextureScale = new Vector2(tileX, tileY);
        m.mainTextureOffset = new Vector2(offX, offY);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smooth);        // dull, so the flashlight does not shine off it
        if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", smooth);
        if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", 0f);
        return m;
    }

    // A flat panel facing "normal". "up" says which way the top of the texture points. A Quad is seen from its -Z side.
    public static GameObject Panel(Transform parent, string name, Vector3 pos, Vector3 normal, Vector3 up, float width, float height, Material mat)
    {
        GameObject q = GameObject.CreatePrimitive(PrimitiveType.Quad);
        Kill(q.GetComponent<Collider>());
        q.name = name;
        q.transform.SetParent(parent, false);
        q.transform.localPosition = pos;
        q.transform.localRotation = Quaternion.LookRotation(-normal, up);
        q.transform.localScale = new Vector3(width, height, 1f);
        q.GetComponent<Renderer>().sharedMaterial = mat;
        return q;
    }

    // ---------------------------------------------------------------- maths

    // 0 below a, 1 above b, smooth in between (Mathf.SmoothStep works differently, so it is not used here)
    public static float Smooth(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    public static int Mod(int a, int m) { return ((a % m) + m) % m; }

    public static float Hash(int x, int y, int seed)
    {
        unchecked
        {
            int h = x * 374761393 + y * 668265263 + seed * 1442695041;
            h = (h ^ (h >> 13)) * 1274126177;
            return ((h ^ (h >> 16)) & 0xffff) / 65535f;
        }
    }

    // smooth random value that repeats after px cells across and py cells down
    public static float VNoise(float x, float y, int px, int py, int seed)
    {
        int x0 = Mathf.FloorToInt(x), y0 = Mathf.FloorToInt(y);
        float fx = x - x0, fy = y - y0;
        fx = fx * fx * (3f - 2f * fx);
        fy = fy * fy * (3f - 2f * fy);
        int xa = Mod(x0, px), xb = Mod(x0 + 1, px), ya = Mod(y0, py), yb = Mod(y0 + 1, py);
        float top = Mathf.Lerp(Hash(xa, ya, seed), Hash(xb, ya, seed), fx);
        float bottom = Mathf.Lerp(Hash(xa, yb, seed), Hash(xb, yb, seed), fx);
        return Mathf.Lerp(top, bottom, fy);
    }

    // layered noise, 0..1
    public static float Fbm(float u, float v, int cells, int octaves, int seed)
    {
        float sum = 0f, amp = 0.5f, norm = 0f;
        for (int o = 0; o < octaves; o++)
        {
            sum += amp * VNoise(u * cells, v * cells, cells, cells, seed + o * 17);
            norm += amp;
            amp *= 0.5f;
            cells *= 2;
        }
        return sum / norm;
    }

    // thin dark lines where the noise crosses 0.5: cracks
    public static float Crack(float u, float v, int cells, int seed, float width)
    {
        float n = Fbm(u, v, cells, 3, seed);
        return 1f - Smooth(0f, width, Mathf.Abs(n - 0.5f));
    }

    public static Color Grey(float g, float tr, float tg, float tb) { return new Color(g * tr, g * tg, g * tb, 1f); }

    // ---------------------------------------------------------------- painters used by both scripts

    // plain wood with grain, for frames and skirting boards (the tint decides the colour)
    public static Color Wood(float u, float v)
    {
        float warp = 3f * Fbm(u, v, 4, 3, 41);
        float rings = 0.5f + 0.5f * Mathf.Sin(6.2832f * (9f * u + warp));
        float fine = VNoise(u * 64f, v * 4f, 64, 4, 42);
        float g = 0.58f + 0.22f * rings + 0.16f * fine;
        g *= 1f - 0.35f * Smooth(0.6f, 0.75f, Fbm(u, v, 4, 3, 43));
        float scratch = 1f - Smooth(0f, 0.012f, Mathf.Abs(VNoise(u * 6f, v * 70f, 6, 70, 44) - 0.5f));
        g *= 1f - 0.25f * scratch;
        return Grey(g, 1f, 0.97f, 0.92f);
    }
}
