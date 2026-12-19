using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using System.IO;
using UnityEditor;
#endif

// Textures for the Room 4 kitchen. New file: it does not change Room4KitchenBuilder or any earlier room.
// Put this on EscapeHouse (after "Build Room 4 Kitchen"), then use its three-dot menu: Apply Room 4 Kitchen Textures.
// All textures are generated in code (wood, granite, brushed steel, iron, marble, tiles, paper, concrete), so no
// image files are needed. In the editor they are saved as PNGs in Assets/Room4KitchenTextures.
// It also adds a tiled kitchen floor and a tiled backsplash under the "Room4 Kitchen" object.
// Rebuilding the kitchen resets it to flat colours; just run Apply again.
public class Room4KitchenTextures : MonoBehaviour
{
    const string RootName = "Room4 Kitchen";

    // metres of surface covered by one repeat of each texture
    static readonly Dictionary<string, float> TileSize = new Dictionary<string, float>
    {
        { "wood", 0.8f }, { "darkwood", 0.8f }, { "cabinet", 0.6f }, { "granite", 0.5f }, { "steel", 0.6f },
        { "fridge", 1.0f }, { "iron", 0.3f }, { "marble", 0.3f }, { "floor", 0.6f }, { "subway", 0.4f },
        { "paper", 0.3f }, { "concrete", 0.6f }
    };

    readonly Dictionary<string, Texture2D> textures = new Dictionary<string, Texture2D>();
    readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();

    [ContextMenu("Apply Room 4 Kitchen Textures")]
    public void Apply()
    {
        Transform root = transform.Find(RootName);
        if (root == null)
        {
            Debug.LogWarning("Room4KitchenTextures: build the kitchen first (Room4KitchenBuilder > Build Room 4 Kitchen).");
            return;
        }
        textures.Clear();
        materials.Clear();

        Renderer first = root.GetComponentInChildren<Renderer>();
        Material baseMat = first != null ? first.sharedMaterial : null;
        if (baseMat == null) return;

        // Floor tiles and backsplash (replace earlier copies)
        foreach (string n in new[] { "KitchenFloorTiles", "Backsplash" })
        {
            Transform old = root.Find(n);
            if (old != null) { if (Application.isPlaying) Destroy(old.gameObject); else DestroyImmediate(old.gameObject); }
        }
        AddSlab(root, "KitchenFloorTiles", new Vector3(8f, 0.006f, 0f), new Vector3(9.75f, 0.012f, 7.75f), baseMat);
        AddSlab(root, "Backsplash", new Vector3(7.8f, 1.22f, 3.862f), new Vector3(7.6f, 0.56f, 0.02f), baseMat);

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

    static void AddSlab(Transform root, string name, Vector3 pos, Vector3 size, Material mat)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = name;
        g.transform.SetParent(root, false);
        g.transform.localPosition = pos;
        g.transform.localScale = size;
        g.GetComponent<Renderer>().sharedMaterial = mat;
        Collider c = g.GetComponent<Collider>();
        if (Application.isPlaying) Destroy(c); else DestroyImmediate(c);
    }

