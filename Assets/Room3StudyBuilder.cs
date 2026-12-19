using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

// Room 3 as a STUDY (the room behind Door 3, x -13..-3, z -4..4), rebuilt with full furniture.
// New file: it does not replace Room3Builder. Before using it, run "Remove Room 3 Puzzle" on the old Room3Builder
// component (if you built it) and delete that component.
// UVMark.cs and KitchenSafe.cs from the earlier Room 3 delivery are reused unchanged.
// Put this on EscapeHouse, then use its three-dot menu: Build Room 3 Study / Remove Room 3 Study.
//
// Same puzzle as before. Digits are invisible until you switch the flashlight on (F) and aim at them:
//   1st wall on your right as you enter (north) = 6      2nd wall on your left (south)   = 8
//   3rd the wall the door is in (east)          = 1      4th the wall straight ahead (west) = 3
// The paper on the side table by the north wall gives the order. Safe code 6813, safe holds Key 4.
// The wall spaces at the four digit positions are kept free of furniture so the digits stay readable.
// Everything is created under one object "Room3 Study". Nothing from other rooms is touched.
public class Room3StudyBuilder : MonoBehaviour
{
    public const string RootName = "Room3 Study";

    public int northDigit = 6;
    public int southDigit = 8;
    public int eastDigit = 1;
    public int westDigit = 3;
    public int keyNumber = 4;
    public float digitY = 1.7f;
    public float roomLightIntensity = 0.6f;   // set to 0 for a pitch-dark study
    public bool deskLampLight = true;         // small warm light on the desk lamp

    const float X0 = -12.875f, X1 = -3.125f, ZN = 3.875f, ZS = -3.875f;   // inner wall faces
    const float I = 0.04f;                                                  // furniture stands this far off the wall

    Material wood, darkWood, leather, cream, brass, steel, dark, paper, uv, floorMat, wainMat, rugMat, artMat, globeMat, shade, white, green, glass, safeMat;
    Material[] bookMats;

    [ContextMenu("Build Room 3 Study")]
    public void Build()
    {
        Remove();

        GameObject rootObj = new GameObject(RootName);
        rootObj.transform.SetParent(transform, false);
#if UNITY_EDITOR
        if (!Application.isPlaying) Undo.RegisterCreatedObjectUndo(rootObj, "Room 3 Study");
#endif
        Transform root = rootObj.transform;

        GameObject probe = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Material src = probe.GetComponent<Renderer>().sharedMaterial;
        if (Application.isPlaying) Destroy(probe); else DestroyImmediate(probe);

        wood = Tint(src, 0.50f, 0.34f, 0.18f);
        darkWood = Tint(src, 0.28f, 0.17f, 0.09f);
        leather = Tint(src, 0.42f, 0.22f, 0.12f);
        cream = Tint(src, 0.90f, 0.86f, 0.74f);
        brass = Tint(src, 0.85f, 0.65f, 0.15f);
        steel = Tint(src, 0.45f, 0.47f, 0.50f);
        safeMat = Tint(src, 0.28f, 0.30f, 0.34f);
        dark = Tint(src, 0.07f, 0.07f, 0.08f);
        paper = Tint(src, 0.96f, 0.93f, 0.78f);
        uv = Tint(src, 0.45f, 0.95f, 1f);
        floorMat = Tint(src, 0.58f, 0.40f, 0.24f);
        wainMat = Tint(src, 0.30f, 0.20f, 0.12f);
        rugMat = Tint(src, 0.50f, 0.10f, 0.10f);
        artMat = Tint(src, 0.50f, 0.70f, 0.50f);
        globeMat = Tint(src, 0.20f, 0.40f, 0.70f);
        shade = Tint(src, 0.92f, 0.82f, 0.55f);
        white = Tint(src, 0.95f, 0.95f, 0.92f);
        green = Tint(src, 0.20f, 0.45f, 0.20f);
        glass = Tint(src, 0.75f, 0.88f, 0.95f);
        bookMats = new[]
        {
            Tint(src, 0.55f, 0.10f, 0.10f), Tint(src, 0.12f, 0.22f, 0.45f), Tint(src, 0.12f, 0.35f, 0.18f), Tint(src, 0.45f, 0.30f, 0.12f),
            Tint(src, 0.35f, 0.12f, 0.35f), Tint(src, 0.80f, 0.72f, 0.50f), Tint(src, 0.18f, 0.18f, 0.20f), Tint(src, 0.65f, 0.35f, 0.15f)
        };

        // ---------- Light ----------
        if (roomLightIntensity > 0f)
        {
            GameObject lo = new GameObject("Room3 Light");
            lo.transform.SetParent(root, false);
            lo.transform.localPosition = new Vector3(-8f, 2.5f, 0f);
            Light l = lo.AddComponent<Light>();
            l.type = LightType.Point;
            l.range = 14f;
            l.intensity = roomLightIntensity;
        }

        BuildShell(root);
        BuildFurniture(root);
        BuildPuzzle(root);
    }

