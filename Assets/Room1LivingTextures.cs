using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using System.IO;
using UnityEditor;
#endif

// Textures for the Room 1 living room. New file: it does not change Room1LivingBuilder, Room1Builder or any other room.
// Put this on EscapeHouse (after "Build Room 1 Living"), then use its three-dot menu: Apply Room 1 Living Textures.
// All textures are generated in code (oak floor, blue-grey panelling, plaster, wood, dark wood, sofa fabric, velvet,
// rug, two paintings, paper), so no image files are needed. In the editor they are saved as PNGs in
// Assets/Room1LivingTextures. Rebuilding the room resets it to flat colours; just run Apply again.
// Cushions, books, clock, brass parts, glass, lamps and TV are left as flat colours on purpose: the puzzle depends on
// telling the red books, the three sofa cushions and the clock hands apart.
public class Room1LivingTextures : MonoBehaviour
{
    const string RootName = "Room1 Living";

    // metres of surface covered by one repeat of each texture
    static readonly Dictionary<string, float> TileSize = new Dictionary<string, float>
    {
        { "planks", 1.0f }, { "wainscot", 0.5f }, { "plaster", 0.8f }, { "wood", 0.8f }, { "darkwood", 0.8f },
        { "sofa", 0.3f }, { "velvet", 0.3f }, { "rug", 3.6f }, { "art", 1.0f }, { "art2", 1.0f }, { "paper", 0.3f }
    };

    readonly Dictionary<string, Texture2D> textures = new Dictionary<string, Texture2D>();
    readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();

    [ContextMenu("Apply Room 1 Living Textures")]
    public void Apply()
    {
        Transform root = transform.Find(RootName);
        if (root == null)
        {
            Debug.LogWarning("Room1LivingTextures: build the living room first (Room1LivingBuilder > Build Room 1 Living).");
            return;
        }
        textures.Clear();
        materials.Clear();

        foreach (Renderer r in root.GetComponentsInChildren<Renderer>())
        {
            string key = KeyFor(r);
            if (key == null) continue;

            Vector3 s = r.transform.lossyScale;
            float ts = TileSize[key];
            float u = Mathf.Max(1f, Mathf.Round(Mathf.Max(s.x, s.z) / ts * 2f) / 2f);
            float v = Mathf.Max(1f, Mathf.Round(Mathf.Max(s.y, s.z) / ts * 2f) / 2f);
            string id = key + "_" + u + "_" + v;

            Material m;
            if (!materials.TryGetValue(id, out m))
            {
                m = new Material(r.sharedMaterial);
                m.color = Color.white;
                m.mainTexture = GetTexture(key);
                m.mainTextureScale = new Vector2(u, v);
                materials[id] = m;
            }
            r.sharedMaterial = m;
        }
    }

    static string KeyFor(Renderer r)
    {
        string n = r.name;
        string pn = r.transform.parent != null ? r.transform.parent.name : "";

        if (n == "FloorPlanks") return "planks";
        if (n.StartsWith("Wainscot")) return "wainscot";
        if (n.StartsWith("Plaster")) return "plaster";
        if (n.StartsWith("Baseboard") || n.StartsWith("ChairRail")) return "darkwood";
        if (n == "Rug") return "rug";
        if (n == "Canvas") return "art";
        if (n == "Canvas2") return "art2";
        if (n.StartsWith("Note_")) return "paper";
        if (n.StartsWith("Handle") || n.StartsWith("Knob") || n.StartsWith("Seam")) return null;
        // books keep their flat colours (the puzzle counts the red ones). Their parent is "Bookshelf", so this must come first.
        if (n.StartsWith("Book_") || n == "RedBook" || n == "OrangeBook" || n == "BookLabel") return null;

        switch (pn)
        {
            case "Sofa": return n == "Leg" ? "darkwood" : "sofa";
            case "Armchair": return n == "Foot" ? "darkwood" : "velvet";
            case "CoffeeTable":
            case "SideTable":
            case "TvUnit":
            case "EastConsole": return "wood";
            case "Bookshelf": return "darkwood";
            case "Cabinet": return n.StartsWith("Note_") ? "paper" : "wood";
            case "CabinetHinge": return n == "CabinetDoor" || n == "DoorInset" ? "wood" : null;
        }
        return null;
    }

    // ---------------- texture generation ----------------

    Texture2D GetTexture(string key)
    {
        Texture2D t;
        if (textures.TryGetValue(key, out t)) return t;
        t = Generate(key);
#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            Directory.CreateDirectory(Application.dataPath + "/Room1LivingTextures");
            string path = "Assets/Room1LivingTextures/Living_" + key + ".png";
            File.WriteAllBytes(path, t.EncodeToPNG());
            DestroyImmediate(t);
            AssetDatabase.ImportAsset(path);
            t = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
#endif
        textures[key] = t;
        return t;
    }

    static Texture2D Generate(string key)
    {
        const int n = 128;
        Func<int, int, Color> f = Pattern(key);
        Texture2D t = new Texture2D(n, n, TextureFormat.RGBA32, true);
        t.wrapMode = TextureWrapMode.Repeat;
        t.filterMode = FilterMode.Bilinear;
        Color[] px = new Color[n * n];
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
                px[y * n + x] = f(x, y);
        t.SetPixels(px);
        t.Apply(true);
        return t;
    }

    static float H(int x, int y, int seed)
    {
        unchecked
        {
            int h = x * 374761393 + y * 668265263 + seed * 1442695041;
            h = (h ^ (h >> 13)) * 1274126177;
            return ((h ^ (h >> 16)) & 0xffff) / 65535f;
        }
    }

    static Color Mul(Color c, float k) { return new Color(c.r * k, c.g * k, c.b * k, 1f); }

