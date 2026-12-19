using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

// Room 2 as a DINING ROOM (the room behind Door 2, x 3..13, z -12..-4), rebuilt with full furniture.
// New file: it does not replace Room2Builder. Before using it, run "Remove Room 2 Puzzle" on the old Room2Builder
// component (if you built it) and delete that component.
// BreakerBox.cs and MagLockCase.cs from the earlier Room 2 delivery are reused unchanged.
// Put this on EscapeHouse, then use its three-dot menu: Build Room 2 Dining / Remove Room 2 Dining.
//
// Same puzzle as before: flip the 4 breaker switches (left to right as you face the box on the south wall) to the pattern
// on the torn diagram next to it. Default UP, UP, DOWN, UP. The magnetic lock on the key case (east side) releases and
// Key 3 can be picked up. The wall space around the box and the diagram is kept free of furniture.
// Everything is created under one object "Room2 Dining". Nothing from other rooms is touched.
public class Room2DiningBuilder : MonoBehaviour
{
    public const string RootName = "Room2 Dining";

    public Vector3 breakerPosition = new Vector3(10.5f, 1.2f, -11.875f);   // south wall, base of the box
    public Vector3 diagramPosition = new Vector3(7.5f, 1.6f, -11.875f);    // south wall, centre of the paper
    public Vector3 pedestalPosition = new Vector3(12.3f, 0.45f, -6f);      // east side, centre of the pedestal
    public int keyNumber = 3;
    public bool[] pattern = { true, true, false, true };                   // true = UP
    public float roomLightIntensity = 0.7f;   // set to 0 for a very dark room
    public bool fireLight = true;             // warm light from the fireplace
    public bool spotLight = true;             // spotlight on the key case

    const float X0 = 3.125f, X1 = 12.875f, ZN = -4.125f, ZS = -11.875f;   // inner wall faces
    const float I = 0.04f;                                                  // furniture stands this far off the wall

    Material wood, darkWood, fabric, cream, brass, steel, dark, paper, floorMat, wainMat, paperWall, rugMat, artMat, art2Mat,
             marble, white, green, glass, pot, linen, fireOrange, fireYellow, mirror, grey, red, track, wallPlain, bottle;

    [ContextMenu("Build Room 2 Dining")]
    public void Build()
    {
        Remove();

        GameObject rootObj = new GameObject(RootName);
        rootObj.transform.SetParent(transform, false);
#if UNITY_EDITOR
        if (!Application.isPlaying) Undo.RegisterCreatedObjectUndo(rootObj, "Room 2 Dining");
#endif
        Transform root = rootObj.transform;

        GameObject probe = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Material src = probe.GetComponent<Renderer>().sharedMaterial;
        if (Application.isPlaying) Destroy(probe); else DestroyImmediate(probe);

        wood = Tint(src, 0.50f, 0.34f, 0.18f);
        darkWood = Tint(src, 0.30f, 0.18f, 0.09f);
        fabric = Tint(src, 0.45f, 0.10f, 0.14f);
        cream = Tint(src, 0.90f, 0.86f, 0.74f);
        brass = Tint(src, 0.85f, 0.65f, 0.15f);
        steel = Tint(src, 0.45f, 0.47f, 0.50f);
        grey = Tint(src, 0.45f, 0.47f, 0.50f);
        dark = Tint(src, 0.07f, 0.07f, 0.08f);
        paper = Tint(src, 0.96f, 0.93f, 0.78f);
        floorMat = Tint(src, 0.45f, 0.28f, 0.15f);
        wainMat = Tint(src, 0.86f, 0.82f, 0.72f);
        paperWall = Tint(src, 0.45f, 0.52f, 0.40f);
        rugMat = Tint(src, 0.50f, 0.10f, 0.10f);
        artMat = Tint(src, 0.50f, 0.70f, 0.50f);
        art2Mat = Tint(src, 0.60f, 0.45f, 0.35f);
        marble = Tint(src, 0.88f, 0.88f, 0.85f);
        white = Tint(src, 0.95f, 0.95f, 0.92f);
        green = Tint(src, 0.20f, 0.45f, 0.20f);
        glass = Tint(src, 0.75f, 0.88f, 0.95f);
        pot = Tint(src, 0.60f, 0.32f, 0.20f);
        linen = Tint(src, 0.92f, 0.89f, 0.78f);
        fireOrange = Tint(src, 1.00f, 0.45f, 0.08f);
        fireYellow = Tint(src, 1.00f, 0.80f, 0.25f);
        mirror = Tint(src, 0.78f, 0.86f, 0.92f);
        red = Tint(src, 0.85f, 0.12f, 0.10f);
        track = Tint(src, 0.55f, 0.52f, 0.45f);
        wallPlain = Tint(src, 0.93f, 0.89f, 0.80f);
        bottle = Tint(src, 0.10f, 0.25f, 0.12f);

        if (roomLightIntensity > 0f)
        {
            GameObject lo = new GameObject("Room2 Light");
            lo.transform.SetParent(root, false);
            lo.transform.localPosition = new Vector3(8f, 2.4f, -8f);
            Light l = lo.AddComponent<Light>();
            l.type = LightType.Point;
            l.range = 14f;
            l.intensity = roomLightIntensity;
            l.color = new Color(1f, 0.92f, 0.78f);
        }

        BuildShell(root);
        BuildFurniture(root);
        BuildPuzzle(root);
    }