    // ---------- floor, wall panelling, trim ----------
    void BuildShell(Transform root)
    {
        Cube(root, "FloorPlanks", new Vector3(-8f, 0.006f, 0f), new Vector3(9.75f, 0.012f, 7.75f), floorMat, false);

        float cx = (X0 + X1) / 2f, len = X1 - X0, zc = 0f, zl = ZN - ZS;
        // wainscot panels, chair rail and baseboards (the east wall skips the doorway, z -0.8..0.8)
        Strip(root, "N", new Vector3(cx, 0f, ZN), len, 0, wainMat);
        Strip(root, "S", new Vector3(cx, 0f, ZS), len, 180, wainMat);
        Strip(root, "W", new Vector3(X0, 0f, zc), zl, -90, wainMat);
        float seg = 3.075f;
        Strip(root, "E1", new Vector3(X1, 0f, ZS + seg / 2f), seg, 90, wainMat);
        Strip(root, "E2", new Vector3(X1, 0f, ZN - seg / 2f), seg, 90, wainMat);

        // ceiling trim
        Cube(root, "Crown_N", new Vector3(cx, 3.14f, ZN - 0.04f), new Vector3(len, 0.12f, 0.08f), cream, false);
        Cube(root, "Crown_S", new Vector3(cx, 3.14f, ZS + 0.04f), new Vector3(len, 0.12f, 0.08f), cream, false);
        Cube(root, "Crown_W", new Vector3(X0 + 0.04f, 3.14f, zc), new Vector3(0.08f, 0.12f, zl), cream, false);
        Cube(root, "Crown_E", new Vector3(X1 - 0.04f, 3.14f, zc), new Vector3(0.08f, 0.12f, zl), cream, false);

        // chandelier
        Prim(PrimitiveType.Cylinder, root, "ChandelierRod", new Vector3(-8f, 2.95f, 0f), new Vector3(0.02f, 0.25f, 0.02f), brass);
        Prim(PrimitiveType.Cylinder, root, "ChandelierRing", new Vector3(-8f, 2.7f, 0f), new Vector3(0.8f, 0.015f, 0.8f), brass);
        for (int i = 0; i < 6; i++)
        {
            float a = i * Mathf.PI / 3f;
            Prim(PrimitiveType.Sphere, root, "ChandelierBulb", new Vector3(-8f + Mathf.Cos(a) * 0.38f, 2.74f, Mathf.Sin(a) * 0.38f), new Vector3(0.08f, 0.1f, 0.08f), shade);
        }
    }

    // A wall strip: panel (height 1.0), chair rail on top, baseboard. "front" direction faces into the room.
    void Strip(Transform root, string tag, Vector3 wallPoint, float length, float yaw, Material mat)
    {
        GameObject h = Holder("Strip_" + tag, root, wallPoint, yaw);   // local -z = into the room, wall at local z = 0
        Cube(h.transform, "Wainscot_" + tag, new Vector3(0f, 0.5f, -0.015f), new Vector3(length, 1.0f, 0.03f), mat, false);
        Cube(h.transform, "ChairRail_" + tag, new Vector3(0f, 1.025f, -0.025f), new Vector3(length, 0.05f, 0.05f), darkWood, false);
        Cube(h.transform, "Baseboard_" + tag, new Vector3(0f, 0.07f, -0.02f), new Vector3(length, 0.14f, 0.04f), darkWood, false);
    }

