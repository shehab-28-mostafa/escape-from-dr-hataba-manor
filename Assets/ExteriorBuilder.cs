using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

// Builds the grounds outside the manor, so the exit door leads somewhere.
//
// Put this on any object (for example the empty "House" object), then use the three-dot menu
// on the component header in the Inspector:
//     Build Exterior   - creates everything under one scene object called "Exterior"
//     Remove Exterior  - deletes it again (so you can rebuild with a different seed)
//
// What it makes (house coordinates, front door at z = -12, Y is up, metres):
//   - a big ground slab and a small stone porch outside the front door
//   - a dirt path from the porch to a stone gate at z = -45, and on into the woods
//   - an iron fence around the grounds with an open gate, gravestones beside the path
//   - dead trees inside and outside the fence
//   - a lamp post by the porch, a dim moonlight, and invisible walls so nobody walks off the map
// When you press Play it also switches on fog, a dark ambient colour and a dark sky colour.
public class ExteriorBuilder : MonoBehaviour
{
    public const string RootName = "Exterior";

    [Header("Layout")]
    public int treeCount = 100;
    public int seed = 7;

    [Header("Night atmosphere (applied when you press Play)")]
    public bool applyAtmosphere = true;
    public Color fogColor = new Color(0.05f, 0.06f, 0.09f);
    public float fogDensity = 0.025f;
    public Color ambientColor = new Color(0.09f, 0.10f, 0.16f);

    [Header("Textures")]
    [Tooltip("Generate grass, gravel, stone, iron and bark textures in code. Untick for plain colours.")]
    public bool proceduralTextures = true;
    [Tooltip("Optional: your own image. If set, it replaces the generated one. In the image's import settings set Wrap Mode to Repeat.")]
    public Texture2D groundTexture, pathTexture, stoneTexture, ironTexture, barkTexture;

    // Playable area (invisible walls at its edge) and the fence rectangle
    const float MinX = -60f, MaxX = 60f, MinZ = -80f, MaxZ = 45f;
    const float FenceX = 40f, FenceZMin = -45f, FenceZMax = 30f;
    const float GateHalf = 2.2f;
    const float GroundTop = -0.05f;

    static readonly Color GroundColor = new Color(0.07f, 0.10f, 0.07f);
    static readonly Color PathColor = new Color(0.20f, 0.16f, 0.12f);
    static readonly Color StoneColor = new Color(0.32f, 0.34f, 0.33f);
    static readonly Color IronColor = new Color(0.08f, 0.08f, 0.09f);
    static readonly Color BarkColor = new Color(0.12f, 0.09f, 0.07f);

    readonly Dictionary<Color, Material> materials = new Dictionary<Color, Material>();
    Texture groundTex, pathTex, stoneTex, ironTex, barkTex;

    // ---------------------------------------------------------------- play-time atmosphere

    void Awake()
    {
        if (!applyAtmosphere) return;

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = fogColor;
        RenderSettings.fogDensity = fogDensity;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = ambientColor;
        RenderSettings.skybox = null;
    }

    void Start()
    {
        if (!applyAtmosphere) return;

        // Distance fades into the fog colour, so the sky behind it must be the same colour
        foreach (Camera c in Camera.allCameras)
        {
            c.clearFlags = CameraClearFlags.SolidColor;
            c.backgroundColor = fogColor;
        }
    }

    // ---------------------------------------------------------------- building