    // ---------- floor, wall covering, trim, chandelier ----------
    void BuildShell(Transform root)
    {
        Cube(root, "FloorParquet", new Vector3(8f, 0.006f, -8f), new Vector3(9.75f, 0.012f, 7.75f), floorMat, false);

        float cx = (X0 + X1) / 2f, len = X1 - X0, zc = (ZN + ZS) / 2f, zl = ZN - ZS;
        zl = Mathf.Abs(zl);
        Strip(root, "N", new Vector3(cx, 0f, ZN), len, 0f);
        Strip(root, "S", new Vector3(cx, 0f, ZS), len, 180f);
        Strip(root, "E", new Vector3(X1, 0f, zc), zl, 90f);
        // west wall: two segments, the doorway (z -8.8..-7.2) is left open
        float seg = 3.075f;
        Strip(root, "W1", new Vector3(X0, 0f, ZS + seg / 2f), seg, -90f);
        Strip(root, "W2", new Vector3(X0, 0f, ZN - seg / 2f), seg, -90f);

        Cube(root, "Crown_N", new Vector3(cx, 3.14f, ZN - 0.04f), new Vector3(len, 0.12f, 0.08f), cream, false);
        Cube(root, "Crown_S", new Vector3(cx, 3.14f, ZS + 0.04f), new Vector3(len, 0.12f, 0.08f), cream, false);
        Cube(root, "Crown_W", new Vector3(X0 + 0.04f, 3.14f, zc), new Vector3(0.08f, 0.12f, zl), cream, false);
        Cube(root, "Crown_E", new Vector3(X1 - 0.04f, 3.14f, zc), new Vector3(0.08f, 0.12f, zl), cream, false);

        // chandelier over the table
        Prim(PrimitiveType.Cylinder, root, "ChandelierRod", new Vector3(8f, 2.95f, -8f), new Vector3(0.02f, 0.25f, 0.02f), brass);
        Prim(PrimitiveType.Cylinder, root, "ChandelierRing", new Vector3(8f, 2.7f, -8f), new Vector3(1.1f, 0.015f, 1.1f), brass);
        Prim(PrimitiveType.Cylinder, root, "ChandelierRing2", new Vector3(8f, 2.58f, -8f), new Vector3(0.6f, 0.012f, 0.6f), brass);
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.PI / 4f;
            Vector3 p = new Vector3(8f + Mathf.Cos(a) * 0.52f, 2.75f, -8f + Mathf.Sin(a) * 0.52f);
            Prim(PrimitiveType.Cylinder, root, "ChandelierCandle", p, new Vector3(0.04f, 0.05f, 0.04f), cream);
            Prim(PrimitiveType.Sphere, root, "ChandelierFlame", p + new Vector3(0f, 0.07f, 0f), new Vector3(0.04f, 0.06f, 0.04f), fireYellow);
        }
    }

    // wall strip: wainscot (1.0 high), chair rail, baseboard and wallpaper above. Local -z points into the room.
    void Strip(Transform root, string tag, Vector3 wallPoint, float length, float yaw)
    {
        GameObject h = Holder("Strip_" + tag, root, wallPoint, yaw);
        Transform t = h.transform;
        Cube(t, "Wainscot_" + tag, new Vector3(0f, 0.5f, -0.015f), new Vector3(length, 1.0f, 0.03f), wainMat, false);
        Cube(t, "ChairRail_" + tag, new Vector3(0f, 1.025f, -0.025f), new Vector3(length, 0.05f, 0.05f), darkWood, false);
        Cube(t, "Baseboard_" + tag, new Vector3(0f, 0.07f, -0.02f), new Vector3(length, 0.14f, 0.04f), darkWood, false);
        Cube(t, "Wallpaper_" + tag, new Vector3(0f, 2.075f, -0.002f), new Vector3(length, 2.05f, 0.004f), paperWall, false);
    }

    // ---------- furniture ----------
    void BuildFurniture(Transform root)
    {
        Cube(root, "Rug", new Vector3(8f, 0.022f, -8f), new Vector3(4.8f, 0.02f, 3.4f), rugMat, false);
        BuildTable(root, new Vector3(8f, 0f, -8f));

        // chairs: 3 per long side, 1 at each end
        foreach (float x in new[] { 7f, 8f, 9f })
        {
            Chair(root, new Vector3(x, 0f, -8.85f), 180f);   // south side, faces north
            Chair(root, new Vector3(x, 0f, -7.15f), 0f);     // north side, faces south
        }
        Chair(root, new Vector3(6.35f, 0f, -8f), -90f);      // west end, faces east
        Chair(root, new Vector3(9.65f, 0f, -8f), 90f);       // east end, faces west

        BuildFireplace(root, new Vector3(8f, 0f, ZN - I));
        BuildChinaCabinet(root, new Vector3(4.9f, 0f, ZS + I + 0.25f));
        BuildSideboard(root, new Vector3(8.95f, 0f, ZS + I + 0.25f));
        BuildConsole(root, new Vector3(X0 + I + 0.2f, 0f, -5.66f));

        Plant(root, new Vector3(5.4f, 0f, ZN - I - 0.35f));
        Plant(root, new Vector3(10.6f, 0f, ZN - I - 0.35f));
        Plant(root, new Vector3(12.2f, 0f, -11.25f));

        Painting(root, new Vector3(X0 + I + 0.02f, 1.75f, -5.66f), -90f, 1.0f, 0.7f, false);
        Painting(root, new Vector3(X0 + I + 0.02f, 1.8f, -10.3f), -90f, 0.9f, 1.1f, true);
        Painting(root, new Vector3(X1 - I - 0.02f, 1.8f, -9.2f), 90f, 1.2f, 0.8f, false);
    }

    void BuildTable(Transform root, Vector3 pos)
    {
        GameObject g = Holder("DiningTable", root, pos, 0f);   // long side along x
        Transform t = g.transform;
        Cube(t, "Top", new Vector3(0f, 0.76f, 0f), new Vector3(3.0f, 0.06f, 1.4f), darkWood, true);
        Cube(t, "ApronA", new Vector3(0f, 0.68f, -0.62f), new Vector3(2.6f, 0.1f, 0.04f), darkWood, false);
        Cube(t, "ApronB", new Vector3(0f, 0.68f, 0.62f), new Vector3(2.6f, 0.1f, 0.04f), darkWood, false);
        foreach (float x in new[] { -1.3f, 1.3f })
            foreach (float z in new[] { -0.6f, 0.6f })
                Cube(t, "Leg", new Vector3(x, 0.36f, z), new Vector3(0.1f, 0.72f, 0.1f), darkWood, false);

        // table setting (decor only, children of a separate holder)
        GameObject s = Holder("TableSet", root, pos + new Vector3(0f, 0.79f, 0f), 0f);
        Transform st = s.transform;
        Cube(st, "TableRunner", new Vector3(0f, 0.003f, 0f), new Vector3(2.4f, 0.006f, 0.4f), linen, false);
        foreach (float x in new[] { -1f, 0f, 1f })
            foreach (float z in new[] { -0.45f, 0.45f })
            {
                Prim(PrimitiveType.Cylinder, st, "Plate", new Vector3(x, 0.005f, z), new Vector3(0.26f, 0.004f, 0.26f), white);
                Prim(PrimitiveType.Cylinder, st, "Glass", new Vector3(x + 0.2f, 0.05f, z * 1.1f), new Vector3(0.07f, 0.05f, 0.07f), glass);
            }
        foreach (float x in new[] { -1.35f, 1.35f })
            Prim(PrimitiveType.Cylinder, st, "Plate", new Vector3(x, 0.005f, 0f), new Vector3(0.26f, 0.004f, 0.26f), white);
        // candlesticks and fruit bowl
        foreach (float x in new[] { -0.7f, 0.7f })
        {
            Prim(PrimitiveType.Cylinder, st, "CandleBase", new Vector3(x, 0.02f, 0f), new Vector3(0.09f, 0.02f, 0.09f), brass);
            Prim(PrimitiveType.Cylinder, st, "CandleStem", new Vector3(x, 0.14f, 0f), new Vector3(0.025f, 0.12f, 0.025f), brass);
            Prim(PrimitiveType.Cylinder, st, "Candle", new Vector3(x, 0.30f, 0f), new Vector3(0.04f, 0.06f, 0.04f), cream);
            Prim(PrimitiveType.Sphere, st, "Flame", new Vector3(x, 0.38f, 0f), new Vector3(0.035f, 0.055f, 0.035f), fireYellow);
        }
        Prim(PrimitiveType.Cylinder, st, "BowlBase", new Vector3(0f, 0.03f, 0f), new Vector3(0.28f, 0.03f, 0.28f), wood);
        Prim(PrimitiveType.Sphere, st, "Fruit", new Vector3(-0.05f, 0.1f, 0.03f), new Vector3(0.11f, 0.11f, 0.11f), red);
        Prim(PrimitiveType.Sphere, st, "Fruit", new Vector3(0.06f, 0.1f, -0.03f), new Vector3(0.11f, 0.11f, 0.11f), fireOrange);
        Prim(PrimitiveType.Sphere, st, "Fruit", new Vector3(0f, 0.14f, 0f), new Vector3(0.1f, 0.1f, 0.1f), green);
    }

    // Local -z is the front of the chair (the direction you face when sitting).
    void Chair(Transform root, Vector3 pos, float yaw)
    {
        GameObject g = Holder("Chair", root, pos, yaw);
        Transform t = g.transform;
        Cube(t, "Seat", new Vector3(0f, 0.46f, 0f), new Vector3(0.46f, 0.06f, 0.46f), fabric, true);
        Cube(t, "BackRest", new Vector3(0f, 0.78f, 0.21f), new Vector3(0.46f, 0.55f, 0.04f), wood, true);
        Cube(t, "BackSlat", new Vector3(0f, 0.78f, 0.19f), new Vector3(0.3f, 0.4f, 0.02f), fabric, false);
        foreach (float x in new[] { -0.2f, 0.2f })
            foreach (float z in new[] { -0.2f, 0.2f })
                Cube(t, "Leg", new Vector3(x, 0.215f, z), new Vector3(0.045f, 0.43f, 0.045f), wood, false);
    }

    // Fireplace on the north wall. Local -z points into the room.
    void BuildFireplace(Transform root, Vector3 pos)
    {
        GameObject g = Holder("Fireplace", root, pos, 0f);
        Transform t = g.transform;
        Cube(t, "SurroundL", new Vector3(-0.75f, 0.6f, -0.15f), new Vector3(0.3f, 1.2f, 0.3f), marble, true);
        Cube(t, "SurroundR", new Vector3(0.75f, 0.6f, -0.15f), new Vector3(0.3f, 1.2f, 0.3f), marble, true);
        Cube(t, "Header", new Vector3(0f, 1.1f, -0.15f), new Vector3(1.8f, 0.2f, 0.3f), marble, false);
        Cube(t, "Mantel", new Vector3(0f, 1.235f, -0.2f), new Vector3(2.2f, 0.07f, 0.4f), darkWood, false);
        Cube(t, "Firebox", new Vector3(0f, 0.5f, -0.01f), new Vector3(1.2f, 1.0f, 0.02f), dark, false);
        Cube(t, "Hearth", new Vector3(0f, 0.025f, -0.35f), new Vector3(2.2f, 0.05f, 0.7f), marble, false);
        Cube(t, "Embers", new Vector3(0f, 0.1f, -0.14f), new Vector3(0.8f, 0.08f, 0.2f), fireOrange, false);
        Prim(PrimitiveType.Cylinder, t, "Log", new Vector3(0f, 0.17f, -0.1f), new Vector3(0.1f, 0.35f, 0.1f), darkWood).transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        Prim(PrimitiveType.Cylinder, t, "Log", new Vector3(0f, 0.17f, -0.2f), new Vector3(0.1f, 0.35f, 0.1f), wood).transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        Cube(t, "FlameA", new Vector3(-0.15f, 0.3f, -0.15f), new Vector3(0.14f, 0.3f, 0.1f), fireOrange, false, 0f, 8f);
        Cube(t, "FlameB", new Vector3(0.12f, 0.28f, -0.15f), new Vector3(0.12f, 0.26f, 0.1f), fireYellow, false, 0f, -8f);
        Cube(t, "FlameC", new Vector3(0f, 0.36f, -0.15f), new Vector3(0.1f, 0.4f, 0.08f), fireYellow, false);
        if (fireLight)
        {
            GameObject lg = new GameObject("FireLight");
            lg.transform.SetParent(t, false);
            lg.transform.localPosition = new Vector3(0f, 0.45f, -0.5f);
            Light l = lg.AddComponent<Light>();
            l.type = LightType.Point;
            l.range = 5f;
            l.intensity = 1.1f;
            l.color = new Color(1f, 0.55f, 0.2f);
        }

        // chimney breast, gilt mirror and mantel decor
        Cube(root, "ChimneyBreast", new Vector3(pos.x, 2.175f, pos.z - 0.1f), new Vector3(2.0f, 1.85f, 0.2f), wallPlain, false);
        Cube(root, "MirrorFrame", new Vector3(pos.x, 2.05f, pos.z - 0.215f), new Vector3(1.5f, 1.0f, 0.03f), brass, false);
        Cube(root, "MirrorGlass", new Vector3(pos.x, 2.05f, pos.z - 0.235f), new Vector3(1.36f, 0.86f, 0.01f), mirror, false);
        foreach (float x in new[] { -0.8f, 0.8f })
        {
            Prim(PrimitiveType.Cylinder, root, "MantelCandleBase", new Vector3(pos.x + x, 1.29f, pos.z - 0.2f), new Vector3(0.08f, 0.02f, 0.08f), brass);
            Prim(PrimitiveType.Cylinder, root, "MantelCandleStem", new Vector3(pos.x + x, 1.42f, pos.z - 0.2f), new Vector3(0.025f, 0.11f, 0.025f), brass);
            Prim(PrimitiveType.Cylinder, root, "MantelCandle", new Vector3(pos.x + x, 1.57f, pos.z - 0.2f), new Vector3(0.04f, 0.05f, 0.04f), cream);
            Prim(PrimitiveType.Sphere, root, "MantelFlame", new Vector3(pos.x + x, 1.64f, pos.z - 0.2f), new Vector3(0.035f, 0.055f, 0.035f), fireYellow);
        }
        Prim(PrimitiveType.Cylinder, root, "MantelVase", new Vector3(pos.x, 1.36f, pos.z - 0.2f), new Vector3(0.14f, 0.1f, 0.14f), glass);
        Prim(PrimitiveType.Sphere, root, "MantelLeaves", new Vector3(pos.x, 1.56f, pos.z - 0.2f), new Vector3(0.26f, 0.2f, 0.26f), green);
    }

    // South wall, left of the diagram. Front faces +z (yaw 180 puts local -z toward the room).
    void BuildChinaCabinet(Transform root, Vector3 pos)
    {
        GameObject g = Holder("ChinaCabinet", root, pos, 180f);
        Transform t = g.transform;
        Cube(t, "Body", new Vector3(0f, 0.45f, 0f), new Vector3(1.6f, 0.9f, 0.5f), wood, true);
        Cube(t, "Counter", new Vector3(0f, 0.92f, 0f), new Vector3(1.64f, 0.04f, 0.54f), wood, true);
        foreach (float x in new[] { -0.4f, 0.4f })
            Cube(t, "Seam", new Vector3(x, 0.45f, -0.255f), new Vector3(0.01f, 0.8f, 0.01f), dark, false);
        foreach (float x in new[] { -0.2f, 0.2f, 0.6f, -0.6f })
            Cube(t, "Handle", new Vector3(x, 0.55f, -0.265f), new Vector3(0.03f, 0.1f, 0.03f), brass, false);
        Cube(t, "Back", new Vector3(0f, 1.54f, 0.24f), new Vector3(1.6f, 1.2f, 0.02f), wood, true);
        foreach (float x in new[] { -0.775f, 0.775f })
            Cube(t, "Post", new Vector3(x, 1.54f, 0f), new Vector3(0.05f, 1.2f, 0.45f), wood, true);
        Cube(t, "Cap", new Vector3(0f, 2.16f, 0f), new Vector3(1.7f, 0.08f, 0.56f), wood, true);
        Cube(t, "Shelf", new Vector3(0f, 1.3f, 0.02f), new Vector3(1.5f, 0.02f, 0.4f), wood, false);
        Cube(t, "Shelf", new Vector3(0f, 1.7f, 0.02f), new Vector3(1.5f, 0.02f, 0.4f), wood, false);

        GameObject dc = Holder("ChinaDecor", root, pos, 180f);
        Transform d = dc.transform;
        for (int i = 0; i < 5; i++)   // plates standing on the lower shelf
            Prim(PrimitiveType.Cylinder, d, "Plate", new Vector3(-0.6f + i * 0.3f, 1.46f, 0.1f), new Vector3(0.28f, 0.005f, 0.28f), white).transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        for (int i = 0; i < 6; i++)   // cups on the upper shelf
            Prim(PrimitiveType.Cylinder, d, "Cup", new Vector3(-0.6f + i * 0.24f, 1.75f, -0.05f), new Vector3(0.07f, 0.04f, 0.07f), white);
        Prim(PrimitiveType.Sphere, d, "Tureen", new Vector3(0f, 1.82f, 0.1f), new Vector3(0.2f, 0.16f, 0.2f), cream);
    }

    // South wall, between the diagram and the breaker box. Items stay below the box (y 1.2).
    void BuildSideboard(Transform root, Vector3 pos)
    {
        GameObject g = Holder("Sideboard", root, pos, 180f);
        Transform t = g.transform;
        Cube(t, "Body", new Vector3(0f, 0.375f, 0f), new Vector3(1.9f, 0.75f, 0.5f), wood, true);
        Cube(t, "TopSlab", new Vector3(0f, 0.775f, 0f), new Vector3(1.96f, 0.05f, 0.54f), wood, true);
        foreach (float x in new[] { -0.32f, 0.32f })
            Cube(t, "Seam", new Vector3(x, 0.375f, -0.255f), new Vector3(0.01f, 0.65f, 0.01f), dark, false);
        foreach (float x in new[] { -0.5f, -0.14f, 0.14f, 0.5f })
            Cube(t, "Handle", new Vector3(x, 0.55f, -0.265f), new Vector3(0.03f, 0.1f, 0.03f), brass, false);

        GameObject dc = Holder("SideboardDecor", root, pos, 180f);
        Transform d = dc.transform;
        Prim(PrimitiveType.Cylinder, d, "BowlBase", new Vector3(-0.5f, 0.83f, 0f), new Vector3(0.24f, 0.03f, 0.24f), wood);
        Prim(PrimitiveType.Sphere, d, "Fruit", new Vector3(-0.54f, 0.9f, 0f), new Vector3(0.1f, 0.1f, 0.1f), red);
        Prim(PrimitiveType.Sphere, d, "Fruit", new Vector3(-0.46f, 0.9f, 0.02f), new Vector3(0.1f, 0.1f, 0.1f), green);
        for (int i = 0; i < 3; i++)
        {
            Prim(PrimitiveType.Cylinder, d, "WineBottle", new Vector3(0.45f + i * 0.1f, 0.93f, 0f), new Vector3(0.07f, 0.13f, 0.07f), bottle);
            Prim(PrimitiveType.Cylinder, d, "WineNeck", new Vector3(0.45f + i * 0.1f, 1.1f, 0f), new Vector3(0.025f, 0.05f, 0.025f), bottle);
        }
        Prim(PrimitiveType.Cylinder, d, "TrayBase", new Vector3(0f, 0.8f, 0f), new Vector3(0.4f, 0.01f, 0.28f), brass);
        Prim(PrimitiveType.Cylinder, d, "Decanter", new Vector3(0f, 0.9f, 0f), new Vector3(0.11f, 0.1f, 0.11f), glass);
    }

    // West wall, north of the doorway. Local -z points into the room.
    void BuildConsole(Transform root, Vector3 pos)
    {
        GameObject g = Holder("Console", root, pos, -90f);
        Transform t = g.transform;
        Cube(t, "Top", new Vector3(0f, 0.8f, 0f), new Vector3(1.2f, 0.05f, 0.35f), wood, true);
        Cube(t, "Shelf", new Vector3(0f, 0.25f, 0f), new Vector3(1.1f, 0.03f, 0.3f), wood, false);
        foreach (float x in new[] { -0.55f, 0.55f })
            foreach (float z in new[] { -0.14f, 0.14f })
                Cube(t, "Leg", new Vector3(x, 0.39f, z), new Vector3(0.05f, 0.78f, 0.05f), wood, false);

        GameObject dc = Holder("ConsoleDecor", root, pos, -90f);
        Transform d = dc.transform;
        Prim(PrimitiveType.Cylinder, d, "LampBase", new Vector3(-0.4f, 0.84f, 0f), new Vector3(0.14f, 0.015f, 0.14f), brass);
        Prim(PrimitiveType.Cylinder, d, "LampPole", new Vector3(-0.4f, 1.0f, 0f), new Vector3(0.025f, 0.15f, 0.025f), brass);
        Prim(PrimitiveType.Cylinder, d, "LampShade", new Vector3(-0.4f, 1.2f, 0f), new Vector3(0.22f, 0.08f, 0.22f), cream);
        Prim(PrimitiveType.Cylinder, d, "Vase", new Vector3(0.4f, 0.92f, 0f), new Vector3(0.13f, 0.1f, 0.13f), glass);
        Prim(PrimitiveType.Sphere, d, "Leaves", new Vector3(0.4f, 1.1f, 0f), new Vector3(0.24f, 0.2f, 0.24f), green);
    }

    void Plant(Transform root, Vector3 pos)
    {
        GameObject g = Holder("Plant", root, pos, 0f);
        Transform t = g.transform;
        Prim(PrimitiveType.Cylinder, t, "Pot", new Vector3(0f, 0.2f, 0f), new Vector3(0.38f, 0.2f, 0.38f), pot);
        Prim(PrimitiveType.Sphere, t, "Foliage", new Vector3(0f, 0.7f, 0f), new Vector3(0.6f, 0.6f, 0.6f), green);
        Prim(PrimitiveType.Sphere, t, "Foliage", new Vector3(0.12f, 1.05f, 0.05f), new Vector3(0.4f, 0.4f, 0.4f), green);
        Prim(PrimitiveType.Sphere, t, "Foliage", new Vector3(-0.1f, 0.5f, -0.1f), new Vector3(0.35f, 0.35f, 0.35f), green);
    }

    // yaw: 0 = north wall, 180 = south wall, -90 = west wall, 90 = east wall (front faces into the room)
    void Painting(Transform root, Vector3 pos, float yaw, float w, float h, bool second)
    {
        GameObject g = Holder("Painting", root, pos, yaw);
        Transform t = g.transform;
        Cube(t, "Frame", new Vector3(0f, 0f, 0f), new Vector3(w + 0.14f, h + 0.14f, 0.04f), brass, false);
        Cube(t, second ? "Canvas2" : "Canvas", new Vector3(0f, 0f, -0.021f), new Vector3(w, h, 0.01f), second ? art2Mat : artMat, false);
    }

    // ---------- the puzzle (same behaviour as before) ----------
    void BuildPuzzle(Transform root)
    {
        // Pedestal and key case (east side)
        Cube(root, "Pedestal", pedestalPosition, new Vector3(0.6f, 0.9f, 0.6f), marble, true);
        Cube(root, "Plinth", new Vector3(pedestalPosition.x, 0.04f, pedestalPosition.z), new Vector3(0.72f, 0.08f, 0.72f), marble, false);
        Cube(root, "PedBand", new Vector3(pedestalPosition.x, 0.8f, pedestalPosition.z), new Vector3(0.66f, 0.04f, 0.66f), marble, false);

        GameObject caseObj = new GameObject("MagLockCase");
        caseObj.transform.SetParent(root, false);
        caseObj.transform.localPosition = pedestalPosition + new Vector3(0f, 0.45f, 0f);
        Transform c = caseObj.transform;
        foreach (float sx in new[] { -0.2f, 0.2f })
            foreach (float sz in new[] { -0.2f, 0.2f })
                Cube(c, "Post", new Vector3(sx, 0.225f, sz), new Vector3(0.03f, 0.45f, 0.03f), grey, false);
        GameObject plate = Cube(c, "MagLockPlate", new Vector3(0f, 0.465f, 0f), new Vector3(0.46f, 0.03f, 0.46f), dark, false);
        GameObject lamp = Cube(c, "LockLight", new Vector3(0f, 0.485f, 0f), new Vector3(0.1f, 0.02f, 0.1f), red, false);

        BoxCollider block = caseObj.AddComponent<BoxCollider>();
        block.center = new Vector3(0f, 0.24f, 0f);
        block.size = new Vector3(0.46f, 0.48f, 0.46f);

        GameObject key = PickupItem.MakeKey(keyNumber, c, new Vector3(0f, 0.06f, 0f));
        key.GetComponent<BoxCollider>().enabled = false;   // cannot be picked up until the lock releases

        MagLockCase lockCase = caseObj.AddComponent<MagLockCase>();
        lockCase.key = key;
        lockCase.lockLight = lamp.GetComponent<Renderer>();
        lockCase.plate = plate.transform;

        if (spotLight)
        {
            GameObject sl = new GameObject("CaseSpot");
            sl.transform.SetParent(root, false);
            sl.transform.localPosition = new Vector3(pedestalPosition.x - 0.6f, 2.6f, pedestalPosition.z);
            sl.transform.LookAt(root.TransformPoint(pedestalPosition + new Vector3(0f, 0.9f, 0f)));
            Light l = sl.AddComponent<Light>();
            l.type = LightType.Spot;
            l.range = 5f;
            l.spotAngle = 45f;
            l.intensity = 2f;
        }

        // Breaker box on the south wall (viewer faces +z... switches numbered left to right as you face it)
        GameObject boxObj = new GameObject("Breaker Box");
        boxObj.transform.SetParent(root, false);
        boxObj.transform.localPosition = breakerPosition;
        Transform b = boxObj.transform;

        Cube(b, "Body", new Vector3(0f, 0.35f, 0.06f), new Vector3(0.5f, 0.7f, 0.12f), grey, true);
        Cube(b, "Panel", new Vector3(0f, 0.35f, 0.123f), new Vector3(0.44f, 0.62f, 0.004f), dark, false);

        int n = pattern.Length;
        Transform[] levers = new Transform[n];
        for (int i = 0; i < n; i++)
        {
            float x = (n - 1) / 2f * 0.1f - i * 0.1f;
            Cube(b, "Slot" + (i + 1), new Vector3(x, 0.35f, 0.126f), new Vector3(0.05f, 0.3f, 0.004f), grey, false);
            levers[i] = Cube(b, "Lever" + (i + 1), new Vector3(x, 0.28f, 0.14f), new Vector3(0.04f, 0.12f, 0.03f), red, false).transform;
            BlockText.Create(b, (i + 1).ToString(), new Vector3(x, 0.12f, 0.13f), 180f, 0.06f, white);
        }

        BreakerBox breaker = boxObj.AddComponent<BreakerBox>();
        breaker.pattern = (bool[])pattern.Clone();
        breaker.levers = levers;
        breaker.lockCase = lockCase;

        // Torn diagram next to it
        float pz = diagramPosition.z + 0.005f;
        GameObject sheet = Cube(root, "TornDiagram", new Vector3(diagramPosition.x, diagramPosition.y, pz), new Vector3(0.5f, 0.4f, 0.01f), paper, true);
        sheet.AddComponent<ReadableNote>().text =
            "A torn diagram of the breaker box.\n\nEach column is one switch, left to right as you face the box. " +
            "A marker at the top of a column means UP, at the bottom means DOWN.";
        for (int i = 0; i < n; i++)
        {
            float x = diagramPosition.x + ((n - 1) / 2f - i) * 0.1f;
            Cube(root, "DiagramTrack" + (i + 1), new Vector3(x, diagramPosition.y, pz + 0.007f), new Vector3(0.03f, 0.22f, 0.004f), track, false);
            Cube(root, "DiagramMark" + (i + 1), new Vector3(x, diagramPosition.y + (pattern[i] ? 0.07f : -0.07f), pz + 0.010f), new Vector3(0.05f, 0.05f, 0.006f), dark, false);
        }
        Cube(root, "Tear1", new Vector3(diagramPosition.x - 0.25f, diagramPosition.y + 0.2f, pz + 0.003f), new Vector3(0.12f, 0.12f, 0.014f), wallPlain, false, 0f, 45f);
        Cube(root, "Tear2", new Vector3(diagramPosition.x - 0.25f, diagramPosition.y + 0.1f, pz + 0.003f), new Vector3(0.06f, 0.06f, 0.014f), wallPlain, false, 0f, 45f);
        Cube(root, "Tear3", new Vector3(diagramPosition.x + 0.25f, diagramPosition.y - 0.2f, pz + 0.003f), new Vector3(0.12f, 0.12f, 0.014f), wallPlain, false, 0f, 45f);
    }

    [ContextMenu("Remove Room 2 Dining")]
    public void Remove()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform c = transform.GetChild(i);
            if (c.name != RootName) continue;