    // ---------- furniture ----------
    void BuildFurniture(Transform root)
    {
        // Rug and desk set (centre-west)
        Cube(root, "Rug", new Vector3(-8.8f, 0.022f, 0f), new Vector3(2.8f, 0.02f, 3.6f), rugMat, false);
        BuildDesk(root, new Vector3(-8.8f, 0f, 0f));
        BuildDeskChair(root, new Vector3(-9.75f, 0f, 0f));

        // Bookshelves: two on the west wall, one north, one south. Digit spots stay clear.
        Bookshelf(root, "Bookshelf_W1", new Vector3(X0 + I + 0.2f, 0f, -2.3f), -90f, 11);
        Bookshelf(root, "Bookshelf_W2", new Vector3(X0 + I + 0.2f, 0f, 2.3f), -90f, 12);
        Bookshelf(root, "Bookshelf_N", new Vector3(-10.4f, 0f, ZN - I - 0.2f), 0f, 13);
        Bookshelf(root, "Bookshelf_S", new Vector3(-10.9f, 0f, ZS + I + 0.2f), 180f, 14);

        BuildCredenza(root, new Vector3(X0 + I + 0.25f, 0f, 0f));
        BuildArmchair(root, new Vector3(-5.5f, 0f, -3.35f));
        BuildFloorLamp(root, new Vector3(-4.5f, 0f, -3.5f));
        BuildClock(root, new Vector3(X1 - I - 0.15f, 0f, 1.55f));
        BuildGlobe(root, new Vector3(-4.0f, 0f, 3.2f));

        Painting(root, new Vector3(-8.6f, 1.75f, ZN - I - 0.02f), 0f, 1.1f, 0.8f);
        Painting(root, new Vector3(-5.5f, 1.75f, ZS + I + 0.02f), 180f, 0.9f, 1.2f);
    }

    void BuildDesk(Transform root, Vector3 pos)
    {
        GameObject d = Holder("Desk", root, pos, 0f);   // long side along z
        Transform t = d.transform;
        Cube(t, "Top", new Vector3(0f, 0.74f, 0f), new Vector3(0.85f, 0.05f, 1.7f), wood, true);
        Cube(t, "PanelA", new Vector3(0f, 0.36f, -0.8f), new Vector3(0.8f, 0.72f, 0.05f), wood, true);
        Cube(t, "PanelB", new Vector3(0f, 0.36f, 0.8f), new Vector3(0.8f, 0.72f, 0.05f), wood, true);
        Cube(t, "Modesty", new Vector3(0.38f, 0.45f, 0f), new Vector3(0.03f, 0.5f, 1.55f), wood, false);
        Cube(t, "Pedestal", new Vector3(0f, 0.36f, 0.55f), new Vector3(0.75f, 0.7f, 0.5f), wood, true);
        for (int i = 0; i < 3; i++)
        {
            float y = 0.14f + i * 0.2f;
            Cube(t, "DrawerFrontLine" + i, new Vector3(-0.38f, y + 0.1f, 0.55f), new Vector3(0.01f, 0.008f, 0.48f), dark, false);
            Cube(t, "Handle" + i, new Vector3(-0.395f, y, 0.55f), new Vector3(0.02f, 0.025f, 0.14f), brass, false);
        }

        // desk set (decor only)
        GameObject s = Holder("DeskSet", root, pos + new Vector3(0f, 0.765f, 0f), 0f);
        Transform st = s.transform;
        // lamp
        Prim(PrimitiveType.Cylinder, st, "LampBase", new Vector3(0.2f, 0.01f, -0.6f), new Vector3(0.16f, 0.01f, 0.16f), brass);
        Prim(PrimitiveType.Cylinder, st, "LampPole", new Vector3(0.2f, 0.2f, -0.6f), new Vector3(0.025f, 0.2f, 0.025f), brass);
        Prim(PrimitiveType.Cylinder, st, "LampShade", new Vector3(0.2f, 0.42f, -0.6f), new Vector3(0.2f, 0.07f, 0.2f), green);
        if (deskLampLight)
        {
            GameObject lg = new GameObject("DeskLampLight");
            lg.transform.SetParent(st, false);
            lg.transform.localPosition = new Vector3(0.2f, 0.35f, -0.6f);
            Light l = lg.AddComponent<Light>();
            l.type = LightType.Point;
            l.range = 4f;
            l.intensity = 0.6f;
            l.color = new Color(1f, 0.85f, 0.6f);
        }
        // open book, papers, mug, inkwell and pen
        Cube(st, "BookCover", new Vector3(-0.08f, 0.008f, 0.05f), new Vector3(0.24f, 0.016f, 0.32f), bookMats[0], false);
        Cube(st, "BookPagesL", new Vector3(-0.08f, 0.02f, -0.03f), new Vector3(0.2f, 0.012f, 0.14f), white, false);
        Cube(st, "BookPagesR", new Vector3(-0.08f, 0.02f, 0.13f), new Vector3(0.2f, 0.012f, 0.14f), white, false);
        Cube(st, "PaperStack", new Vector3(0.05f, 0.015f, 0.3f), new Vector3(0.22f, 0.03f, 0.3f), paper, false, 8f);
        Prim(PrimitiveType.Cylinder, st, "Mug", new Vector3(-0.25f, 0.05f, -0.25f), new Vector3(0.08f, 0.05f, 0.08f), white);
        Prim(PrimitiveType.Cylinder, st, "Inkwell", new Vector3(0.2f, 0.03f, 0.05f), new Vector3(0.07f, 0.03f, 0.07f), dark);
        Cube(st, "Pen", new Vector3(0.1f, 0.012f, -0.1f), new Vector3(0.015f, 0.012f, 0.16f), dark, false, 25f);
    }