    [ContextMenu("Build Exterior")]
    public void BuildExterior()
    {
        RemoveExterior();
        materials.Clear();
        MakeTextures();

        var rng = new System.Random(seed);
        var rootObject = new GameObject(RootName);
        Transform root = rootObject.transform;
        root.position = Vector3.zero;

        // Ground (top surface at y = -0.05, just under the house floor so they never z-fight)
        Part(PrimitiveType.Cube, "Ground", root,
             new Vector3(0f, GroundTop - 0.5f, 0f), new Vector3(400f, 1f, 400f), GroundColor);

        // Porch: top at y = 0, level with the house floor. The wall's outer face is at z = -12.125.
        Part(PrimitiveType.Cube, "Porch", root,
             new Vector3(0f, -0.1f, -12.85f), new Vector3(3.2f, 0.2f, 1.5f), StoneColor);

        // Dirt path from the porch to the end of the playable area
        float pathStart = -13.6f;
        float pathEnd = MinZ + 5f;
        float pathLength = pathStart - pathEnd;
        Part(PrimitiveType.Cube, "Path", root,
             new Vector3(0f, -0.08f, (pathStart + pathEnd) / 2f), new Vector3(2.4f, 0.1f, pathLength), PathColor);

        BuildFence(root);
        BuildGate(root);
        BuildLamp(root);
        BuildLights(root);
        BuildBarriers(root);

        var trees = BuildTrees(root, rng);
        BuildTombstones(root, rng, trees);

        RegisterUndo(rootObject);
    }

    [ContextMenu("Remove Exterior")]
    public void RemoveExterior()
    {
        foreach (GameObject g in gameObject.scene.GetRootGameObjects())
        {
            if (g.name == RootName) Kill(g);
        }
    }

    void BuildFence(Transform root)
    {
        var fence = new GameObject("Fence").transform;
        fence.SetParent(root, false);

        // Back and the two sides
        FenceLine(fence, new Vector3(-FenceX, 0f, FenceZMax), new Vector3(FenceX, 0f, FenceZMax));
        FenceLine(fence, new Vector3(-FenceX, 0f, FenceZMin), new Vector3(-FenceX, 0f, FenceZMax));
        FenceLine(fence, new Vector3(FenceX, 0f, FenceZMin), new Vector3(FenceX, 0f, FenceZMax));

        // Front, with a gap in the middle for the gate
        FenceLine(fence, new Vector3(-FenceX, 0f, FenceZMin), new Vector3(-GateHalf, 0f, FenceZMin));
        FenceLine(fence, new Vector3(GateHalf, 0f, FenceZMin), new Vector3(FenceX, 0f, FenceZMin));
    }

    void FenceLine(Transform parent, Vector3 a, Vector3 b)
    {
        Vector3 d = b - a;
        float length = d.magnitude;
        bool alongX = Mathf.Abs(d.x) > Mathf.Abs(d.z);
        Vector3 mid = (a + b) / 2f;
        Vector3 railScale = alongX ? new Vector3(length, 0.07f, 0.07f) : new Vector3(0.07f, 0.07f, length);

        Part(PrimitiveType.Cube, "RailTop", parent, mid + Vector3.up * 1.6f, railScale, IronColor);
        Part(PrimitiveType.Cube, "RailLow", parent, mid + Vector3.up * 0.7f, railScale, IronColor);

        int n = Mathf.Max(1, Mathf.RoundToInt(length / 3f));
        for (int i = 0; i <= n; i++)
        {
            Vector3 p = a + d * (i / (float)n);
            Part(PrimitiveType.Cube, "Post", parent, p + Vector3.up * 0.95f, new Vector3(0.14f, 1.9f, 0.14f), IronColor);
        }
    }

    void BuildGate(Transform root)
    {
        var gate = new GameObject("Gate").transform;
        gate.SetParent(root, false);

        foreach (float side in new[] { -1f, 1f })
        {
            Part(PrimitiveType.Cube, "Pillar", gate,
                 new Vector3(side * GateHalf, 1.7f, FenceZMin), new Vector3(0.8f, 3.4f, 0.8f), StoneColor);
            Part(PrimitiveType.Cube, "PillarCap", gate,
                 new Vector3(side * GateHalf, 3.5f, FenceZMin), new Vector3(1.05f, 0.2f, 1.05f), StoneColor);
        }
    }

