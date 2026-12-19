using System.Collections;
using UnityEngine;

// Room 5 (the storage room): adds textures. Everything is painted in code (no image files needed).
// It runs by itself when you press Play, after Room5Builder has made the room:
//   - dirty concrete floor, stained and mouldy plaster walls, a water-damaged ceiling (flat panels laid just in front of the real surfaces)
//   - wood grain on the crates, planks and tables, corrugated cardboard on the boxes, rusty metal on the shelves, chains and barrels,
//     dried blood, yellowed paper and stained plastic on the hanging bags
// It does not change Room5Builder, so rebuilding the room never loses your edits to either script.
// It also works in the editor, without pressing Play: build the room, then use the menu Tools > Escape House > Apply Room 5 Textures.
// The pictures it paints are saved in Assets/Generated Textures, so the textures stay with the scene (save the scene afterwards).
// To go back to the plain room, rebuild it (Remove + Build in the three-dot menu of its Builder component).
public class Room5StorageTextures : MonoBehaviour
{
    const string SurfacesName = "Room5 Surfaces";

    // Inner faces of Room 5 (x -13..-3, z 4..12, walls 0.25 thick, ceiling at 3.2)
    const float X0 = -12.875f, X1 = -3.125f, Z0 = 4.125f, Z1 = 11.875f, Height = 3.2f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (FindAnyObjectByType<Room5StorageTextures>() == null)
            new GameObject("Room5StorageTextures").AddComponent<Room5StorageTextures>();
    }

    // One frame after Start, so Room5Builder (which builds the room in its Start) is finished.
    IEnumerator Start()
    {
        yield return null;
        Apply();
    }

    [ContextMenu("Apply Room 5 Textures")]
    public void Apply()
    {
        DoApply();
        ProcTex.MarkDirty();
    }

    // Applies the textures in the editor (no Play needed). Same as the menu Tools > Escape House > Apply Room 5 Textures.
    public static void ApplyInEditor()
    {
        GameObject g = new GameObject("tmp_Room5StorageTextures") { hideFlags = HideFlags.HideAndDontSave };
        g.AddComponent<Room5StorageTextures>().Apply();
        ProcTex.Kill(g);
    }
#if UNITY_EDITOR
    [UnityEditor.MenuItem("Tools/Escape House/Apply Room 5 Textures")]
    static void MenuApply() { ApplyInEditor(); }