    void BuildDeskChair(Transform root, Vector3 pos)
    {
        GameObject c = Holder("DeskChair", root, pos, -90f);   // faces +x (the desk)
        Transform t = c.transform;
        Cube(t, "Seat", new Vector3(0f, 0.46f, 0f), new Vector3(0.5f, 0.07f, 0.5f), leather, true);
        Cube(t, "BackRest", new Vector3(0f, 0.78f, 0.22f), new Vector3(0.5f, 0.55f, 0.06f), leather, true);
        foreach (float x in new[] { -0.2f, 0.2f })
            foreach (float z in new[] { -0.2f, 0.2f })
                Cube(t, "Leg", new Vector3(x, 0.215f, z), new Vector3(0.05f, 0.43f, 0.05f), wood, false);
    }

    // Local -z is the front of the furniture; back is against the wall.
    void Bookshelf(Transform root, string name, Vector3 pos, float yaw, int seed)
    {
        GameObject g = Holder(name, root, pos, yaw);
        Transform t = g.transform;
        const float H = 2.4f, W = 2.4f, D = 0.4f;
        Cube(t, "SideL", new Vector3(-W / 2f + 0.02f, H / 2f, 0f), new Vector3(0.04f, H, D), darkWood, true);
        Cube(t, "SideR", new Vector3(W / 2f - 0.02f, H / 2f, 0f), new Vector3(0.04f, H, D), darkWood, true);
        Cube(t, "Top", new Vector3(0f, H - 0.025f, 0f), new Vector3(W + 0.06f, 0.05f, D + 0.04f), darkWood, true);
        Cube(t, "Back", new Vector3(0f, H / 2f, D / 2f - 0.01f), new Vector3(W, H, 0.02f), darkWood, true);
        // closed cabinet at the bottom
        Cube(t, "CabinetBlock", new Vector3(0f, 0.22f, 0f), new Vector3(W - 0.08f, 0.4f, D - 0.04f), darkWood, true);
        Cube(t, "Shelf_Door", new Vector3(-0.3f, 0.22f, -D / 2f + 0.005f), new Vector3(1.0f, 0.36f, 0.015f), darkWood, false);
        Cube(t, "Shelf_Door", new Vector3(0.7f, 0.22f, -D / 2f + 0.005f), new Vector3(1.0f, 0.36f, 0.015f), darkWood, false);
        Cube(t, "Knob", new Vector3(0.12f, 0.22f, -D / 2f - 0.01f), new Vector3(0.03f, 0.03f, 0.03f), brass, false);
        Cube(t, "Knob", new Vector3(0.28f, 0.22f, -D / 2f - 0.01f), new Vector3(0.03f, 0.03f, 0.03f), brass, false);

        float[] boards = { 0.46f, 0.86f, 1.26f, 1.66f, 2.06f };
        for (int i = 0; i < boards.Length; i++)
        {
            Cube(t, "Board", new Vector3(0f, boards[i], 0f), new Vector3(W - 0.08f, 0.03f, D - 0.04f), darkWood, false);
            Books(t, boards[i] + 0.015f, seed * 10 + i, i == 4 ? 0.55f : 0.92f);
        }
    }