#if UNITY_EDITOR
            if (!Application.isPlaying) { Undo.DestroyObjectImmediate(c.gameObject); continue; }
#endif
            Destroy(c.gameObject);
        }
    }

    // ---------- helpers ----------
    static GameObject Holder(string name, Transform parent, Vector3 pos, float yaw)
    {
        GameObject g = new GameObject(name);
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
        return g;
    }

    static Material Tint(Material source, float r, float g, float b)
    {
        Material m = new Material(source);
        m.color = new Color(r, g, b);
        return m;
    }

    static void KillCollider(GameObject g)
    {
        Collider col = g.GetComponent<Collider>();
        if (col == null) return;
        if (Application.isPlaying) Destroy(col); else DestroyImmediate(col);
    }

    static GameObject Prim(PrimitiveType type, Transform parent, string name, Vector3 pos, Vector3 size, Material mat)
    {
        GameObject g = GameObject.CreatePrimitive(type);
        g.name = name;
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localScale = size;
        g.GetComponent<Renderer>().sharedMaterial = mat;
        KillCollider(g);
        return g;
    }

    static GameObject Cube(Transform parent, string name, Vector3 pos, Vector3 size, Material mat, bool solid, float yaw = 0f, float roll = 0f)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = name;
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localRotation = Quaternion.Euler(0f, yaw, roll);
        g.transform.localScale = size;
        g.GetComponent<Renderer>().sharedMaterial = mat;
        if (!solid) KillCollider(g);
        return g;
    }
}
