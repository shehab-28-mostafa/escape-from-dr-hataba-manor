using System.Collections;
using UnityEngine;

// Room 6 (the bedroom): adds textures. Everything is painted in code (no image files needed).
// It runs by itself when you press Play, after Room6Builder has made the room:
//   - dark hardwood floor, striped wallpaper over wood panelling with a chair rail, a stained plaster ceiling
//     (flat panels laid just in front of the real surfaces)
//   - wood grain on the furniture, brass on the knobs and straps, ticking on the mattress, a quilted blanket, linen pillows,
//     velvet curtains, a woven rug, teddy-bear fur, book covers, yellowed paper, a spotted cracked mirror and two old pictures
// It does not change Room6Builder, so rebuilding the room never loses your edits to either script.
// It also works in the editor, without pressing Play: build the room, then use the menu Tools > Escape House > Apply Room 6 Textures.
// The pictures it paints are saved in Assets/Generated Textures, so the textures stay with the scene (save the scene afterwards).
// To go back to the plain room, rebuild it (Remove + Build in the three-dot menu of its Builder component).
public class Room6BedroomTextures : MonoBehaviour
{
    const string SurfacesName = "Room6 Surfaces";

    // Inner faces of Room 6 (x 3..13, z 4..12, walls 0.25 thick, ceiling at 3.2)
    const float X0 = 3.125f, X1 = 12.875f, Z0 = 4.125f, Z1 = 11.875f, Height = 3.2f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (FindAnyObjectByType<Room6BedroomTextures>() == null)
            new GameObject("Room6BedroomTextures").AddComponent<Room6BedroomTextures>();
    }

    // One frame after Start, so Room6Builder (which builds the room in its Start) is finished.
    IEnumerator Start()
    {
        yield return null;
        Apply();
    }

    [ContextMenu("Apply Room 6 Textures")]
    public void Apply()
    {
        DoApply();
        ProcTex.MarkDirty();
    }

    // Applies the textures in the editor (no Play needed). Same as the menu Tools > Escape House > Apply Room 6 Textures.
    public static void ApplyInEditor()
    {
        GameObject g = new GameObject("tmp_Room6BedroomTextures") { hideFlags = HideFlags.HideAndDontSave };
        g.AddComponent<Room6BedroomTextures>().Apply();
        ProcTex.Kill(g);
    }
#if UNITY_EDITOR
    [UnityEditor.MenuItem("Tools/Escape House/Apply Room 6 Textures")]
    static void MenuApply() { ApplyInEditor(); }