    void Books(Transform shelf, float rowY, int seed, float fill)
    {
        System.Random rnd = new System.Random(seed);
        float x = -1.10f;
        float limit = -1.10f + 2.2f * fill;
        while (x < limit)
        {
            if (rnd.NextDouble() < 0.07) { x += 0.10f; continue; }
            float w = 0.07f + (float)rnd.NextDouble() * 0.07f;
            float h = 0.22f + (float)rnd.NextDouble() * 0.12f;
            float d = 0.22f + (float)rnd.NextDouble() * 0.08f;
            if (x + w > 1.12f) break;
            Material m = bookMats[rnd.Next(bookMats.Length)];
            Cube(shelf, "Book_", new Vector3(x + w / 2f, rowY + h / 2f, 0.02f), new Vector3(w, h, d), m, false);
            x += w + 0.004f;
        }
    }

    void BuildCredenza(Transform root, Vector3 pos)
    {
        GameObject g = Holder("Credenza", root, pos, -90f);   // faces +x
        Transform t = g.transform;
        Cube(t, "Body", new Vector3(0f, 0.375f, 0f), new Vector3(1.7f, 0.75f, 0.5f), wood, true);
        Cube(t, "TopSlab", new Vector3(0f, 0.775f, 0f), new Vector3(1.76f, 0.05f, 0.54f), wood, true);
        foreach (float x in new[] { -0.28f, 0.28f })
            Cube(t, "Seam", new Vector3(x, 0.375f, -0.255f), new Vector3(0.01f, 0.65f, 0.01f), dark, false);
        foreach (float x in new[] { -0.45f, -0.1f, 0.1f, 0.45f })
            Cube(t, "Handle", new Vector3(x, 0.55f, -0.265f), new Vector3(0.03f, 0.1f, 0.03f), brass, false);

        GameObject dcr = Holder("CredenzaDecor", root, pos, -90f);
        Transform d = dcr.transform;
        // vase with leaves, and a short pile of books (kept low so the wall digit above stays visible)
        Prim(PrimitiveType.Cylinder, d, "Vase", new Vector3(-0.55f, 0.92f, 0f), new Vector3(0.14f, 0.12f, 0.14f), glass);
        Prim(PrimitiveType.Sphere, d, "Leaves", new Vector3(-0.55f, 1.12f, 0f), new Vector3(0.28f, 0.22f, 0.28f), green);
        Cube(d, "Book_", new Vector3(0.5f, 0.815f, 0f), new Vector3(0.3f, 0.04f, 0.22f), bookMats[1], false, 10f);
        Cube(d, "Book_", new Vector3(0.5f, 0.855f, 0f), new Vector3(0.26f, 0.04f, 0.2f), bookMats[3], false, -8f);
        Cube(d, "Book_", new Vector3(0.5f, 0.895f, 0f), new Vector3(0.28f, 0.04f, 0.21f), bookMats[5], false, 4f);
    }

    void BuildArmchair(Transform root, Vector3 pos)
    {
        GameObject g = Holder("Armchair", root, pos, 180f);   // faces +z (into the room)
        Transform t = g.transform;
        Cube(t, "Base", new Vector3(0f, 0.24f, 0f), new Vector3(0.9f, 0.28f, 0.85f), leather, true);
        Cube(t, "Cushion", new Vector3(0f, 0.43f, -0.05f), new Vector3(0.62f, 0.14f, 0.6f), leather, false);
        Cube(t, "BackRest", new Vector3(0f, 0.7f, 0.32f), new Vector3(0.9f, 0.6f, 0.18f), leather, true);
        Cube(t, "ArmL", new Vector3(-0.38f, 0.52f, -0.02f), new Vector3(0.14f, 0.3f, 0.75f), leather, true);
        Cube(t, "ArmR", new Vector3(0.38f, 0.52f, -0.02f), new Vector3(0.14f, 0.3f, 0.75f), leather, true);
        foreach (float x in new[] { -0.4f, 0.4f })
            foreach (float z in new[] { -0.38f, 0.38f })
                Cube(t, "Foot", new Vector3(x, 0.05f, z), new Vector3(0.07f, 0.1f, 0.07f), darkWood, false);
    }