    void BuildLamp(Transform root)
    {
        var lamp = new GameObject("PorchLamp").transform;
        lamp.SetParent(root, false);

        Part(PrimitiveType.Cylinder, "Pole", lamp, new Vector3(2.0f, 1.25f, -13.2f), new Vector3(0.1f, 1.25f, 0.1f), IronColor);
        Part(PrimitiveType.Cube, "Lantern", lamp, new Vector3(2.0f, 2.6f, -13.2f), new Vector3(0.25f, 0.35f, 0.25f), new Color(1f, 0.8f, 0.5f), false);

        var lightObject = new GameObject("LampLight");
        lightObject.transform.SetParent(lamp, false);
        lightObject.transform.localPosition = new Vector3(2.0f, 2.5f, -13.2f);
        Light l = lightObject.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = new Color(1f, 0.7f, 0.4f);
        l.intensity = 3f;
        l.range = 14f;
        l.shadows = LightShadows.None;
    }

    void BuildLights(Transform root)
    {
        var moon = new GameObject("Moonlight");
        moon.transform.SetParent(root, false);
        moon.transform.rotation = Quaternion.Euler(48f, -35f, 0f);
        Light l = moon.AddComponent<Light>();
        l.type = LightType.Directional;
        l.color = new Color(0.5f, 0.6f, 0.9f);
        l.intensity = 0.4f;
        l.shadows = LightShadows.Soft;
    }

    // Invisible walls around the playable area so the player cannot walk off the edge of the ground
    void BuildBarriers(Transform root)
    {
        var barriers = new GameObject("Barriers").transform;
        barriers.SetParent(root, false);

        float midX = (MinX + MaxX) / 2f;
        float midZ = (MinZ + MaxZ) / 2f;
        float sizeX = MaxX - MinX + 4f;
        float sizeZ = MaxZ - MinZ + 4f;

        Barrier(barriers, new Vector3(MinX - 1f, 5f, midZ), new Vector3(2f, 10f, sizeZ));
        Barrier(barriers, new Vector3(MaxX + 1f, 5f, midZ), new Vector3(2f, 10f, sizeZ));
        Barrier(barriers, new Vector3(midX, 5f, MinZ - 1f), new Vector3(sizeX, 10f, 2f));
        Barrier(barriers, new Vector3(midX, 5f, MaxZ + 1f), new Vector3(sizeX, 10f, 2f));
    }

    void Barrier(Transform parent, Vector3 centre, Vector3 size)
    {
        var g = new GameObject("Barrier");
        g.transform.SetParent(parent, false);
        g.transform.localPosition = centre;
        g.AddComponent<BoxCollider>().size = size;
    }

    List<Vector2> BuildTrees(Transform root, System.Random rng)
    {
        var treesParent = new GameObject("Trees").transform;
        treesParent.SetParent(root, false);

        var placed = new List<Vector2>();
        int attempts = 0;
        while (placed.Count < treeCount && attempts < treeCount * 40)
        {
            attempts++;
            float x = Rand(rng, MinX + 3f, MaxX - 3f);
            float z = Rand(rng, MinZ + 3f, MaxZ - 3f);
            if (!TreeSpotAllowed(x, z, placed)) continue;

            placed.Add(new Vector2(x, z));
            BuildTree(treesParent, rng, x, z);
        }
        return placed;
    }

    static bool TreeSpotAllowed(float x, float z, List<Vector2> others)
    {
        // Keep clear of the house (with some room around it)
        if (Mathf.Abs(x) < 17f && z > -17f && z < 17f) return false;

        // Keep the path clear
        if (Mathf.Abs(x) < 3.5f && z < -12f) return false;

        // Keep off the fence line
        bool nearSide = Mathf.Abs(Mathf.Abs(x) - FenceX) < 1.5f && z > FenceZMin - 1.5f && z < FenceZMax + 1.5f;
        bool nearEnd = (Mathf.Abs(z - FenceZMin) < 1.5f || Mathf.Abs(z - FenceZMax) < 1.5f) && Mathf.Abs(x) < FenceX + 1.5f;
        if (nearSide || nearEnd) return false;

        // Keep trees apart
        foreach (Vector2 o in others)
        {
            if ((o - new Vector2(x, z)).sqrMagnitude < 16f) return false;
        }
        return true;
    }

