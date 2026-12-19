using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using System.IO;
using UnityEditor;
#endif

// Textures for the Room 2 dining room. New file: it does not change Room2DiningBuilder or any earlier room.
// Put this on EscapeHouse (after "Build Room 2 Dining"), then use its three-dot menu: Apply Room 2 Dining Textures.
// All textures are generated in code (parquet floor, wall panelling, striped wallpaper, wood, dark wood, chair fabric,
// linen, rug, marble, two paintings, paper, painted metal), so no image files are needed.
// In the editor they are saved as PNGs in Assets/Room2DiningTextures.
// Rebuilding the dining room resets it to flat colours; just run Apply again.
// Brass, glass, plates, fruit, flames and the breaker switches are left as flat colours on purpose.
public class Room2DiningTextures : MonoBehaviour
{
    const string RootName = "Room2 Dining";

    // metres of surface covered by one repeat of each texture
    static readonly Dictionary<string, float> TileSize = new Dictionary<string, float>
    {
        { "parquet", 1.0f }, { "wainscot", 0.5f }, { "wallpaper", 0.5f }, { "wood", 0.8f }, { "darkwood", 0.8f },
        { "fabric", 0.3f }, { "linen", 0.4f }, { "rug", 4.8f }, { "marble", 0.6f }, { "art", 1.0f }, { "art2", 1.0f },
        { "paper", 0.3f }, { "metal", 0.5f }
    };

    readonly Dictionary<string, Texture2D> textures = new Dictionary<string, Texture2D>();
    readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();