    void BuildFloorLamp(Transform root, Vector3 pos)
    {
        GameObject g = Holder("FloorLamp", root, pos, 0f);
        Transform t = g.transform;
        Prim(PrimitiveType.Cylinder, t, "LampBase", new Vector3(0f, 0.02f, 0f), new Vector3(0.3f, 0.02f, 0.3f), brass);
        Prim(PrimitiveType.Cylinder, t, "LampPole", new Vector3(0f, 0.8f, 0f), new Vector3(0.03f, 0.78f, 0.03f), brass);
        Prim(PrimitiveType.Cylinder, t, "LampShade", new Vector3(0f, 1.65f, 0f), new Vector3(0.42f, 0.14f, 0.42f), shade);
    }

    void BuildClock(Transform root, Vector3 pos)
    {
        GameObject g = Holder("GrandfatherClock", root, pos, 90f);   // faces -x (into the room)
        Transform t = g.transform;
        Cube(t, "Case", new Vector3(0f, 1.0f, 0f), new Vector3(0.5f, 2.0f, 0.3f), darkWood, true);
        Cube(t, "Head", new Vector3(0f, 2.1f, 0f), new Vector3(0.58f, 0.36f, 0.34f), darkWood, false);
        Prim(PrimitiveType.Cylinder, t, "Face", new Vector3(0f, 2.1f, -0.175f), new Vector3(0.3f, 0.005f, 0.3f), cream).transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        Cube(t, "HandHour", new Vector3(0.03f, 2.12f, -0.185f), new Vector3(0.02f, 0.08f, 0.005f), dark, false, 0f, 70f);
        Cube(t, "HandMinute", new Vector3(0f, 2.17f, -0.19f), new Vector3(0.015f, 0.12f, 0.005f), dark, false);
        Cube(t, "PendulumWindow", new Vector3(0f, 1.3f, -0.155f), new Vector3(0.28f, 0.9f, 0.01f), dark, false);
        Prim(PrimitiveType.Cylinder, t, "Pendulum", new Vector3(0f, 0.95f, -0.165f), new Vector3(0.14f, 0.004f, 0.14f), brass).transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        Cube(t, "PendulumRod", new Vector3(0f, 1.2f, -0.162f), new Vector3(0.012f, 0.5f, 0.004f), brass, false);
    }

    void BuildGlobe(Transform root, Vector3 pos)
    {
        GameObject g = Holder("Globe", root, pos, 0f);
        Transform t = g.transform;
        Prim(PrimitiveType.Cylinder, t, "StandBase", new Vector3(0f, 0.03f, 0f), new Vector3(0.4f, 0.03f, 0.4f), darkWood);
        Prim(PrimitiveType.Cylinder, t, "StandPole", new Vector3(0f, 0.5f, 0f), new Vector3(0.04f, 0.45f, 0.04f), darkWood);
        Prim(PrimitiveType.Cylinder, t, "StandRing", new Vector3(0f, 1.0f, 0f), new Vector3(0.46f, 0.008f, 0.46f), brass);
        Prim(PrimitiveType.Sphere, t, "Ball", new Vector3(0f, 1.0f, 0f), new Vector3(0.4f, 0.4f, 0.4f), globeMat);
    }

    // yaw: 0 = on the north wall, 180 = south wall (front faces into the room)
    void Painting(Transform root, Vector3 pos, float yaw, float w, float h)
    {
        GameObject g = Holder("Painting", root, pos, yaw);
        Transform t = g.transform;
        Cube(t, "Frame", new Vector3(0f, 0f, 0f), new Vector3(w + 0.14f, h + 0.14f, 0.04f), darkWood, false);
        Cube(t, "Canvas", new Vector3(0f, 0f, -0.021f), new Vector3(w, h, 0.01f), artMat, false);
    }

