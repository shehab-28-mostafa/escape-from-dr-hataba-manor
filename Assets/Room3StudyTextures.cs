using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using System.IO;
using UnityEditor;
#endif

// Textures for the Room 3 study. New file: it does not change Room3StudyBuilder or any earlier room.
// Put this on EscapeHouse (after "Build Room 3 Study"), then use its three-dot menu: Apply Room 3 Study Textures.
// All textures are generated in code (plank floor, wall panelling, wood, dark wood, leather, rug, painting, paper,
// safe metal, globe), so no image files are needed. In the editor they are saved as PNGs in Assets/Room3StudyTextures.
// Rebuilding the study resets it to flat colours; just run Apply again.
// The books, brass parts and the UV digits are left as flat colours on purpose.
public class Room3StudyTextures : MonoBehaviour
{
    const string RootName = "Room3 Study";

    // metres of surface covered by one repeat of each texture
    static readonly Dictionary<string, float> TileSize = new Dictionary<string, float>
    {
        { "planks", 1.0f }, { "wainscot", 0.5f }, { "wood", 0.8f }, { "darkwood", 0.8f }, { "leather", 0.5f },
        { "rug", 3.0f }, { "art", 1.0f }, { "paper", 0.3f }, { "safe", 0.5f }, { "globe", 1.0f }
    };

    readonly Dictionary<string, Texture2D> textures = new Dictionary<string, Texture2D>();
    readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();

    [ContextMenu("Apply Room 3 Study Textures")]
    public void Apply()
    {
        Transform root = transform.Find(RootName);
        if (root == null)
        {
            Debug.LogWarning("Room3StudyTextures: build the study first (Room3StudyBuilder > Build Room 3 Study).");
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
        if (n.StartsWith("Baseboard") || n.StartsWith("ChairRail")) return "darkwood";
        if (n == "Rug") return "rug";
        if (n == "Canvas") return "art";
        if (n == "Frame") return "darkwood";
        if (n == "Paper_Order" || n == "PaperStack") return "paper";
        if (n.StartsWith("Book_") || n.StartsWith("Knob") || n.StartsWith("Handle") || n.StartsWith("Seam")) return null;

        if (pn.StartsWith("Bookshelf")) return "darkwood";
        switch (pn)
        {
            case "Desk": return n.StartsWith("DrawerFrontLine") ? null : "wood";
            case "Credenza":
            case "SideTable": return "wood";
            case "DeskChair": return n == "Seat" || n == "BackRest" ? "leather" : "wood";
            case "Armchair": return n == "Foot" ? "darkwood" : "leather";
            case "GrandfatherClock": return n == "Case" || n == "Head" ? "darkwood" : null;
            case "Globe": return n == "Ball" ? "globe" : (n.StartsWith("Stand") && n != "StandRing" ? "darkwood" : null);
            case "Safe":
            case "SafeHinge": return n == "Display" ? null : "safe";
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
            Directory.CreateDirectory(Application.dataPath + "/Room3StudyTextures");
            string path = "Assets/Room3StudyTextures/Study_" + key + ".png";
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
            case "planks":
                return (x, y) =>
                {
                    int row = y / 16;
                    int xx = (x + (int)(H(row, 0, 2) * 127f)) % 128;
                    if (y % 16 < 1 || xx < 1) return new Color(0.16f, 0.10f, 0.05f);
                    float tone = 0.80f + 0.30f * H(row, xx / 64, 3);
                    float grain = 0.95f + 0.05f * Mathf.Sin(TwoPi * (3f * y / N + 0.3f * Mathf.Sin(TwoPi * x / N)));
                    return Mul(new Color(0.58f, 0.40f, 0.24f), tone * grain * (0.97f + 0.05f * H(x, y, 4)));
                };
            case "wainscot":
                return (x, y) =>
                {
                    int px = x % 64, py = y % 64;
                    int d = Mathf.Min(Mathf.Min(px, py), Mathf.Min(63 - px, 63 - py));
                    float k = d < 3 ? 0.55f : d < 10 ? 0.85f : 1.05f;
                    if (d >= 10 && d < 12) k = 0.70f;
                    return Mul(new Color(0.34f, 0.22f, 0.13f), k * (0.96f + 0.06f * H(x, y, 5)));
                };
            case "leather":
                return (x, y) =>
                {
                    float k = 0.88f + 0.18f * H(x / 2, y / 2, 6) + 0.05f * (H(x, y, 7) - 0.5f);
                    return Mul(new Color(0.42f, 0.22f, 0.12f), k);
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
            case "art":
                return (x, y) =>
                {
                    float u = x / N;
                    float far = 52f + 10f * Mathf.Sin(TwoPi * (1f * u + 0.2f));
                    float near = 36f + 14f * Mathf.Sin(TwoPi * (2f * u + 0.6f));
                    float sdx = x - 98f, sdy = y - 98f;
                    if (sdx * sdx + sdy * sdy < 100f) return new Color(1f, 0.90f, 0.45f);
                    if (y < near) return Mul(new Color(0.20f, 0.42f, 0.18f), 0.9f + 0.15f * H(x, y, 9));
                    if (y < far) return Mul(new Color(0.35f, 0.55f, 0.35f), 0.95f + 0.1f * H(x, y, 10));
                    float t = (y - far) / (N - far);
                    return Color.Lerp(new Color(0.92f, 0.86f, 0.70f), new Color(0.45f, 0.66f, 0.90f), t);
                };
            case "paper":
                return (x, y) => Mul(new Color(0.96f, 0.93f, 0.78f), 0.94f + 0.08f * H(x, y, 11));
            case "safe":
                return (x, y) =>
                {
                    float k = 0.22f + 0.05f * H(x, 0, 12) + 0.02f * (H(x, y, 13) - 0.5f);
                    return new Color(k, k * 1.05f, k * 1.15f, 1f);
                };
            default: // globe
                return (x, y) =>
                {
                    float u = x / N, v = y / N;
                    float land = Mathf.Sin(TwoPi * 2f * u) * Mathf.Sin(TwoPi * 1f * v) + 0.4f * Mathf.Sin(TwoPi * 3f * u + 1f);
                    return land > 0.3f ? Mul(new Color(0.35f, 0.55f, 0.25f), 0.9f + 0.15f * H(x, y, 14)) : Mul(new Color(0.15f, 0.35f, 0.65f), 0.95f + 0.1f * H(x, y, 15));
                };
        }
    }
}