    [ContextMenu("Apply Room 2 Dining Textures")]
    public void Apply()
    {
        Transform root = transform.Find(RootName);
        if (root == null)
        {
            Debug.LogWarning("Room2DiningTextures: build the dining room first (Room2DiningBuilder > Build Room 2 Dining).");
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

        if (n == "FloorParquet") return "parquet";
        if (n.StartsWith("Wainscot")) return "wainscot";
        if (n.StartsWith("Wallpaper")) return "wallpaper";
        if (n.StartsWith("Baseboard") || n.StartsWith("ChairRail")) return "darkwood";
        if (n == "Rug") return "rug";
        if (n == "TableRunner") return "linen";
        if (n == "Canvas") return "art";
        if (n == "Canvas2") return "art2";
        if (n == "TornDiagram") return "paper";
        if (n == "Pedestal" || n == "Plinth" || n == "PedBand") return "marble";
        if (n.StartsWith("Handle") || n.StartsWith("Seam")) return null;

        switch (pn)
        {
            case "DiningTable": return "darkwood";
            case "Chair": return n == "Seat" || n == "BackSlat" ? "fabric" : "wood";
            case "Sideboard":
            case "ChinaCabinet":
            case "Console": return "wood";
            case "Fireplace":
                if (n == "Mantel") return "darkwood";
                if (n.StartsWith("Surround") || n == "Header" || n == "Hearth") return "marble";
                return null;
            case "Breaker Box": return n == "Body" ? "metal" : null;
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
            Directory.CreateDirectory(Application.dataPath + "/Room2DiningTextures");
            string path = "Assets/Room2DiningTextures/Dining_" + key + ".png";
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
            case "parquet":
                // four 64px squares per repeat, each made of four planks; direction alternates square by square
                return (x, y) =>
                {
                    int sx = x / 64, sy = y / 64;
                    bool horizontal = (sx + sy) % 2 == 0;
                    int px = x % 64, py = y % 64;
                    int plank = (horizontal ? py : px) / 16;
                    int along = horizontal ? px : py;
                    int across = (horizontal ? py : px) % 16;
                    if (px == 0 || py == 0 || across == 0) return new Color(0.14f, 0.08f, 0.04f);
                    float tone = 0.80f + 0.35f * H(sx * 4 + plank, sy, 2);
                    float grain = 0.94f + 0.06f * Mathf.Sin(TwoPi * (along / 64f * 2f + H(plank, sx + sy, 3)));
                    return Mul(new Color(0.46f, 0.29f, 0.16f), tone * grain);
                };
            case "wainscot":
                return (x, y) =>
                {
                    int px = x % 64, py = y % 64;
                    int d = Mathf.Min(Mathf.Min(px, py), Mathf.Min(63 - px, 63 - py));
                    float k = d < 3 ? 0.70f : d < 10 ? 0.95f : 1.03f;
                    if (d >= 10 && d < 12) k = 0.80f;
                    return Mul(new Color(0.86f, 0.82f, 0.72f), k * (0.98f + 0.03f * H(x, y, 4)));
                };
            case "wallpaper":
                return (x, y) =>
                {
                    int stripe = x / 16;
                    Color c = stripe % 2 == 0 ? new Color(0.52f, 0.60f, 0.45f) : new Color(0.42f, 0.50f, 0.38f);
                    if (x % 16 == 0) c = new Color(0.78f, 0.70f, 0.42f);
                    int mx = Mathf.Abs(x % 32 - 16), my = Mathf.Abs(y % 64 - 32);
                    if (stripe % 2 == 0 && mx + my / 2 < 6) c = new Color(0.80f, 0.72f, 0.45f);
                    return Mul(c, 0.96f + 0.06f * H(x, y, 5));
                };
            case "fabric":
                return (x, y) =>
                {
                    float k = 0.84f + 0.16f * ((x / 2 + y / 2) % 2) + 0.05f * (H(x, y, 6) - 0.5f);
                    return Mul(new Color(0.47f, 0.10f, 0.14f), k);
                };
            case "linen":
                return (x, y) =>
                {
                    float k = 0.90f + 0.08f * ((x / 2 + y / 2) % 2) + 0.03f * (H(x, y, 7) - 0.5f);
                    return Mul(new Color(0.93f, 0.90f, 0.79f), k);
                };
            case "rug":
                return (x, y) =>
                {
                    int d = Mathf.Min(Mathf.Min(x, y), Mathf.Min(127 - x, 127 - y));
                    float nz = 0.94f + 0.10f * H(x, y, 8);
                    if (d < 6) return Mul(new Color(0.80f, 0.65f, 0.25f), nz);
                    if (d < 18) return Mul(new Color(0.10f, 0.12f, 0.30f), nz);
                    if (d < 22) return Mul(new Color(0.80f, 0.65f, 0.25f), nz);
                    int m = Mathf.Abs(x - 64) + Mathf.Abs(y - 64);
                    if (m < 20) return Mul(new Color(0.90f, 0.85f, 0.70f), nz);
                    if (m % 32 < 3) return Mul(new Color(0.80f, 0.65f, 0.25f), nz);
                    return Mul(new Color(0.48f, 0.08f, 0.08f), nz);
                };
            case "marble":
                return (x, y) =>
                {
                    float u = x / N, v = y / N;
                    float vein = Mathf.Abs(Mathf.Sin(TwoPi * (2f * u + 3f * v + 0.3f * Mathf.Sin(TwoPi * 3f * u))));
                    float k = (vein < 0.07f ? 0.50f : 0.93f) + 0.03f * (H(x, y, 9) - 0.5f);
                    return new Color(k, k, k * 0.98f, 1f);
                };
            case "art":
                return (x, y) =>
                {
                    float u = x / N;
                    float far = 52f + 10f * Mathf.Sin(TwoPi * (1f * u + 0.2f));
                    float near = 36f + 14f * Mathf.Sin(TwoPi * (2f * u + 0.6f));
                    float sdx = x - 98f, sdy = y - 98f;
                    if (sdx * sdx + sdy * sdy < 100f) return new Color(1f, 0.90f, 0.45f);
                    if (y < near) return Mul(new Color(0.20f, 0.42f, 0.18f), 0.9f + 0.15f * H(x, y, 10));
                    if (y < far) return Mul(new Color(0.35f, 0.55f, 0.35f), 0.95f + 0.1f * H(x, y, 11));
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
                    return Mul(pal[(int)(H(bx, by, 12) * pal.Length) % pal.Length], 0.95f + 0.08f * H(x, y, 13));
                };
            case "paper":
                return (x, y) => Mul(new Color(0.96f, 0.93f, 0.78f), 0.94f + 0.08f * H(x, y, 14));
            default: // metal
                return (x, y) =>
                {
                    float k = 0.42f + 0.05f * H(x / 2, y / 2, 15) + 0.02f * (H(x, y, 16) - 0.5f);
                    return new Color(k, k * 1.03f, k * 1.08f, 1f);
                };
        }
    }
}