    // ---------- the puzzle (unchanged behaviour) ----------
    void BuildPuzzle(Transform root)
    {
        Digit(root, "UV_North", northDigit, new Vector3(-6.5f, digitY, 3.855f), 0f);
        Digit(root, "UV_South", southDigit, new Vector3(-8.0f, digitY, -3.855f), 180f);
        Digit(root, "UV_East", eastDigit, new Vector3(-3.145f, digitY, 2.5f), 90f);
        Digit(root, "UV_West", westDigit, new Vector3(-12.855f, digitY, 0f), -90f);

        string code = "" + northDigit + southDigit + eastDigit + westDigit;

        // Side table by the north wall with the paper
        GameObject st = Holder("SideTable", root, new Vector3(-5f, 0f, 3.4f), 0f);
        Cube(st.transform, "Top", new Vector3(0f, 0.73f, 0f), new Vector3(0.8f, 0.04f, 0.6f), wood, true);
        Cube(st.transform, "Shelf", new Vector3(0f, 0.2f, 0f), new Vector3(0.72f, 0.03f, 0.52f), wood, false);
        foreach (float x in new[] { -0.36f, 0.36f })
            foreach (float z in new[] { -0.26f, 0.26f })
                Cube(st.transform, "Leg", new Vector3(x, 0.355f, z), new Vector3(0.04f, 0.71f, 0.04f), wood, false);

        GameObject sheet = Cube(root, "Paper_Order", new Vector3(-5f, 0.755f, 3.4f), new Vector3(0.3f, 0.01f, 0.4f), paper, false, 12f);
        BoxCollider bc = sheet.AddComponent<BoxCollider>();
        bc.isTrigger = true;
        bc.size = new Vector3(1f, 6f, 1f);
        sheet.AddComponent<ReadableNote>().text =
            "Scrawled on a scrap of paper:\n\n" +
            "The safe code is four numbers. I wrote one on every wall in ink you can only see under a light.\n\n" +
            "Read them in this order:\n" +
            "1st  the wall on your right as you walk in\n" +
            "2nd  the wall on your left as you walk in\n" +
            "3rd  the wall the door is in\n" +
            "4th  the wall straight ahead as you walk in";

        // Safe on the east wall, south of the doorway
        GameObject safeObj = new GameObject("Safe");
        safeObj.transform.SetParent(root, false);
        safeObj.transform.localPosition = new Vector3(-3.45f, 0f, -2.6f);
        Transform s = safeObj.transform;
        Cube(s, "Back", new Vector3(0.235f, 0.4f, 0f), new Vector3(0.03f, 0.8f, 0.7f), safeMat, true);
        Cube(s, "Top", new Vector3(0f, 0.785f, 0f), new Vector3(0.5f, 0.03f, 0.7f), safeMat, true);
        Cube(s, "Bottom", new Vector3(0f, 0.015f, 0f), new Vector3(0.5f, 0.03f, 0.7f), safeMat, true);
        Cube(s, "SideA", new Vector3(0f, 0.4f, -0.335f), new Vector3(0.5f, 0.8f, 0.03f), safeMat, true);
        Cube(s, "SideB", new Vector3(0f, 0.4f, 0.335f), new Vector3(0.5f, 0.8f, 0.03f), safeMat, true);

        Transform hinge = new GameObject("SafeHinge").transform;
        hinge.SetParent(s, false);
        hinge.localPosition = new Vector3(-0.235f, 0f, -0.335f);
        Cube(hinge, "SafeDoor", new Vector3(0f, 0.4f, 0.335f), new Vector3(0.03f, 0.76f, 0.64f), safeMat, true);
        Cube(hinge, "Display", new Vector3(-0.02f, 0.5f, 0.335f), new Vector3(0.01f, 0.14f, 0.3f), dark, false);
        Cube(hinge, "Handle", new Vector3(-0.03f, 0.3f, 0.55f), new Vector3(0.03f, 0.12f, 0.04f), brass, false);

        GameObject key = PickupItem.MakeKey(keyNumber, s, new Vector3(0f, 0.1f, 0f));
        key.SetActive(false);

        KitchenSafe safe = safeObj.AddComponent<KitchenSafe>();
        safe.code = code;
        safe.doorHinge = hinge;
        safe.reward = key;
        safe.openAngle = -90f;
    }

    void Digit(Transform root, string name, int value, Vector3 pos, float yaw)
    {
        GameObject g = BlockText.Create(root, value.ToString(), pos, yaw, 0.5f, uv);
        g.name = name;
        g.AddComponent<UVMark>();
    }

    [ContextMenu("Remove Room 3 Study")]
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