    void BuildTree(Transform parent, System.Random rng, float x, float z)
    {
        float height = Rand(rng, 3.5f, 7f);
        float radius = Rand(rng, 0.18f, 0.35f);

        var tree = new GameObject("DeadTree").transform;
        tree.SetParent(parent, false);
        tree.localPosition = new Vector3(x, GroundTop, z);
        tree.localRotation = Quaternion.Euler(Rand(rng, -4f, 4f), Rand(rng, 0f, 360f), Rand(rng, -4f, 4f));

        // A cylinder primitive is 2 high and 1 wide at scale 1
        Part(PrimitiveType.Cylinder, "Trunk", tree,
             new Vector3(0f, height / 2f, 0f), new Vector3(radius * 2f, height / 2f, radius * 2f), BarkColor);

        int branches = rng.Next(3, 6);
        for (int i = 0; i < branches; i++)
        {
            float y = height * Rand(rng, 0.45f, 0.95f);
            float length = Rand(rng, 1f, 2.4f);

            var pivot = new GameObject("Branch").transform;
            pivot.SetParent(tree, false);
            pivot.localPosition = new Vector3(0f, y, 0f);
            pivot.localRotation = Quaternion.Euler(0f, Rand(rng, 0f, 360f), Rand(rng, 35f, 65f));

            Part(PrimitiveType.Cylinder, "Twig", pivot,
                 new Vector3(0f, length / 2f, 0f), new Vector3(0.1f, length / 2f, 0.1f), BarkColor, false);
        }
    }

    void BuildTombstones(Transform root, System.Random rng, List<Vector2> trees)
    {
        var parent = new GameObject("Tombstones").transform;
        parent.SetParent(root, false);

        for (int i = 0; i < 14; i++)
        {
            for (int attempt = 0; attempt < 20; attempt++)
            {
                float side = rng.Next(2) == 0 ? -1f : 1f;
                float x = side * Rand(rng, 5f, 16f);
                float z = Rand(rng, -44f, -17f);

                bool free = true;
                foreach (Vector2 t in trees)
                {
                    if ((t - new Vector2(x, z)).sqrMagnitude < 6.25f) { free = false; break; }
                }
                if (!free) continue;

                float h = Rand(rng, 0.8f, 1.4f);
                GameObject stone = Part(PrimitiveType.Cube, "Tombstone", parent,
                                        new Vector3(x, h / 2f + GroundTop, z), new Vector3(0.7f, h, 0.18f), StoneColor);
                stone.transform.localRotation = Quaternion.Euler(Rand(rng, -6f, 6f), Rand(rng, -20f, 20f), Rand(rng, -8f, 8f));
                break;
            }
        }
    }

    // ---------------------------------------------------------------- textures

    // Each surface type already has its own colour, so the colour tells us which texture it gets.
    // Generated textures have that colour baked in (so the look stays the same, just with detail);
    // the material colour is then set to white so it does not darken the texture twice.
    void ApplyTexture(Material m, Color color)
    {
        Texture tex = null;
        Vector2 tiling = Vector2.one;

        if (color == GroundColor) { tex = groundTex; tiling = new Vector2(200f, 200f); }   // 2 m per tile
        else if (color == PathColor) { tex = pathTex; tiling = new Vector2(2f, 51f); }     // about 1.2 m per tile
        else if (color == StoneColor) tex = stoneTex;
        else if (color == IronColor) tex = ironTex;
        else if (color == BarkColor) tex = barkTex;

        if (tex == null) return;

        m.color = Color.white;
        m.mainTexture = tex;
        m.mainTextureScale = tiling;
    }