    static Func<int, int, Color> Pattern(string key)
    {
        const float N = 128f;
        const float TwoPi = 6.2832f;
        switch (key)
        {
            case "wood":
            case "darkwood":
            {
                Color baseC = key == "wood" ? new Color(0.56f, 0.38f, 0.20f) : new Color(0.30f, 0.18f, 0.09f);
                return (x, y) =>
                {
                    float u = x / N, v = y / N;
                    float g = 0.5f + 0.5f * Mathf.Sin(TwoPi * (7f * v + 0.5f * Mathf.Sin(TwoPi * 2f * u)));
                    return Mul(baseC, 0.80f + 0.24f * g + 0.06f * (H(x, y, 1) - 0.5f));
                };
            }
            case "planks": // light oak
                return (x, y) =>
                {
                    int row = y / 16;
                    int xx = (x + (int)(H(row, 0, 2) * 127f)) % 128;
                    if (y % 16 < 1 || xx < 1) return new Color(0.30f, 0.22f, 0.13f);
                    float tone = 0.88f + 0.22f * H(row, xx / 64, 3);
                    float grain = 0.96f + 0.04f * Mathf.Sin(TwoPi * (3f * y / N + 0.3f * Mathf.Sin(TwoPi * x / N)));
                    return Mul(new Color(0.70f, 0.54f, 0.35f), tone * grain * (0.98f + 0.04f * H(x, y, 4)));
                };
            case "wainscot": // blue-grey raised panels
                return (x, y) =>
                {
                    int px = x % 64, py = y % 64;
                    int d = Mathf.Min(Mathf.Min(px, py), Mathf.Min(63 - px, 63 - py));
                    float k = d < 3 ? 0.65f : d < 10 ? 0.92f : 1.04f;
                    if (d >= 10 && d < 12) k = 0.78f;
                    return Mul(new Color(0.30f, 0.38f, 0.44f), k * (0.97f + 0.05f * H(x, y, 5)));
                };
            case "plaster":
                return (x, y) => Mul(new Color(0.90f, 0.86f, 0.76f), 0.96f + 0.05f * H(x / 2, y / 2, 6) + 0.02f * H(x, y, 7));
            case "sofa": // woven burgundy
                return (x, y) =>
                {
                    float k = 0.82f + 0.18f * ((x / 2 + y / 2) % 2) + 0.05f * (H(x, y, 8) - 0.5f);
                    return Mul(new Color(0.50f, 0.20f, 0.17f), k);
                };
            case "velvet": // soft teal
                return (x, y) => Mul(new Color(0.20f, 0.38f, 0.42f), 0.90f + 0.12f * H(x / 2, y / 2, 9) + 0.03f * H(x, y, 10));
            case "rug": // cream with teal and navy border and diamonds
                return (x, y) =>
                {
                    int d = Mathf.Min(Mathf.Min(x, y), Mathf.Min(127 - x, 127 - y));
                    float nz = 0.95f + 0.08f * H(x, y, 11);
                    if (d < 5) return Mul(new Color(0.12f, 0.18f, 0.32f), nz);
                    if (d < 8) return Mul(new Color(0.82f, 0.76f, 0.64f), nz);
                    if (d < 20) return Mul(new Color(0.20f, 0.38f, 0.42f), nz);
                    if (d < 23) return Mul(new Color(0.82f, 0.76f, 0.64f), nz);
                    int m = Mathf.Abs(x - 64) + Mathf.Abs(y - 64);
                    if (m < 18) return Mul(new Color(0.12f, 0.18f, 0.32f), nz);
                    if (m < 24) return Mul(new Color(0.20f, 0.38f, 0.42f), nz);
                    if (m % 40 < 3) return Mul(new Color(0.55f, 0.48f, 0.35f), nz);
                    return Mul(new Color(0.82f, 0.76f, 0.64f), nz);
                };
            case "art":
                return (x, y) =>
                {
                    float u = x / N;
                    float far = 52f + 10f * Mathf.Sin(TwoPi * (1f * u + 0.2f));
                    float near = 36f + 14f * Mathf.Sin(TwoPi * (2f * u + 0.6f));
                    float sdx = x - 98f, sdy = y - 98f;
                    if (sdx * sdx + sdy * sdy < 100f) return new Color(1f, 0.90f, 0.45f);
                    if (y < near) return Mul(new Color(0.20f, 0.42f, 0.18f), 0.9f + 0.15f * H(x, y, 12));
                    if (y < far) return Mul(new Color(0.35f, 0.55f, 0.35f), 0.95f + 0.1f * H(x, y, 13));
                    float t = (y - far) / (N - far);
                    return Color.Lerp(new Color(0.92f, 0.86f, 0.70f), new Color(0.45f, 0.66f, 0.90f), t);
                };
            case "art2":
                return (x, y) =>
                {
                    int bx = x / 32, by = y / 32;
                    if (x % 32 < 2 || y % 32 < 2) return new Color(0.08f, 0.08f, 0.08f);
                    Color[] pal =
                    {
                        new Color(0.75f, 0.25f, 0.15f), new Color(0.15f, 0.30f, 0.55f), new Color(0.90f, 0.75f, 0.30f),
                        new Color(0.90f, 0.88f, 0.80f), new Color(0.25f, 0.45f, 0.30f), new Color(0.35f, 0.25f, 0.40f)
                    };
                    return Mul(pal[(int)(H(bx, by, 14) * pal.Length) % pal.Length], 0.95f + 0.08f * H(x, y, 15));
                };
            default: // paper
                return (x, y) => Mul(new Color(0.96f, 0.93f, 0.78f), 0.94f + 0.08f * H(x, y, 16));
        }
    }
}