    static string KeyFor(Renderer r)
    {
        string n = r.name;
        string pn = r.transform.parent != null ? r.transform.parent.name : "";

        if (n == "KitchenFloorTiles") return "floor";
        if (n == "Backsplash") return "subway";
        if (n.StartsWith("CounterTop")) return "granite";
        if (n.StartsWith("Counter") || (n.StartsWith("Upper") && !n.StartsWith("UpperSeam"))) return "cabinet";
        if (n == "TableTop" || n == "TableLeg" || n.StartsWith("Chair")) return "wood";
        if (n == "Fridge") return "fridge";
        if (n.StartsWith("Hood") || n.StartsWith("Faucet") || n == "OvenHandle" || n.StartsWith("FridgeHandle")) return "steel";
        if (n == "PlateTile") return "concrete";
        if (n == "RecipeCard" || n == "Plaque") return "paper";
        if (pn == "PantryDrawer") return "darkwood";
        if (pn == "DrawerTray") return n.StartsWith("DrawerHandle") ? null : "wood";

        switch (pn)
        {
            case "Cast Iron Pan":
            case "PlacedPan": return "iron";
            case "Aluminium Pan": return "steel";
            case "Marble Mortar":
            case "PlacedMortar": return n == "Hollow" ? null : "marble";
            case "Wooden Bowl": return n == "Hollow" ? null : "wood";
            case "Wooden Spoon": return "wood";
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
            string dir = "Assets/Room4KitchenTextures";
            Directory.CreateDirectory(Application.dataPath + "/Room4KitchenTextures");
            string path = dir + "/Kitchen_" + key + ".png";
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
                Color baseC = key == "wood" ? new Color(0.56f, 0.38f, 0.20f) : new Color(0.34f, 0.21f, 0.11f);
                return (x, y) =>
                {
                    float u = x / N, v = y / N;
                    float g = 0.5f + 0.5f * Mathf.Sin(TwoPi * (7f * v + 0.5f * Mathf.Sin(TwoPi * 2f * u)));
                    return Mul(baseC, 0.80f + 0.24f * g + 0.06f * (H(x, y, 1) - 0.5f));
                };
            }
            case "cabinet":
                return (x, y) => Mul(new Color(0.84f, 0.80f, 0.70f), ((x % 32) < 2 ? 0.80f : 1f) * (0.96f + 0.06f * H(x, y, 2)));
            case "granite":
                return (x, y) =>
                {
                    float h = H(x, y, 3);
                    if (h > 0.94f) return new Color(0.78f, 0.78f, 0.80f);
                    if (h > 0.84f) return new Color(0.46f, 0.46f, 0.50f);
                    return Mul(new Color(0.22f, 0.22f, 0.24f), 0.9f + 0.2f * H(x, y, 4));
                };
            case "steel":
                return (x, y) =>
                {
                    float k = 0.60f + 0.14f * H(0, y, 5) + 0.04f * (H(x, y, 6) - 0.5f);
                    return new Color(k, k * 1.02f, k * 1.06f, 1f);
                };
            case "fridge":
                return (x, y) =>
                {
                    float k = 0.88f + 0.06f * H(0, y, 7) + 0.02f * (H(x, y, 8) - 0.5f);
                    return new Color(k, k, k * 1.02f, 1f);
                };
            case "iron":
                return (x, y) =>
                {
                    float k = 0.09f + 0.05f * H(x / 8, y / 8, 9) + 0.02f * H(x, y, 10);
                    return new Color(k, k, k * 1.1f, 1f);
                };
            case "marble":
                return (x, y) =>
                {
                    float u = x / N, v = y / N;
                    float vein = Mathf.Abs(Mathf.Sin(TwoPi * (2f * u + 3f * v + 0.3f * Mathf.Sin(TwoPi * 3f * u))));
                    float k = (vein < 0.07f ? 0.50f : 0.93f) + 0.03f * (H(x, y, 11) - 0.5f);
                    return new Color(k, k, k * 0.98f, 1f);
                };
            case "floor":
                return (x, y) =>
                {
                    if (x % 64 < 2 || y % 64 < 2) return new Color(0.36f, 0.34f, 0.31f);
                    bool alt = ((x / 64) + (y / 64)) % 2 == 0;
                    Color c = alt ? new Color(0.84f, 0.80f, 0.70f) : new Color(0.62f, 0.40f, 0.28f);
                    return Mul(c, 0.95f + 0.08f * H(x, y, 12));
                };
            case "subway":
                return (x, y) =>
                {
                    int xx = (x + ((y / 32) % 2 == 0 ? 0 : 32)) % 64;
                    if (y % 32 < 2 || xx < 2) return new Color(0.70f, 0.70f, 0.68f);
                    return Mul(new Color(0.94f, 0.95f, 0.95f), 0.96f + 0.05f * H(x, y, 13));
                };
            case "paper":
                return (x, y) => Mul(new Color(0.96f, 0.93f, 0.78f), 0.94f + 0.08f * H(x, y, 14));
            default: // concrete
                return (x, y) => Mul(new Color(0.42f, 0.44f, 0.48f), 0.88f + 0.2f * H(x / 2, y / 2, 15));
        }
    }
}