    void MakeTextures()
    {
        groundTex = groundTexture != null ? groundTexture : (proceduralTextures ? MakeTexture("GroundTex", GroundColor, GroundPattern) : null);
        pathTex = pathTexture != null ? pathTexture : (proceduralTextures ? MakeTexture("PathTex", PathColor, PathPattern) : null);
        stoneTex = stoneTexture != null ? stoneTexture : (proceduralTextures ? MakeTexture("StoneTex", StoneColor, StonePattern) : null);
        ironTex = ironTexture != null ? ironTexture : (proceduralTextures ? MakeTexture("IronTex", IronColor, IronPattern) : null);
        barkTex = barkTexture != null ? barkTexture : (proceduralTextures ? MakeTexture("BarkTex", BarkColor, BarkPattern) : null);
    }

    // A pattern returns a brightness/tint multiplier (around 1) for a point (u, v) in 0..1.
    // The final pixel is the surface colour times that multiplier.
    static Texture2D MakeTexture(string texName, Color baseColor, System.Func<float, float, Color> pattern)
    {
        const int size = 256;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
        tex.name = texName;
        tex.wrapMode = TextureWrapMode.Repeat;
        tex.filterMode = FilterMode.Bilinear;
        tex.anisoLevel = 8;

        var pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Color k = pattern((x + 0.5f) / size, (y + 0.5f) / size);
                pixels[y * size + x] = new Color(
                    Mathf.Clamp01(baseColor.r * k.r),
                    Mathf.Clamp01(baseColor.g * k.g),
                    Mathf.Clamp01(baseColor.b * k.b), 1f);
            }
        }
        tex.SetPixels(pixels);
        tex.Apply(true);
        return tex;
    }

    // Dead grass and bare earth, in large patches with fine speckle
    static Color GroundPattern(float u, float v)
    {
        float big = Fbm(u, v, 4, 4, 4, 1);
        float fine = Fbm(u, v, 32, 32, 2, 2);
        float patch = Fbm(u, v, 8, 8, 3, 3);

        float m = Mathf.Lerp(0.45f, 1.5f, big * 0.6f + fine * 0.4f);
        float dry = Mathf.Clamp01(Mathf.InverseLerp(0.45f, 0.65f, patch));
        Color tint = Color.Lerp(new Color(0.9f, 1.1f, 0.9f), new Color(1.3f, 1.0f, 0.7f), dry);
        return new Color(tint.r * m, tint.g * m, tint.b * m, 1f);
    }

    // Packed dirt with small pebbles
    static Color PathPattern(float u, float v)
    {
        float m = Mathf.Lerp(0.5f, 1.5f, Fbm(u, v, 16, 16, 3, 5));

        float pebble = Hash(Mathf.FloorToInt(u * 48f), Mathf.FloorToInt(v * 48f), 9);
        if (pebble > 0.82f) m *= 1.35f;
        else if (pebble < 0.12f) m *= 0.6f;

        return new Color(m, m * 0.97f, m * 0.92f, 1f);
    }

    // Rough stone blocks with dark mortar lines
    static Color StonePattern(float u, float v)
    {
        const float rows = 4f;
        float row = Mathf.Floor(v * rows);
        float shifted = u * 2f + (((int)row % 2) == 0 ? 0f : 0.5f);
        float bu = shifted - Mathf.Floor(shifted);
        float bv = v * rows - row;

        if (bu < 0.04f || bu > 0.96f || bv < 0.06f || bv > 0.94f)
            return new Color(0.35f, 0.35f, 0.36f, 1f);

        int brick = (((int)Mathf.Floor(shifted) % 2) + 2) % 2;
        float tone = Mathf.Lerp(0.7f, 1.3f, Hash(brick, (int)row, 4));
        float grain = 0.8f + 0.4f * Fbm(u, v, 16, 16, 3, 6);
        float m = tone * grain;
        return new Color(m, m, m * 1.03f, 1f);
    }

    // Dark iron with patches of rust
    static Color IronPattern(float u, float v)
    {
        float m = Mathf.Lerp(0.6f, 1.4f, Fbm(u, v, 8, 8, 3, 7));
        float rust = Mathf.Clamp01(Mathf.InverseLerp(0.55f, 0.7f, Fbm(u, v, 6, 6, 3, 8)));
        Color tint = Color.Lerp(Color.white, new Color(1.9f, 1.0f, 0.6f), rust);
        return new Color(tint.r * m, tint.g * m, tint.b * m, 1f);
    }

    // Rough bark with vertical grooves
    static Color BarkPattern(float u, float v)
    {
        float n = Fbm(u, v, 24, 3, 3, 11);
        float m = Mathf.Lerp(0.4f, 1.6f, n);
        if (n < 0.25f) m *= 0.5f;   // deep cracks
        return new Color(m, m * 0.95f, m * 0.9f, 1f);
    }

    // Noise that repeats exactly every cellsX / cellsY cells, so the texture tiles without seams
    static float Hash(int x, int y, int seed)
    {
        unchecked
        {
            int h = x * 374761393 + y * 668265263 + seed * 144665;
            h = (h ^ (h >> 13)) * 1274126177;
            h ^= h >> 16;
            return (h & 0x7fffffff) / (float)0x7fffffff;
        }
    }

    static int Wrap(int a, int period)
    {
        return ((a % period) + period) % period;
    }

    static float TileNoise(float x, float y, int periodX, int periodY, int seed)
    {
        int x0 = Mathf.FloorToInt(x), y0 = Mathf.FloorToInt(y);
        float fx = x - x0, fy = y - y0;
        float sx = fx * fx * (3f - 2f * fx);
        float sy = fy * fy * (3f - 2f * fy);

        int xa = Wrap(x0, periodX), xb = Wrap(x0 + 1, periodX);
        int ya = Wrap(y0, periodY), yb = Wrap(y0 + 1, periodY);

        float a = Hash(xa, ya, seed), b = Hash(xb, ya, seed);
        float c = Hash(xa, yb, seed), d = Hash(xb, yb, seed);
        return Mathf.Lerp(Mathf.Lerp(a, b, sx), Mathf.Lerp(c, d, sx), sy);
    }

    // Several layers of noise added together, 0..1
    static float Fbm(float u, float v, int cellsX, int cellsY, int octaves, int seed)
    {
        float sum = 0f, amp = 0.5f, total = 0f;
        for (int o = 0; o < octaves; o++)
        {
            sum += amp * TileNoise(u * cellsX, v * cellsY, cellsX, cellsY, seed + o * 17);
            total += amp;
            amp *= 0.5f;
            cellsX *= 2;
            cellsY *= 2;
        }
        return sum / total;
    }

    // ---------------------------------------------------------------- helpers

    // Makes a primitive with a tinted copy of the default material (works with URP or built-in).
    // One material is shared by every object of the same colour.
    GameObject Part(PrimitiveType type, string partName, Transform parent, Vector3 position, Vector3 scale, Color color, bool keepCollider = true)
    {
        GameObject g = GameObject.CreatePrimitive(type);
        g.name = partName;
        g.transform.SetParent(parent, false);
        g.transform.localPosition = position;
        g.transform.localScale = scale;

        Renderer r = g.GetComponent<Renderer>();
        if (!materials.TryGetValue(color, out Material m))
        {
            m = new Material(r.sharedMaterial);
            m.color = color;
            ApplyTexture(m, color);
            materials[color] = m;
        }
        r.sharedMaterial = m;

        if (!keepCollider)
        {
            Collider c = g.GetComponent<Collider>();
            if (c != null) DestroyNow(c);
        }
        return g;
    }

    static float Rand(System.Random rng, float min, float max)
    {
        return min + (float)rng.NextDouble() * (max - min);
    }

    static void DestroyNow(Object o)
    {
        if (Application.isPlaying) Destroy(o);
        else DestroyImmediate(o);
    }

    void Kill(GameObject g)
    {
#if UNITY_EDITOR
        if (!Application.isPlaying) { Undo.DestroyObjectImmediate(g); return; }
#endif
        Destroy(g);
    }

    void RegisterUndo(GameObject g)
    {
#if UNITY_EDITOR
        if (!Application.isPlaying) Undo.RegisterCreatedObjectUndo(g, "Build Exterior");
#endif
    }
}