#endif

    void DoApply()
    {
        GameObject found = GameObject.Find(Room5Builder.RootName);
        if (found == null)
        {
            Debug.LogWarning("Room5StorageTextures: there is no \"" + Room5Builder.RootName + "\" object, so there is nothing to texture.");
            return;
        }
        Transform root = found.transform;
        if (root.Find(SurfacesName) != null) return;                  // already done

        GameObject probe = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Material source = probe.GetComponent<Renderer>().sharedMaterial;
        ProcTex.Kill(probe);

        Texture2D floorTex = Make("Room5_floor", 256, Floor), wallTex = Make("Room5_wall", 256, Wall), ceilTex = Make("Room5_ceil", 256, Ceiling);
        Texture2D woodTex = Make("Room5_wood", 128, Wood), cardTex = Make("Room5_card", 128, Cardboard), metalTex = Make("Room5_metal", 128, Metal);
        Texture2D barrelTex = Make("Room5_barrel", 128, Barrel), bloodTex = Make("Room5_blood", 128, Blood), paperTex = Make("Room5_paper", 128, Paper), bagTex = Make("Room5_bag", 128, Bag);

        // ---- room surfaces: opaque panels 4 mm in front of the real floor, walls and ceiling ----
        Transform s = new GameObject(SurfacesName).transform;
        s.SetParent(root, false);

        float w = X1 - X0, d = Z1 - Z0;
        Panel(s, "Floor", new Vector3((X0 + X1) / 2f, 0.003f, (Z0 + Z1) / 2f), Vector3.up, Vector3.forward, w, d, Mat(source, floorTex, Color.white, w / 2.5f, d / 2.5f));
        Panel(s, "Ceiling", new Vector3((X0 + X1) / 2f, Height - 0.004f, (Z0 + Z1) / 2f), Vector3.down, Vector3.forward, w, d, Mat(source, ceilTex, Color.white, w / 2.5f, d / 2.5f));

        float h = Height;
        Panel(s, "WallW", new Vector3(X0 + 0.004f, h / 2f, (Z0 + Z1) / 2f), Vector3.right, Vector3.up, d, h, Mat(source, wallTex, Color.white, d / h, 1f));
        Panel(s, "WallN", new Vector3((X0 + X1) / 2f, h / 2f, Z1 - 0.004f), Vector3.back, Vector3.up, w, h, Mat(source, wallTex, Color.white, w / h, 1f));
        Panel(s, "WallS", new Vector3((X0 + X1) / 2f, h / 2f, Z0 + 0.004f), Vector3.forward, Vector3.up, w, h, Mat(source, wallTex, Color.white, w / h, 1f));
        // east wall (the hall side) has the doorway at z 7.2..8.8, 2.4 high
        float ex = X1 - 0.004f;
        Panel(s, "WallE1", new Vector3(ex, h / 2f, (Z0 + 7.2f) / 2f), Vector3.left, Vector3.up, 7.2f - Z0, h, Mat(source, wallTex, Color.white, (7.2f - Z0) / h, 1f));
        Panel(s, "WallE2", new Vector3(ex, h / 2f, (8.8f + Z1) / 2f), Vector3.left, Vector3.up, Z1 - 8.8f, h, Mat(source, wallTex, Color.white, (Z1 - 8.8f) / h, 1f));
        Panel(s, "WallE3", new Vector3(ex, (2.4f + h) / 2f, 8f), Vector3.left, Vector3.up, 1.6f, h - 2.4f, Mat(source, wallTex, Color.white, 0.5f, (h - 2.4f) / h, 0f, 2.4f / h));

        // ---- the furniture and clutter ----
        foreach (Renderer r in root.GetComponentsInChildren<Renderer>(true))
        {
            if (r.transform.IsChildOf(s)) continue;
            string n = r.name;
            Texture2D tex = null;
            bool keepTint = true;                                    // multiply by the colour the builder gave it

            if (Is(n, "Workbench", "OldTable", "Crate", "TippedCrate", "Plank")) tex = woodTex;
            else if (Is(n, "Box")) tex = cardTex;
            else if (Is(n, "Paper", "Note_")) tex = paperTex;
            else if (Is(n, "Bag")) tex = bagTex;
            else if (Is(n, "ShelfPost", "ShelfBoard", "Link", "Hook")) { tex = metalTex; keepTint = false; }
            else if (Is(n, "Barrel")) { tex = barrelTex; keepTint = false; }
            else if (Is(n, "Blood")) { tex = bloodTex; keepTint = false; }
            if (tex == null) continue;

            Vector3 sc = r.transform.lossyScale;
            float tx = Mathf.Max(1f, Mathf.Max(sc.x, sc.z) / 0.8f), ty = Mathf.Max(1f, sc.y / 0.8f);
            Color tint = keepTint ? r.sharedMaterial.color : new Color(0.85f, 0.85f, 0.85f);
            r.sharedMaterial = Mat(r.sharedMaterial, tex, tint, tx, ty);
        }
    }

    static bool Is(string name, params string[] starts)
    {
        foreach (string st in starts) if (name.StartsWith(st)) return true;
        return false;
    }

    // A flat panel facing "normal". "up" says which way the top of the texture points.
    static void Panel(Transform parent, string name, Vector3 pos, Vector3 normal, Vector3 up, float width, float height, Material mat)
    {
        GameObject q = GameObject.CreatePrimitive(PrimitiveType.Quad);
        ProcTex.Kill(q.GetComponent<Collider>());
        q.name = name;
        q.transform.SetParent(parent, false);
        q.transform.localPosition = pos;
        q.transform.localRotation = Quaternion.LookRotation(-normal, up);          // a Quad is seen from its -Z side
        q.transform.localScale = new Vector3(width, height, 1f);
        q.GetComponent<Renderer>().sharedMaterial = mat;
    }

    static Material Mat(Material source, Texture2D tex, Color tint, float tileX, float tileY, float offX = 0f, float offY = 0f)
    {
        Material m = new Material(source);
        m.color = tint;
        m.mainTexture = tex;
        m.mainTextureScale = new Vector2(tileX, tileY);
        m.mainTextureOffset = new Vector2(offX, offY);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.12f);        // dull, so the flashlight does not shine off it
        if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", 0.12f);
        if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", 0f);
        return m;
    }

    // ------------------------------------------------------------------ texture painting
    // All textures tile seamlessly. u and v run 0..1 (v = 1 is the top / far end).

    static Texture2D Make(string name, int n, System.Func<float, float, Color> paint)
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
        return ProcTex.Persist(tex, name);
    }

    // 0 below a, 1 above b, smooth in between (Mathf.SmoothStep works differently, so it is not used here)
    static float Smooth(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    static int Mod(int a, int m) { return ((a % m) + m) % m; }

    static float Hash(int x, int y, int seed)
    {
        unchecked
        {
            int h = x * 374761393 + y * 668265263 + seed * 1442695041;
            h = (h ^ (h >> 13)) * 1274126177;
            return ((h ^ (h >> 16)) & 0xffff) / 65535f;
        }
    }

    // smooth random value that repeats after px cells across and py cells down
    static float VNoise(float x, float y, int px, int py, int seed)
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
    static float Fbm(float u, float v, int cells, int octaves, int seed)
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
    static float Crack(float u, float v, int cells, int seed, float width)
    {
        float n = Fbm(u, v, cells, 3, seed);
        return 1f - Smooth(0f, width, Mathf.Abs(n - 0.5f));
    }

    static Color Floor(float u, float v)
    {
        float g = 0.30f + 0.30f * Fbm(u, v, 6, 4, 1);
        float su = Mathf.Repeat(u * 2f, 1f), sv = Mathf.Repeat(v * 2f, 1f);                 // 2 x 2 slabs
        float edge = Mathf.Min(Mathf.Min(su, 1f - su), Mathf.Min(sv, 1f - sv));
        g *= Mathf.Lerp(0.35f, 1f, Smooth(0f, 0.05f, edge));                      // dark seams, grimy near them
        g *= 1f - 0.5f * Crack(u, v, 4, 5, 0.03f);
        float stain = Smooth(0.55f, 0.70f, Fbm(u, v, 3, 3, 9));
        g *= 1f - 0.55f * stain;                                                            // oil and damp patches
        return new Color(g * 1.0f, g * 0.97f, g * 0.90f, 1f);
    }

    static Color Wall(float u, float v)
    {
        float baseV = 0.50f + 0.25f * Fbm(u, v, 5, 4, 2);
        Color c = new Color(baseV * 1.0f, baseV * 0.96f, baseV * 0.82f);                    // old plaster
        float streak = VNoise(u * 22f, v * 2f, 22, 2, 3);                                   // vertical water streaks
        float top = Smooth(0.25f, 1f, v);
        c = Color.Lerp(c, new Color(0.22f, 0.16f, 0.09f), top * Smooth(0.45f, 0.8f, streak) * 0.75f);
        float mould = Fbm(u, v, 5, 4, 7) * (1f - v);                                        // black-green mould near the floor
        c = Color.Lerp(c, new Color(0.07f, 0.10f, 0.06f), Smooth(0.30f, 0.42f, mould));
        float peel = Smooth(0.66f, 0.70f, Fbm(u, v, 4, 3, 33));                   // peeling paint
        c = Color.Lerp(c, new Color(0.60f, 0.54f, 0.44f), peel * 0.8f);
        float grime = Mathf.Lerp(0.55f, 1f, Smooth(0f, 0.35f, v));                // dirtier towards the floor
        c *= grime * (1f - 0.7f * Crack(u, v, 3, 11, 0.02f));
        c.a = 1f;
        return c;
    }

    static Color Ceiling(float u, float v)
    {
        float g = 0.36f + 0.20f * Fbm(u, v, 5, 4, 4);
        Color c = new Color(g, g * 0.95f, g * 0.82f);
        float stain = Fbm(u, v, 3, 3, 12);
        c = Color.Lerp(c, new Color(0.30f, 0.20f, 0.10f), Smooth(0.5f, 0.62f, stain) * 0.8f);   // water damage
        float ring = 1f - Smooth(0f, 0.025f, Mathf.Abs(stain - 0.56f));
        c *= 1f - 0.45f * ring;                                                                         // dark tide-marks
        c *= 1f - 0.7f * Crack(u, v, 4, 14, 0.02f);
        c.a = 1f;
        return c;
    }

    static Color Wood(float u, float v)
    {
        float grain = VNoise(u * 18f, v * 2f, 18, 2, 21);
        float fine = VNoise(u * 60f, v * 4f, 60, 4, 22);
        float g = 0.62f + 0.30f * grain + 0.12f * fine;
        float dk = Mathf.Sqrt((u - 0.35f) * (u - 0.35f) + (v - 0.6f) * (v - 0.6f));            // a knot
        g *= 1f - 0.45f * (1f - Smooth(0.03f, 0.10f, dk)) * Smooth(0.0f, 0.04f, Mathf.Abs(dk - 0.05f) + 0.02f);
        g *= 1f - 0.4f * Smooth(0.6f, 0.75f, Fbm(u, v, 4, 3, 23));                   // damp stains
        return new Color(g, g * 0.97f, g * 0.9f, 1f);
    }

    static Color Cardboard(float u, float v)
    {
        float g = 0.88f - 0.07f * Mathf.Abs(Mathf.Sin(u * 62f + 3f * VNoise(u * 8f, v * 8f, 8, 8, 31)));   // corrugation
        g += 0.06f * (VNoise(u * 40f, v * 40f, 40, 40, 32) - 0.5f);
        if (Mathf.Abs(v - 0.5f) < 0.035f) g = 0.72f;                                                       // packing tape
        g *= 1f - 0.45f * Smooth(0.58f, 0.72f, Fbm(u, v, 4, 3, 33));                             // water stains
        float mould = Smooth(0.78f, 0.82f, VNoise(u * 14f, v * 14f, 14, 14, 34));
        return new Color(g * (1f - 0.35f * mould), g * (1f - 0.1f * mould), g * (1f - 0.4f * mould), 1f);
    }

    static Color Rust(float u, float v, int seed)
    {
        Color steel = new Color(0.36f, 0.37f, 0.39f);
        Color rust = new Color(0.46f, 0.20f, 0.07f);
        float r = Fbm(u, v, 5, 4, seed);
        float streaks = VNoise(u * 30f, v * 2f, 30, 2, seed + 5);
        float amount = Mathf.Clamp01(Smooth(0.42f, 0.68f, r) + 0.35f * Smooth(0.5f, 0.9f, streaks) * (1f - v));
        Color c = Color.Lerp(steel, rust, amount);
        float pit = Smooth(0.78f, 0.84f, VNoise(u * 36f, v * 36f, 36, 36, seed + 9));
        c *= 1f - 0.5f * pit;
        c.a = 1f;
        return c;
    }

    static Color Metal(float u, float v) { return Rust(u, v, 41); }

    static Color Barrel(float u, float v)
    {
        Color c = Rust(u, v, 51);
        float rib = Mathf.Min(Mathf.Abs(v - 0.2f), Mathf.Min(Mathf.Abs(v - 0.5f), Mathf.Abs(v - 0.8f)));
        c *= 0.55f + 0.45f * Smooth(0.0f, 0.03f, rib);                                // dark ribs
        c = Color.Lerp(c, new Color(0.05f, 0.06f, 0.04f), 0.5f * Smooth(0.6f, 0.9f, v) * Fbm(u, v, 6, 3, 52));   // grime at the top
        c.a = 1f;
        return c;
    }

    static Color Blood(float u, float v)
    {
        float n = Fbm(u, v, 5, 4, 61);
        float g = 0.55f + 0.9f * n;
        return new Color(0.42f * g, 0.025f * g, 0.02f * g, 1f);
    }

    static Color Paper(float u, float v)
    {
        float g = 0.90f + 0.08f * (Fbm(u, v, 8, 3, 71) - 0.5f);
        float line = Mathf.Abs(Mathf.Repeat(v * 12f, 1f) - 0.5f) < 0.07f ? 1f : 0f;                // rows of handwriting
        float gaps = Smooth(0.35f, 0.5f, VNoise(u * 10f, v * 12f, 10, 12, 72));
        g *= 1f - 0.55f * line * gaps * Smooth(0.05f, 0.1f, Mathf.Min(u, 1f - u));
        float stain = Smooth(0.55f, 0.7f, Fbm(u, v, 3, 3, 73));
        return new Color(g * (1f - 0.35f * stain), g * (1f - 0.5f * stain), g * (1f - 0.75f * stain), 1f);
    }

    static Color Bag(float u, float v)
    {
        float g = 0.80f + 0.10f * (Fbm(u, v, 6, 3, 81) - 0.5f);
        g *= 1f - 0.35f * Crack(u, v, 5, 82, 0.05f);                                               // creases in the plastic
        Color c = new Color(g, g, g * 0.92f);
        float stain = Smooth(0.45f, 0.62f, Fbm(u, v, 4, 3, 83)) * (1f - v * 0.5f);
        c = Color.Lerp(c, new Color(0.45f, 0.18f, 0.12f), 0.65f * stain);                           // dark stains
        c.a = 1f;
        return c;
    }
}