#endif

    void DoApply()
    {
        GameObject found = GameObject.Find(Room6Builder.RootName);
        if (found == null)
        {
            Debug.LogWarning("Room6BedroomTextures: there is no \"" + Room6Builder.RootName + "\" object, so there is nothing to texture.");
            return;
        }
        Transform root = found.transform;
        if (root.Find(SurfacesName) != null) return;                  // already done

        GameObject probe = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Material source = probe.GetComponent<Renderer>().sharedMaterial;
        ProcTex.Kill(probe);

        Texture2D floorTex = Make("Room6_floor", 256, Floor), wallTex = Make("Room6_wall", 256, Wall), ceilTex = Make("Room6_ceil", 256, Ceiling);
        Texture2D woodTex = Make("Room6_wood", 128, Wood), brassTex = Make("Room6_brass", 64, Brass), steelTex = Make("Room6_steel", 128, Steel);
        Texture2D mattressTex = Make("Room6_mattress", 128, Mattress), blanketTex = Make("Room6_blanket", 128, Blanket), pillowTex = Make("Room6_pillow", 128, Pillow);
        Texture2D curtainTex = Make("Room6_curtain", 128, Curtain), rugTex = Make("Room6_rug", 256, Rug), furTex = Make("Room6_fur", 64, Fur), bookTex = Make("Room6_book", 64, Book);
        Texture2D paperTex = Make("Room6_paper", 128, Paper), mirrorTex = Make("Room6_mirror", 128, Mirror);
        Texture2D portraitTex = Make("Room6_portrait", 128, Portrait), landscapeTex = Make("Room6_landscape", 128, Landscape);

        // ---- room surfaces: opaque panels 4 mm in front of the real floor, walls and ceiling ----
        Transform s = new GameObject(SurfacesName).transform;
        s.SetParent(root, false);

        float w = X1 - X0, d = Z1 - Z0, h = Height;
        Panel(s, "Floor", new Vector3((X0 + X1) / 2f, 0.003f, (Z0 + Z1) / 2f), Vector3.up, Vector3.forward, w, d, Mat(source, floorTex, Color.white, w / 2.5f, d / 2.5f, 0f, 0f, 0.28f));
        Panel(s, "Ceiling", new Vector3((X0 + X1) / 2f, h - 0.004f, (Z0 + Z1) / 2f), Vector3.down, Vector3.forward, w, d, Mat(source, ceilTex, Color.white, w / 2.5f, d / 2.5f));

        Panel(s, "WallE", new Vector3(X1 - 0.004f, h / 2f, (Z0 + Z1) / 2f), Vector3.left, Vector3.up, d, h, Mat(source, wallTex, Color.white, d / h, 1f));
        Panel(s, "WallN", new Vector3((X0 + X1) / 2f, h / 2f, Z1 - 0.004f), Vector3.back, Vector3.up, w, h, Mat(source, wallTex, Color.white, w / h, 1f));
        Panel(s, "WallS", new Vector3((X0 + X1) / 2f, h / 2f, Z0 + 0.004f), Vector3.forward, Vector3.up, w, h, Mat(source, wallTex, Color.white, w / h, 1f));
        // west wall (the hall side) has the doorway at z 7.2..8.8, 2.4 high
        float wx = X0 + 0.004f;
        Panel(s, "WallW1", new Vector3(wx, h / 2f, (Z0 + 7.2f) / 2f), Vector3.right, Vector3.up, 7.2f - Z0, h, Mat(source, wallTex, Color.white, (7.2f - Z0) / h, 1f));
        Panel(s, "WallW2", new Vector3(wx, h / 2f, (8.8f + Z1) / 2f), Vector3.right, Vector3.up, Z1 - 8.8f, h, Mat(source, wallTex, Color.white, (Z1 - 8.8f) / h, 1f));
        Panel(s, "WallW3", new Vector3(wx, (2.4f + h) / 2f, 8f), Vector3.right, Vector3.up, 1.6f, h - 2.4f,
              Mat(source, wallTex, Color.white, 0.5f, (h - 2.4f) / h, 0f, 2.4f / h));

        // ---- the furniture and decoration ----
        foreach (Renderer r in root.GetComponentsInChildren<Renderer>(true))
        {
            if (r.transform.IsChildOf(s)) continue;
            string n = r.name;
            Texture2D tex = null;
            bool keepTint = true;                                    // multiply by the colour the builder gave it
            float tile = 0.8f;                                       // metres per texture repeat
            float smooth = 0.12f;

            if (Is(n, "ChestLock", "WardrobeInside", "TeddyEye", "TeddyNose")) continue;      // keep their plain colours
            else if (Is(n, "ChestBand", "WardrobeHandle", "DresserKnob", "NightstandKnob", "CurtainRod")) { tex = brassTex; smooth = 0.35f; }
            else if (Is(n, "LeverPlate", "SwitchBoxBack")) { tex = steelTex; keepTint = false; }
            else if (Is(n, "BedBase", "BedHead", "BedPost", "BedFoot", "BedLeg", "Nightstand", "Dresser", "Wardrobe", "Chest", "Bookshelf",
                            "Baseboard", "WindowFrame", "WindowSill", "PictureFrame", "MirrorFrame")) tex = woodTex;
            else if (Is(n, "Mattress")) { tex = mattressTex; tile = 0.8f; }
            else if (Is(n, "Blanket")) { tex = blanketTex; tile = 1.0f; }
            else if (Is(n, "Pillow")) { tex = pillowTex; tile = 0.6f; }
            else if (Is(n, "Curtain")) { tex = curtainTex; tile = 0.8f; }
            else if (Is(n, "Rug")) { tex = rugTex; keepTint = false; tile = 0f; }                // exactly one repeat
            else if (Is(n, "Teddy")) { tex = furTex; tile = 0.3f; }
            else if (Is(n, "BookItem")) { tex = bookTex; tile = 0.25f; }
            else if (Is(n, "Note_")) { tex = paperTex; }
            else if (Is(n, "MirrorGlass")) { tex = mirrorTex; keepTint = false; tile = 0f; smooth = 0.85f; }
            else if (Is(n, "PictureCanvas_Landscape")) { tex = landscapeTex; keepTint = false; tile = 0f; }
            else if (Is(n, "PictureCanvas_Portrait")) { tex = portraitTex; keepTint = false; tile = 0f; }
            if (tex == null) continue;

            Vector3 sc = r.transform.lossyScale;
            float tx = 1f, ty = 1f;
            if (tile > 0f)
            {
                tx = Mathf.Max(1f, Mathf.Max(sc.x, sc.z) / tile);
                ty = Mathf.Max(1f, sc.y / tile);
            }
            Color tint = keepTint ? r.sharedMaterial.color : new Color(0.92f, 0.92f, 0.92f);
            r.sharedMaterial = Mat(r.sharedMaterial, tex, tint, tx, ty, 0f, 0f, smooth);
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

    static Material Mat(Material source, Texture2D tex, Color tint, float tileX, float tileY, float offX = 0f, float offY = 0f, float smooth = 0.12f)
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

    static Color Grey(float g, float tr, float tg, float tb) { return new Color(g * tr, g * tg, g * tb, 1f); }

    // ---------------------------------------------------------------- surfaces

    // dark hardwood boards that run along the room (v), 8 boards per repeat
    static Color Floor(float u, float v)
    {
        float fu = u * 8f;
        int pi = Mathf.FloorToInt(fu);
        float pu = fu - pi;
        float fv = v * 3f + Hash(pi, 1, 7) * 3f;                                 // each board has its own joints
        int sj = Mathf.FloorToInt(fv);
        float pv = fv - sj;
        float tone = 0.78f + 0.40f * Hash(pi, Mod(sj, 3), 9);

        float grain = VNoise(u * 96f, v * 4f, 96, 4, 11);
        float fine = VNoise(u * 200f, v * 10f, 200, 10, 12);
        float g = tone * (0.68f + 0.30f * grain + 0.10f * fine);

        g *= Mathf.Lerp(0.22f, 1f, Smooth(0f, 0.06f, Mathf.Min(pu, 1f - pu)));   // gaps between boards
        g *= Mathf.Lerp(0.30f, 1f, Smooth(0f, 0.02f, pv));                       // end joints
        g = Mathf.Lerp(g, 0.62f, 0.35f * Smooth(0.55f, 0.75f, Fbm(u, v, 4, 4, 13)));    // dust and scuffs
        g *= 1f - 0.5f * Smooth(0.62f, 0.74f, Fbm(u, v, 3, 3, 14));                       // old stains
        return Grey(g, 0.46f, 0.30f, 0.18f);
    }

    // wood panelling below the chair rail, striped wallpaper above it
    static Color Wall(float u, float v)
    {
        const float rail = 0.34f;                                                // 1.09 m
        Color c;

        if (v < rail)
        {
            float pu = Mathf.Repeat(u * 4f, 1f), pv = v / rail;                  // 4 panels per repeat
            float edge = Mathf.Min(Mathf.Min(pu, 1f - pu) * 0.8f, Mathf.Min(pv, 1f - pv) * 1.09f);   // distance to the panel edge in metres
            float grain = VNoise(u * 48f, v * 6f, 48, 6, 21);
            float g = 0.62f + 0.38f * grain;
            if (edge < 0.015f) g *= 0.35f;                                       // groove
            else if (edge < 0.075f) g *= 1.0f;                                   // raised frame
            else g *= 0.78f + 0.2f * Smooth(0.075f, 0.12f, edge);                // recessed middle
            g *= 1f - 0.45f * Smooth(0.55f, 0.72f, Fbm(u, v, 4, 3, 22));         // damp
            c = Grey(g, 0.36f, 0.24f, 0.15f);
        }
        else if (v < rail + 0.022f)
        {
            float g = 0.85f + 0.15f * VNoise(u * 48f, v * 6f, 48, 6, 23);       // chair rail
            c = Grey(g, 0.46f, 0.32f, 0.20f);
        }
        else
        {
            float s = Mathf.Repeat(u * 12f, 1f);
            int k = Mod(Mathf.FloorToInt(u * 12f), 2);
            Color cream = new Color(0.62f, 0.55f, 0.42f);
            Color rose = new Color(0.42f, 0.27f, 0.27f);
            c = k == 0 ? cream : rose;
            c *= 0.9f + 0.2f * VNoise(u * 140f, v * 140f, 140, 140, 24);          // paper fibre

            float dv = Mathf.Repeat(v * 13f, 1f);
            float diamond = Mathf.Abs(s - 0.5f) * 2f + Mathf.Abs(dv - 0.5f) * 2f;   // small diamonds
            if (diamond < 0.5f) c = Color.Lerp(c, k == 0 ? new Color(0.40f, 0.20f, 0.20f) : new Color(0.62f, 0.52f, 0.36f), 0.65f);
            if (s < 0.025f || s > 0.975f) c = Color.Lerp(c, new Color(0.60f, 0.48f, 0.22f), 0.7f);    // gold pinstripe

            float up = Smooth(rail, 1f, v);
            float streak = VNoise(u * 24f, v * 2f, 24, 2, 25);
            c = Color.Lerp(c, new Color(0.20f, 0.14f, 0.08f), up * Smooth(0.5f, 0.85f, streak) * 0.7f);         // water streaks from the ceiling
            c = Color.Lerp(c, new Color(0.07f, 0.09f, 0.06f), Smooth(0.52f, 0.60f, Fbm(u, v, 5, 4, 26)) * Smooth(0.6f, 0.95f, v) * 0.9f);   // mould up high
            c = Color.Lerp(c, new Color(0.55f, 0.50f, 0.42f), Smooth(0.74f, 0.77f, Fbm(u, v, 4, 3, 27)) * 0.8f);   // peeling paper shows plaster
            c *= 1f - 0.45f * Crack(u, v, 3, 28, 0.006f);
            c *= Mathf.Lerp(1f, 0.6f, Smooth(0.85f, 1f, v));                   // darker near the ceiling
        }
        c.a = 1f;
        return c;
    }

    static Color Ceiling(float u, float v)
    {
        float g = 0.62f + 0.14f * Fbm(u, v, 5, 4, 31);
        Color c = new Color(g, g * 0.96f, g * 0.86f);
        float stain = Fbm(u, v, 3, 3, 36);
        c = Color.Lerp(c, new Color(0.40f, 0.29f, 0.15f), Smooth(0.64f, 0.70f, stain) * 0.75f);               // water damage
        c *= 1f - 0.35f * (1f - Smooth(0f, 0.012f, Mathf.Abs(stain - 0.66f)));                             // tide-marks
        c *= 1f - 0.45f * Crack(u, v, 4, 33, 0.006f);
        c.a = 1f;
        return c;
    }

    // ---------------------------------------------------------------- objects

    static Color Wood(float u, float v)
    {
        float warp = 3f * Fbm(u, v, 4, 3, 41);
        float rings = 0.5f + 0.5f * Mathf.Sin(6.2832f * (9f * u + warp));
        float fine = VNoise(u * 64f, v * 4f, 64, 4, 42);
        float g = 0.58f + 0.22f * rings + 0.16f * fine;
        g *= 1f - 0.35f * Smooth(0.6f, 0.75f, Fbm(u, v, 4, 3, 43));                          // wear and damp
        float scratch = 1f - Smooth(0f, 0.012f, Mathf.Abs(VNoise(u * 6f, v * 70f, 6, 70, 44) - 0.5f));
        g *= 1f - 0.25f * scratch;
        return Grey(g, 1f, 0.97f, 0.92f);
    }

    static Color Brass(float u, float v)
    {
        float g = 0.78f + 0.22f * Fbm(u, v, 4, 3, 51);
        g *= 1f - 0.5f * Smooth(0.62f, 0.78f, Fbm(u, v, 6, 3, 52));                          // tarnish
        return Grey(g, 1f, 0.97f, 0.9f);
    }

    static Color Steel(float u, float v)
    {
        float g = 0.5f + 0.2f * Fbm(u, v, 4, 3, 61);
        g *= 1f - 0.5f * (1f - Smooth(0f, 0.03f, Mathf.Abs(VNoise(u * 40f, v * 3f, 40, 3, 62) - 0.5f)));      // brushed scratches
        Color c = new Color(g * 0.95f, g, g * 1.04f);
        c = Color.Lerp(c, new Color(0.40f, 0.20f, 0.08f), Smooth(0.66f, 0.8f, Fbm(u, v, 5, 4, 63)) * 0.8f);   // rust blooms
        c.a = 1f;
        return c;
    }

    static Color Mattress(float u, float v)
    {
        float s = Mathf.Repeat(u * 10f, 1f);
        Color c = new Color(0.88f, 0.84f, 0.74f);
        if (s < 0.14f) c = Color.Lerp(c, new Color(0.45f, 0.52f, 0.62f), 0.8f);       // ticking stripes
        c *= 0.92f + 0.12f * VNoise(u * 90f, v * 90f, 90, 90, 71);                    // weave
        c = Color.Lerp(c, new Color(0.62f, 0.50f, 0.28f), Smooth(0.55f, 0.72f, Fbm(u, v, 3, 4, 72)) * 0.75f);   // yellow stains
        c = Color.Lerp(c, new Color(0.26f, 0.14f, 0.10f), Smooth(0.74f, 0.78f, Fbm(u, v, 4, 3, 73)) * 0.7f);    // dark patch
        c.a = 1f;
        return c;
    }

    static Color Blanket(float u, float v)
    {
        float a = Mathf.Abs(Mathf.Repeat(u * 6f + v * 6f, 1f) - 0.5f);
        float b = Mathf.Abs(Mathf.Repeat(u * 6f - v * 6f, 1f) - 0.5f);
        float m = Mathf.Max(a, b);
        float stitch = Smooth(0.43f, 0.5f, m);                                               // lines of the quilting
        float puff = 0.95f + 0.5f * (0.5f - m);
        float g = puff * (0.88f + 0.16f * VNoise(u * 100f, v * 100f, 100, 100, 81));
        g *= 1f - 0.4f * stitch;
        g *= 1f - 0.3f * Smooth(0.58f, 0.72f, Fbm(u, v, 3, 4, 82));                          // faded and stained
        g *= 1f - 0.3f * Crack(u, v, 5, 83, 0.04f);                                            // creases
        return Grey(g, 1f, 1f, 1f);
    }

    static Color Pillow(float u, float v)
    {
        float g = 0.88f + 0.12f * VNoise(u * 80f, v * 80f, 80, 80, 91);
        g *= 1f - 0.3f * Crack(u, v, 6, 92, 0.05f);
        Color c = new Color(g, g * 0.98f, g * 0.9f);
        c = Color.Lerp(c, new Color(0.55f, 0.42f, 0.2f), Smooth(0.58f, 0.74f, Fbm(u, v, 3, 3, 93)) * 0.7f);
        c.a = 1f;
        return c;
    }

    static Color Curtain(float u, float v)
    {
        float warp = 0.4f * Fbm(u, v, 4, 3, 101);
        float fold = 0.5f + 0.5f * Mathf.Sin(6.2832f * (7f * u + warp));
        float g = 0.45f + 0.5f * fold;
        g *= 0.92f + 0.16f * VNoise(u * 120f, v * 120f, 120, 120, 102);
        g *= 1f - 0.5f * Smooth(0.6f, 0.75f, Fbm(u, v, 4, 3, 103)) * Smooth(0f, 0.6f, 1f - v);      // grime near the bottom
        g *= 1f - 0.8f * Smooth(0.9f, 0.93f, VNoise(u * 14f, v * 14f, 14, 14, 104));                // moth holes
        return Grey(g, 1f, 1f, 1f);
    }

    // woven rug: red field, dark blue border, cream trim, a diamond in the middle. One repeat covers the whole rug.
    static Color Rug(float u, float v)
    {
        float edge = Mathf.Min(Mathf.Min(u, 1f - u), Mathf.Min(v, 1f - v));
        Color red = new Color(0.46f, 0.10f, 0.10f), blue = new Color(0.10f, 0.13f, 0.26f), cream = new Color(0.72f, 0.64f, 0.46f);
        Color c = red;
        if (edge < 0.035f) c = cream;                                                    // fringe side
        else if (edge < 0.045f) c = blue;
        else if (edge < 0.10f) c = blue;
        else if (edge < 0.115f) c = cream;
        else if (edge < 0.17f)
        {
            float t = Mathf.Repeat((u + v) * 24f, 1f);                                    // zig-zag band
            c = Mathf.Abs(t - 0.5f) < 0.25f ? cream : red;
        }
        else
        {
            float d = Mathf.Abs(u - 0.5f) * 1.45f + Mathf.Abs(v - 0.5f) * 2f;               // diamond medallion (the rug is not square)
            if (d < 0.30f) c = blue;
            if (d < 0.22f) c = cream;
            if (d < 0.13f) c = red;
        }
        c *= 0.82f + 0.3f * VNoise(u * 160f, v * 160f, 160, 160, 111);                    // wool
        c *= 1f - 0.4f * Smooth(0.55f, 0.75f, Fbm(u, v, 3, 4, 112));                      // worn
        c = Color.Lerp(c, new Color(0.14f, 0.07f, 0.04f), Smooth(0.72f, 0.76f, Fbm(u, v, 4, 3, 113)) * 0.8f);   // stains
        c.a = 1f;
        return c;
    }

    static Color Fur(float u, float v)
    {
        float g = 0.7f + 0.3f * VNoise(u * 40f, v * 40f, 40, 40, 121) + 0.1f * VNoise(u * 18f, v * 18f, 18, 18, 122);
        g *= 1f - 0.45f * Smooth(0.6f, 0.75f, Fbm(u, v, 3, 3, 123));                      // grubby patches
        return Grey(g, 1f, 1f, 1f);
    }

    static Color Book(float u, float v)
    {
        float g = 0.78f + 0.18f * VNoise(u * 50f, v * 50f, 50, 50, 131);
        if (Mathf.Abs(v - 0.14f) < 0.025f || Mathf.Abs(v - 0.86f) < 0.025f || Mathf.Abs(v - 0.2f) < 0.01f || Mathf.Abs(v - 0.8f) < 0.01f)
            return Grey(1.15f, 1f, 0.85f, 0.45f);                                          // gold bands
        if (v > 0.38f && v < 0.62f && u > 0.2f && u < 0.8f) return Grey(1.1f, 0.95f, 0.88f, 0.7f);   // title label
        g *= 1f - 0.35f * Smooth(0.6f, 0.74f, Fbm(u, v, 3, 3, 132));
        return Grey(g, 1f, 1f, 1f);
    }

    static Color Paper(float u, float v)
    {
        float g = 0.90f + 0.08f * (Fbm(u, v, 8, 3, 141) - 0.5f);
        float line = Mathf.Abs(Mathf.Repeat(v * 12f, 1f) - 0.5f) < 0.07f ? 1f : 0f;          // rows of handwriting
        float gaps = Smooth(0.35f, 0.5f, VNoise(u * 10f, v * 12f, 10, 12, 142));
        g *= 1f - 0.55f * line * gaps * Smooth(0.05f, 0.1f, Mathf.Min(u, 1f - u));
        float stain = Smooth(0.55f, 0.7f, Fbm(u, v, 3, 3, 143));
        return new Color(g * (1f - 0.35f * stain), g * (1f - 0.5f * stain), g * (1f - 0.75f * stain), 1f);
    }

    // old silvered glass: dark, spotted at the edges, one crack and a pale streak
    static Color Mirror(float u, float v)
    {
        float g = 0.46f + 0.14f * Fbm(u, v, 4, 3, 151);
        float edge = Mathf.Min(Mathf.Min(u, 1f - u), Mathf.Min(v, 1f - v));
        g *= 1f - 0.7f * Smooth(0.14f, 0f, edge) * Smooth(0.45f, 0.7f, Fbm(u, v, 6, 4, 152));    // black spots creeping in from the frame
        float diag = Mathf.Abs((u + v) - 0.9f);
        g += 0.16f * (1f - Smooth(0f, 0.07f, diag));                                          // reflection streak
        float dx = u - 0.62f, dy = v - 0.58f;
        float ang = Mathf.Atan2(dy, dx), r = Mathf.Sqrt(dx * dx + dy * dy);
        float spoke = Mathf.Abs(Mathf.Sin(ang * 3.5f + 0.7f * VNoise(r * 14f, 0f, 14, 1, 153)));
        if (spoke < 0.05f && r < 0.4f) g *= 0.35f;                                            // crack radiating from an impact
        if (r < 0.2f) g *= 1f - 0.6f * (1f - Smooth(0f, 0.03f, Mathf.Abs(r - 0.12f)));       // ring around the impact
        return Grey(g, 0.92f, 0.98f, 1.02f);
    }

    // sepia portrait of a figure whose face has been scratched out
    static Color Portrait(float u, float v)
    {
        float vig = Mathf.Sqrt((u - 0.5f) * (u - 0.5f) + (v - 0.5f) * (v - 0.5f));
        float bg = 0.34f - 0.22f * Smooth(0.2f, 0.7f, vig) + 0.06f * Fbm(u, v, 5, 3, 161);
        Color c = new Color(bg * 1.1f, bg * 0.9f, bg * 0.65f);

        float hx = (u - 0.5f) / 0.15f, hy = (v - 0.64f) / 0.2f;
        float sx = (u - 0.5f) / 0.36f, sy = (v - 0.12f) / 0.36f;
        if (sx * sx + sy * sy < 1f) c = new Color(0.08f, 0.06f, 0.05f);                          // dark clothes
        if (hx * hx + hy * hy < 1f) c = new Color(0.50f, 0.38f, 0.28f);                           // face
        if (hx * hx + hy * hy < 1f)
        {
            float ex = Mathf.Abs(Mathf.Abs(u - 0.5f) - 0.055f), ey = v - 0.67f;
            if (ex < 0.03f && Mathf.Abs(ey) < 0.03f) c = new Color(0.04f, 0.03f, 0.02f);          // eyes
            float s1 = Mathf.Abs(Mathf.Repeat((u + v) * 16f, 1f) - 0.5f), s2 = Mathf.Abs(Mathf.Repeat((u - v) * 16f, 1f) - 0.5f);
            if (v > 0.56f && v < 0.76f && (s1 > 0.46f || s2 > 0.46f)) c = new Color(0.10f, 0.07f, 0.05f);   // scratched out
        }
        c *= 1f - 0.5f * Crack(u, v, 6, 163, 0.03f);                                          // craquelure
        c = Color.Lerp(c, new Color(0.25f, 0.18f, 0.10f), Smooth(0.6f, 0.75f, Fbm(u, v, 3, 3, 164)) * 0.6f);
        c.a = 1f;
        return c;
    }

    // dark hills under a pale moon
    static Color Landscape(float u, float v)
    {
        float sky = 0.18f + 0.22f * v;
        Color c = new Color(sky * 0.9f, sky * 0.95f, sky * 1.1f);
        float hill1 = 0.30f + 0.10f * Mathf.Sin(u * 6.2832f * 2f + 1f) + 0.04f * Fbm(u, 0.2f, 8, 3, 171);
        float hill2 = 0.20f + 0.08f * Mathf.Sin(u * 6.2832f * 3f + 4f);
        if (v < hill1) c = new Color(0.07f, 0.09f, 0.10f);
        if (v < hill2) c = new Color(0.03f, 0.04f, 0.04f);
        float dm = Mathf.Sqrt((u - 0.7f) * (u - 0.7f) + (v - 0.72f) * (v - 0.72f));
        if (dm < 0.07f) c = new Color(0.75f, 0.78f, 0.70f);
        c *= 1f - 0.4f * Smooth(0.2f, 0.7f, Mathf.Sqrt((u - 0.5f) * (u - 0.5f) + (v - 0.5f) * (v - 0.5f)));
        c = Color.Lerp(c, new Color(0.2f, 0.16f, 0.1f), Smooth(0.62f, 0.76f, Fbm(u, v, 3, 3, 172)) * 0.6f);
        c.a = 1f;
        return c;
    }
}
