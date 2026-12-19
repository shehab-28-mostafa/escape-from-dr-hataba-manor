using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

// Room 1 as a furnished LIVING ROOM (the room behind Door 1, x -13..-3, z -12..-4). New file: it does not replace
// Room1Builder or DoorBuilder, so your manual changes to the old Room 1 are safe.
// PadlockBox.cs, HingedDoor.cs, PickupItem.cs, ReadableNote.cs and BlockText.cs are reused unchanged.
//
// HOW TO USE
//   1. Do NOT delete the old "Room1 Puzzle" object. Untick its checkbox in the Inspector (deactivate it) so it
//      keeps your edits but does not overlap the new room. (DoorBuilder > Remove Room 1 Puzzle would delete it.)
//   2. Add this component to EscapeHouse, then use its three-dot menu: Build Room 1 Living / Remove Room 1 Living.
// Everything is created under one object "Room1 Living". Nothing from other rooms is touched.
//
// SOLUTION (same puzzle, code 3951):
//   1. The note on the coffee table: the box needs four numbers, the order is in the locked cabinet, the key is high up.
//   2. The Brass Key lies on top of the bookshelf. 3. The cabinet note gives the order: cushions on the sofa,
//   the hour the clock stopped at, the red books on the shelf, the doors out of this room.
//   4. 3 cushions on the sofa, clock stopped at 9:00, 5 red books, 1 door  ->  3951. 5. The padlock box opens: Key 2.
// Rules kept for the puzzle: exactly 3 loose cushions on the sofa (a 4th decoy lies on the floor), no other clock,
// no other door, and no other red books anywhere. The shelf has extra books, but never red ones.
public class Room1LivingBuilder : MonoBehaviour
{
    public const string RootName = "Room1 Living";

    public Vector3 boxPosition = new Vector3(-8f, 0.5f, -8f);   // padlock box on the coffee table
    public string code = "3951";
    public bool fillerBooks = true;           // untick for just the original 9 books (5 red)
    public float roomLightIntensity = 0.7f;   // set to 0 for a very dark room

    const float X0 = -12.875f, X1 = -3.125f, ZN = -4.125f, ZS = -11.875f;   // inner wall faces
    const float I = 0.04f;                                                    // furniture stands this far off the wall

    Material wood, darkWood, sofaMat, velvet, brass, paper, red, blue, green, orange, white, dark, cream, glass, shade, plant, pot,
             artMat, art2Mat, floorMat, wainMat, plasterMat, rugMat, tvScreen, sofaRed, tableWood, cabinetWood;
    Material[] fillers;

    [ContextMenu("Build Room 1 Living")]
    public void Build()
    {
        Remove();

        GameObject rootObj = new GameObject(RootName);
        rootObj.transform.SetParent(transform, false);
#if UNITY_EDITOR
        if (!Application.isPlaying) Undo.RegisterCreatedObjectUndo(rootObj, "Room 1 Living");
#endif
        Transform root = rootObj.transform;

        GameObject probe = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Material src = probe.GetComponent<Renderer>().sharedMaterial;
        if (Application.isPlaying) Destroy(probe); else DestroyImmediate(probe);

        wood = Tint(src, 0.50f, 0.34f, 0.18f);
        darkWood = Tint(src, 0.30f, 0.18f, 0.09f);
        tableWood = Tint(src, 0.54f, 0.35f, 0.17f);
        cabinetWood = Tint(src, 0.42f, 0.27f, 0.14f);
        sofaRed = Tint(src, 0.48f, 0.18f, 0.15f);
        sofaMat = sofaRed;
        velvet = Tint(src, 0.20f, 0.38f, 0.42f);
        brass = Tint(src, 0.85f, 0.65f, 0.15f);
        paper = Tint(src, 0.96f, 0.93f, 0.78f);
        red = Tint(src, 0.75f, 0.10f, 0.10f);
        blue = Tint(src, 0.12f, 0.30f, 0.65f);
        green = Tint(src, 0.15f, 0.50f, 0.25f);
        orange = Tint(src, 0.90f, 0.50f, 0.10f);
        white = Tint(src, 0.95f, 0.95f, 0.92f);
        dark = Tint(src, 0.08f, 0.08f, 0.08f);
        cream = Tint(src, 0.90f, 0.86f, 0.74f);
        glass = Tint(src, 0.75f, 0.88f, 0.95f);
        shade = Tint(src, 0.92f, 0.82f, 0.55f);
        plant = Tint(src, 0.20f, 0.45f, 0.20f);
        pot = Tint(src, 0.60f, 0.32f, 0.20f);
        artMat = Tint(src, 0.50f, 0.70f, 0.50f);
        art2Mat = Tint(src, 0.60f, 0.45f, 0.35f);
        floorMat = Tint(src, 0.68f, 0.52f, 0.34f);
        wainMat = Tint(src, 0.30f, 0.38f, 0.44f);
        plasterMat = Tint(src, 0.90f, 0.86f, 0.76f);
        rugMat = Tint(src, 0.80f, 0.74f, 0.62f);
        tvScreen = Tint(src, 0.04f, 0.05f, 0.08f);
        // filler book colours: bright and varied, but none of them red, orange, pink, maroon or brown,
        // so the only red books on the shelf are the 5 puzzle books
        fillers = new[]
        {
            Tint(src, 0.10f, 0.30f, 0.80f),   // royal blue
            Tint(src, 0.15f, 0.65f, 0.85f),   // sky blue
            Tint(src, 0.05f, 0.60f, 0.30f),   // emerald green
            Tint(src, 0.55f, 0.80f, 0.15f),   // lime green
            Tint(src, 0.95f, 0.85f, 0.15f),   // yellow
            Tint(src, 0.50f, 0.20f, 0.70f),   // purple
            Tint(src, 0.25f, 0.20f, 0.65f),   // indigo
            Tint(src, 0.10f, 0.70f, 0.65f),   // turquoise
            Tint(src, 0.95f, 0.95f, 0.95f),   // white
            Tint(src, 0.10f, 0.10f, 0.12f),   // black
            Tint(src, 0.55f, 0.57f, 0.60f),   // grey
            Tint(src, 0.10f, 0.15f, 0.40f)    // navy
        };

        if (roomLightIntensity > 0f)
        {
            GameObject lo = new GameObject("Room1 Light");
            lo.transform.SetParent(root, false);
            lo.transform.localPosition = new Vector3(-8f, 2.5f, -8f);
            Light l = lo.AddComponent<Light>();
            l.type = LightType.Point;
            l.range = 14f;
            l.intensity = roomLightIntensity;
            l.color = new Color(1f, 0.93f, 0.8f);
        }

        BuildShell(root);
        BuildFurniture(root);
        BuildPuzzle(root);
    }

    // ---------- floor, panelling, trim, pendant ----------
    void BuildShell(Transform root)
    {
        Cube(root, "FloorPlanks", new Vector3(-8f, 0.006f, -8f), new Vector3(9.75f, 0.012f, 7.75f), floorMat, false);

        float cx = -8f, len = X1 - X0, zc = -8f, zl = ZN - ZS;
        zl = Mathf.Abs(zl);
        Strip(root, "N", new Vector3(cx, 0f, ZN), len, 0f);
        Strip(root, "S", new Vector3(cx, 0f, ZS), len, 180f);
        Strip(root, "W", new Vector3(X0, 0f, zc), zl, -90f);
        // east wall: the doorway to the hall (z -8.8..-7.2) is left open
        float seg = 3.075f;
        Strip(root, "E1", new Vector3(X1, 0f, ZS + seg / 2f), seg, 90f);
        Strip(root, "E2", new Vector3(X1, 0f, ZN - seg / 2f), seg, 90f);

        Cube(root, "Crown_N", new Vector3(cx, 3.14f, ZN - 0.04f), new Vector3(len, 0.12f, 0.08f), cream, false);
        Cube(root, "Crown_S", new Vector3(cx, 3.14f, ZS + 0.04f), new Vector3(len, 0.12f, 0.08f), cream, false);
        Cube(root, "Crown_W", new Vector3(X0 + 0.04f, 3.14f, zc), new Vector3(0.08f, 0.12f, zl), cream, false);
        Cube(root, "Crown_E", new Vector3(X1 - 0.04f, 3.14f, zc), new Vector3(0.08f, 0.12f, zl), cream, false);

        // pendant light over the coffee table
        Prim(PrimitiveType.Cylinder, root, "PendantRod", new Vector3(-8f, 2.95f, -8f), new Vector3(0.02f, 0.25f, 0.02f), brass);
        Prim(PrimitiveType.Cylinder, root, "PendantShade", new Vector3(-8f, 2.68f, -8f), new Vector3(0.75f, 0.06f, 0.75f), shade);
        Prim(PrimitiveType.Cylinder, root, "PendantGlow", new Vector3(-8f, 2.615f, -8f), new Vector3(0.6f, 0.004f, 0.6f), cream);
    }

    // wall strip: wainscot (1.0 high), chair rail, baseboard and plaster above. Local -z points into the room.
    void Strip(Transform root, string tag, Vector3 wallPoint, float length, float yaw)
    {
        GameObject h = Holder("Strip_" + tag, root, wallPoint, yaw);
        Transform t = h.transform;
        Cube(t, "Wainscot_" + tag, new Vector3(0f, 0.5f, -0.015f), new Vector3(length, 1.0f, 0.03f), wainMat, false);
        Cube(t, "ChairRail_" + tag, new Vector3(0f, 1.025f, -0.025f), new Vector3(length, 0.05f, 0.05f), darkWood, false);
        Cube(t, "Baseboard_" + tag, new Vector3(0f, 0.07f, -0.02f), new Vector3(length, 0.14f, 0.04f), darkWood, false);
        Cube(t, "Plaster_" + tag, new Vector3(0f, 2.075f, -0.002f), new Vector3(length, 2.05f, 0.004f), plasterMat, false);
    }

    // ---------- furniture ----------
    void BuildFurniture(Transform root)
    {
        Cube(root, "Rug", new Vector3(-8f, 0.022f, -9f), new Vector3(3.6f, 0.02f, 3.0f), rugMat, false);

        BuildSofa(root, new Vector3(-8f, 0f, -10.5f));
        BuildCoffeeTable(root, new Vector3(-8f, 0f, -8f));
        BuildArmchair(root, new Vector3(-11.9f, 0f, -8f));
        BuildSideTable(root, new Vector3(-9.95f, 0f, -10.75f), true);
        BuildSideTable(root, new Vector3(-6.05f, 0f, -10.75f), false);
        BuildTvUnit(root, new Vector3(-5.6f, 0f, ZN - I - 0.225f));
        BuildEastConsole(root, new Vector3(X1 - I - 0.2f, 0f, -5.8f));

        Plant(root, new Vector3(-12.3f, 0f, -5.5f));
        Plant(root, new Vector3(-3.7f, 0f, -4.6f));
        Plant(root, new Vector3(-3.6f, 0f, -11.25f));
        FloorLamp(root, new Vector3(-12.4f, 0f, -11.3f));

        Painting(root, new Vector3(-8f, 2.0f, ZS + I + 0.02f), 180f, 1.8f, 0.8f, true);
        Painting(root, new Vector3(X0 + I + 0.02f, 1.8f, -8f), -90f, 1.4f, 0.9f, false);
        Painting(root, new Vector3(X1 - I - 0.02f, 1.8f, -10.3f), 90f, 0.9f, 0.7f, true);
    }

    // Sofa against the south wall, facing north. Local axes = world axes.
    void BuildSofa(Transform root, Vector3 pos)
    {
        GameObject g = Holder("Sofa", root, pos, 0f);
        Transform t = g.transform;
        Cube(t, "Base", new Vector3(0f, 0.275f, 0f), new Vector3(3.0f, 0.35f, 1.0f), sofaMat, true);
        Cube(t, "SeatPad", new Vector3(0f, 0.525f, 0.05f), new Vector3(2.4f, 0.15f, 0.85f), sofaMat, false);
        Cube(t, "ArmL", new Vector3(-1.35f, 0.4f, 0f), new Vector3(0.3f, 0.6f, 1.0f), sofaMat, true);
        Cube(t, "ArmR", new Vector3(1.35f, 0.4f, 0f), new Vector3(0.3f, 0.6f, 1.0f), sofaMat, true);
        Cube(t, "Back", new Vector3(0f, 0.9f, -0.5f), new Vector3(3.0f, 0.7f, 0.3f), sofaMat, true);
        foreach (float x in new[] { -1.4f, 1.4f })
            foreach (float z in new[] { -0.4f, 0.4f })
                Cube(t, "Leg", new Vector3(x, 0.05f, z), new Vector3(0.08f, 0.1f, 0.08f), darkWood, false);
    }

    void BuildCoffeeTable(Transform root, Vector3 pos)
    {
        GameObject g = Holder("CoffeeTable", root, pos, 0f);
        Transform t = g.transform;
        Cube(t, "Top", new Vector3(0f, 0.47f, 0f), new Vector3(1.6f, 0.06f, 0.9f), tableWood, true);   // top surface at y 0.5
        Cube(t, "Shelf", new Vector3(0f, 0.2f, 0f), new Vector3(1.4f, 0.03f, 0.7f), tableWood, false);
        foreach (float x in new[] { -0.72f, 0.72f })
            foreach (float z in new[] { -0.38f, 0.38f })
                Cube(t, "Leg", new Vector3(x, 0.22f, z), new Vector3(0.06f, 0.44f, 0.06f), tableWood, false);
    }

    // Local -z is the front (the way you face when sitting).
    void BuildArmchair(Transform root, Vector3 pos)
    {
        GameObject g = Holder("Armchair", root, pos, -90f);   // faces east, toward the coffee table
        Transform t = g.transform;
        Cube(t, "Base", new Vector3(0f, 0.24f, 0f), new Vector3(0.9f, 0.28f, 0.85f), velvet, true);
        Cube(t, "SeatPad", new Vector3(0f, 0.43f, -0.05f), new Vector3(0.62f, 0.1f, 0.6f), velvet, false);
        Cube(t, "BackRest", new Vector3(0f, 0.7f, 0.32f), new Vector3(0.9f, 0.6f, 0.18f), velvet, true);
        Cube(t, "ArmL", new Vector3(-0.38f, 0.5f, -0.02f), new Vector3(0.14f, 0.3f, 0.75f), velvet, true);
        Cube(t, "ArmR", new Vector3(0.38f, 0.5f, -0.02f), new Vector3(0.14f, 0.3f, 0.75f), velvet, true);
        foreach (float x in new[] { -0.4f, 0.4f })
            foreach (float z in new[] { -0.38f, 0.38f })
                Cube(t, "Foot", new Vector3(x, 0.05f, z), new Vector3(0.07f, 0.1f, 0.07f), darkWood, false);
    }

    void BuildSideTable(Transform root, Vector3 pos, bool withLight)
    {
        GameObject g = Holder("SideTable", root, pos, 0f);
        Transform t = g.transform;
        Cube(t, "Top", new Vector3(0f, 0.58f, 0f), new Vector3(0.5f, 0.04f, 0.5f), wood, true);
        Cube(t, "Shelf", new Vector3(0f, 0.2f, 0f), new Vector3(0.44f, 0.03f, 0.44f), wood, false);
        foreach (float x in new[] { -0.22f, 0.22f })
            foreach (float z in new[] { -0.22f, 0.22f })
                Cube(t, "Leg", new Vector3(x, 0.28f, z), new Vector3(0.04f, 0.56f, 0.04f), wood, false);

        GameObject d = Holder("SideTableDecor", root, pos, 0f);
        Prim(PrimitiveType.Cylinder, d.transform, "LampBase", new Vector3(0f, 0.62f, 0f), new Vector3(0.14f, 0.015f, 0.14f), brass);
        Prim(PrimitiveType.Cylinder, d.transform, "LampPole", new Vector3(0f, 0.78f, 0f), new Vector3(0.025f, 0.15f, 0.025f), brass);
        Prim(PrimitiveType.Cylinder, d.transform, "LampShade", new Vector3(0f, 0.97f, 0f), new Vector3(0.24f, 0.08f, 0.24f), shade);
        if (withLight)
        {
            GameObject lg = new GameObject("LampLight");
            lg.transform.SetParent(d.transform, false);
            lg.transform.localPosition = new Vector3(0f, 0.95f, 0f);
            Light l = lg.AddComponent<Light>();
            l.type = LightType.Point;
            l.range = 4f;
            l.intensity = 0.5f;
            l.color = new Color(1f, 0.85f, 0.6f);
        }
    }

    // Low TV unit and wall-mounted TV on the north wall, right of the clock. Local -z points into the room.
    void BuildTvUnit(Transform root, Vector3 pos)
    {
        GameObject g = Holder("TvUnit", root, pos, 0f);
        Transform t = g.transform;
        Cube(t, "Body", new Vector3(0f, 0.275f, 0f), new Vector3(1.8f, 0.55f, 0.45f), wood, true);
        Cube(t, "TopSlab", new Vector3(0f, 0.57f, 0f), new Vector3(1.86f, 0.04f, 0.49f), wood, true);
        foreach (float x in new[] { -0.3f, 0.3f })
            Cube(t, "Seam", new Vector3(x, 0.275f, -0.228f), new Vector3(0.01f, 0.5f, 0.01f), dark, false);
        foreach (float x in new[] { -0.45f, -0.15f, 0.15f, 0.45f })
            Cube(t, "Handle", new Vector3(x, 0.35f, -0.235f), new Vector3(0.03f, 0.1f, 0.03f), brass, false);

        GameObject tv = Holder("TvSet", root, new Vector3(pos.x, 0f, ZN - I), 0f);
        Cube(tv.transform, "Bezel", new Vector3(0f, 1.45f, -0.03f), new Vector3(1.32f, 0.77f, 0.05f), dark, false);
        Cube(tv.transform, "Screen", new Vector3(0f, 1.45f, -0.06f), new Vector3(1.24f, 0.69f, 0.01f), tvScreen, false);
        Cube(tv.transform, "Soundbar", new Vector3(0f, 0.62f, -0.2f), new Vector3(0.9f, 0.06f, 0.1f), dark, false);
    }

    // East wall, north of the doorway. Local -z points into the room (west).
    void BuildEastConsole(Transform root, Vector3 pos)
    {
        GameObject g = Holder("EastConsole", root, pos, 90f);
        Transform t = g.transform;
        Cube(t, "Body", new Vector3(0f, 0.4f, 0f), new Vector3(1.2f, 0.8f, 0.4f), wood, true);
        Cube(t, "TopSlab", new Vector3(0f, 0.82f, 0f), new Vector3(1.26f, 0.04f, 0.44f), wood, true);
        Cube(t, "Seam", new Vector3(0f, 0.4f, -0.205f), new Vector3(0.01f, 0.7f, 0.01f), dark, false);
        foreach (float x in new[] { -0.1f, 0.1f })
            Cube(t, "Handle", new Vector3(x, 0.55f, -0.215f), new Vector3(0.03f, 0.1f, 0.03f), brass, false);

        GameObject d = Holder("EastConsoleDecor", root, pos, 90f);
        Prim(PrimitiveType.Cylinder, d.transform, "Vase", new Vector3(-0.4f, 0.97f, 0f), new Vector3(0.14f, 0.12f, 0.14f), glass);
        Prim(PrimitiveType.Sphere, d.transform, "Leaves", new Vector3(-0.4f, 1.2f, 0f), new Vector3(0.28f, 0.22f, 0.28f), plant);
        Cube(d.transform, "Frame", new Vector3(0.35f, 1.0f, 0f), new Vector3(0.22f, 0.3f, 0.02f), brass, false, 10f);
        Cube(d.transform, "FramePhoto", new Vector3(0.35f, 1.0f, -0.012f), new Vector3(0.17f, 0.25f, 0.005f), cream, false, 10f);
    }

    void Plant(Transform root, Vector3 pos)
    {
        GameObject g = Holder("Plant", root, pos, 0f);
        Transform t = g.transform;
        Prim(PrimitiveType.Cylinder, t, "Pot", new Vector3(0f, 0.2f, 0f), new Vector3(0.38f, 0.2f, 0.38f), pot);
        Prim(PrimitiveType.Sphere, t, "Foliage", new Vector3(0f, 0.7f, 0f), new Vector3(0.6f, 0.6f, 0.6f), plant);
        Prim(PrimitiveType.Sphere, t, "Foliage", new Vector3(0.12f, 1.05f, 0.05f), new Vector3(0.4f, 0.4f, 0.4f), plant);
        Prim(PrimitiveType.Sphere, t, "Foliage", new Vector3(-0.1f, 0.5f, -0.1f), new Vector3(0.35f, 0.35f, 0.35f), plant);
    }

    void FloorLamp(Transform root, Vector3 pos)
    {
        GameObject g = Holder("FloorLamp", root, pos, 0f);
        Transform t = g.transform;
        Prim(PrimitiveType.Cylinder, t, "LampBase", new Vector3(0f, 0.02f, 0f), new Vector3(0.3f, 0.02f, 0.3f), brass);
        Prim(PrimitiveType.Cylinder, t, "LampPole", new Vector3(0f, 0.8f, 0f), new Vector3(0.03f, 0.78f, 0.03f), brass);
        Prim(PrimitiveType.Cylinder, t, "LampShade", new Vector3(0f, 1.65f, 0f), new Vector3(0.42f, 0.14f, 0.42f), shade);
    }

    // yaw: 0 = north wall, 180 = south wall, -90 = west wall, 90 = east wall (front faces into the room)
    void Painting(Transform root, Vector3 pos, float yaw, float w, float h, bool second)
    {
        GameObject g = Holder("Painting", root, pos, yaw);
        Transform t = g.transform;
        Cube(t, "Frame", new Vector3(0f, 0f, 0f), new Vector3(w + 0.14f, h + 0.14f, 0.04f), brass, false);
        Cube(t, second ? "Canvas2" : "Canvas", new Vector3(0f, 0f, -0.021f), new Vector3(w, h, 0.01f), second ? art2Mat : artMat, false);
    }

    // ---------- the puzzle ----------
    void BuildPuzzle(Transform root)
    {
        // Padlock box on the coffee table (holds Key 2)
        PadlockBox.Build(root, boxPosition, code, 2);

        // Note on the coffee table
        Note(root, "Note_Table", new Vector3(-8.55f, 0.505f, -8.35f), 15f,
             "A note:\n\nThe box on the table needs four numbers.\n" +
             "The order is written down inside the locked cabinet.\n\n" +
             "The brass key? I put it somewhere high, out of the kids' reach.");

        // Cushions: exactly 3 on the sofa, 1 decoy on the floor
        Cube(root, "Cushion1", new Vector3(-9.0f, 0.68f, -10.4f), new Vector3(0.7f, 0.16f, 0.4f), red, false);
        Cube(root, "Cushion2", new Vector3(-8.0f, 0.68f, -10.4f), new Vector3(0.7f, 0.16f, 0.4f), blue, false);
        Cube(root, "Cushion3", new Vector3(-7.0f, 0.68f, -10.4f), new Vector3(0.7f, 0.16f, 0.4f), orange, false);
        Cube(root, "CushionOnFloor", new Vector3(-5.8f, 0.08f, -9.6f), new Vector3(0.7f, 0.16f, 0.4f), green, false, 20f);

        BuildClock(root, new Vector3(-8f, 2.1f, -4.15f));
        Vector3 shelf = BuildBookshelf(root, new Vector3(-11f, 0f, -4.41f));

        // Brass key on top of the bookshelf (top surface at y 2.2)
        GameObject brassKey = PickupItem.MakeKey(0, root, new Vector3(shelf.x - 0.4f, 2.22f, shelf.z - 0.18f));
        brassKey.name = "BrassKey";
        brassKey.GetComponent<PickupItem>().itemName = "Brass Key";

        BuildCabinet(root, new Vector3(-11.3f, 0f, -11.625f));
    }

    // Wall clock stopped at 9:00 (hour hand to the 9, minute hand to the 12), facing the room (-z).
    void BuildClock(Transform parent, Vector3 pos)
    {
        Transform clock = new GameObject("Clock").transform;
        clock.SetParent(parent, false);
        clock.localPosition = pos;

        Cylinder(clock, "Frame", new Vector3(0f, 0f, 0.02f), 0.78f, brass);
        Cylinder(clock, "Rim", new Vector3(0f, 0f, 0.015f), 0.70f, dark);
        Cylinder(clock, "Face", Vector3.zero, 0.62f, white);

        BlockText.Create(clock, "12", new Vector3(0f, 0.2f, -0.03f), 0f, 0.1f, dark);
        BlockText.Create(clock, "3", new Vector3(0.2f, 0f, -0.03f), 0f, 0.1f, dark);
        BlockText.Create(clock, "6", new Vector3(0f, -0.2f, -0.03f), 0f, 0.1f, dark);
        BlockText.Create(clock, "9", new Vector3(-0.2f, 0f, -0.03f), 0f, 0.1f, dark);

        for (int i = 0; i < 12; i++)   // small minute-hour ticks between the numerals
        {
            if (i % 3 == 0) continue;
            float a = i * Mathf.PI / 6f;
            Cube(clock, "Tick", new Vector3(Mathf.Sin(a) * 0.26f, Mathf.Cos(a) * 0.26f, -0.03f), new Vector3(0.015f, 0.04f, 0.008f), dark, false, 0f, -i * 30f);
        }

        Cube(clock, "HourHand", new Vector3(-0.075f, 0f, -0.035f), new Vector3(0.15f, 0.035f, 0.01f), dark, false);
        Cube(clock, "MinuteHand", new Vector3(0f, 0.1f, -0.05f), new Vector3(0.022f, 0.22f, 0.01f), dark, false);
        Cube(clock, "Hub", new Vector3(0f, 0f, -0.06f), new Vector3(0.05f, 0.05f, 0.01f), dark, false);
    }

    // Open bookshelf, 2.4 x 2.2, cabinet doors at the bottom. Returns the centre of the top (for the key).
    Vector3 BuildBookshelf(Transform root, Vector3 pos)
    {
        GameObject g = Holder("Bookshelf", root, pos, 0f);   // front faces -z (into the room)
        Transform t = g.transform;
        Cube(t, "SideL", new Vector3(-1.18f, 1.1f, 0f), new Vector3(0.04f, 2.2f, 0.5f), darkWood, true);
        Cube(t, "SideR", new Vector3(1.18f, 1.1f, 0f), new Vector3(0.04f, 2.2f, 0.5f), darkWood, true);
        Cube(t, "Top", new Vector3(0f, 2.175f, 0f), new Vector3(2.46f, 0.05f, 0.54f), darkWood, true);
        Cube(t, "Back", new Vector3(0f, 1.1f, 0.24f), new Vector3(2.4f, 2.2f, 0.02f), darkWood, true);
        Cube(t, "CabinetBlock", new Vector3(0f, 0.25f, 0f), new Vector3(2.32f, 0.5f, 0.46f), darkWood, true);
        Cube(t, "ShelfDoor", new Vector3(-0.58f, 0.25f, -0.235f), new Vector3(1.12f, 0.44f, 0.015f), darkWood, false);
        Cube(t, "ShelfDoor", new Vector3(0.58f, 0.25f, -0.235f), new Vector3(1.12f, 0.44f, 0.015f), darkWood, false);
        Cube(t, "Knob", new Vector3(-0.08f, 0.25f, -0.25f), new Vector3(0.03f, 0.03f, 0.03f), brass, false);
        Cube(t, "Knob", new Vector3(0.08f, 0.25f, -0.25f), new Vector3(0.03f, 0.03f, 0.03f), brass, false);

        float[] boardY = { 0.525f, 1.025f, 1.525f };           // tops at 0.54, 1.04, 1.54
        for (int i = 0; i < 3; i++)
            Cube(t, "Board", new Vector3(0f, boardY[i], 0f), new Vector3(2.32f, 0.03f, 0.46f), darkWood, false);

        // Book rows, top row first. Red books keep the original order: 2 red, 1 red + 1 orange, 2 red.
        // Each entry: position index in the row -> colour (r = red, o = orange)
        string[] special = { "2r,7r", "4r,6o", "1r,9r" };
        float[] rowBase = { 1.54f, 1.04f, 0.54f };
        for (int row = 0; row < 3; row++)
        {
            if (fillerBooks) BookRowFull(t, rowBase[row], row, special[row]);
            else BookRowDisplay(t, rowBase[row], row);
        }
        return new Vector3(pos.x, 2.2f, pos.z);
    }

    void BookRowFull(Transform shelf, float baseY, int row, string special)
    {
        System.Random rnd = new System.Random(100 + row);
        int count = 18;
        float x = -1.14f;
        float avail = 2.28f;
        float slot = avail / count;
        Material previous = null;
        for (int i = 1; i <= count; i++)
        {
            float w = slot - 0.006f;
            float h = 0.30f + (float)rnd.NextDouble() * 0.10f;
            float d = 0.24f;
            string name = "Book_";
            Material m = fillers[rnd.Next(fillers.Length)];
            while (m == previous) m = fillers[rnd.Next(fillers.Length)];   // never the same colour twice in a row
            foreach (string s in special.Split(','))
            {
                if (int.Parse(s.Substring(0, s.Length - 1)) != i) continue;
                char c = s[s.Length - 1];
                m = c == 'r' ? red : orange;
                name = c == 'r' ? "RedBook" : "OrangeBook";
                h = 0.40f;
            }
            Cube(shelf, name, new Vector3(x + w / 2f, baseY + h / 2f, -0.02f), new Vector3(w, h, d), m, false);

            // two thin label bands on the spine (gold, or black on light books). They are not red.
            Material lab = m.color.grayscale > 0.6f ? dark : brass;
            float zSpine = -0.02f - d / 2f - 0.003f;
            Cube(shelf, "BookLabel", new Vector3(x + w / 2f, baseY + h * 0.68f, zSpine), new Vector3(w * 0.85f, 0.05f, 0.006f), lab, false);
            Cube(shelf, "BookLabel", new Vector3(x + w / 2f, baseY + h * 0.25f, zSpine), new Vector3(w * 0.85f, 0.015f, 0.006f), lab, false);

            if (name == "Book_") previous = m;
            else previous = null;
            x += slot;
        }
    }

    // Fallback: the original 9 books, three per row, facing the room
    void BookRowDisplay(Transform shelf, float baseY, int row)
    {
        Material[] all = { red, blue, red, green, red, orange, red, blue, red };
        for (int col = 0; col < 3; col++)
        {
            Material m = all[row * 3 + col];
            string name = m == red ? "RedBook" : (m == orange ? "OrangeBook" : "Book_");
            Cube(shelf, name, new Vector3(-0.75f + col * 0.75f, baseY + 0.21f, -0.1f), new Vector3(0.5f, 0.42f, 0.1f), m, false);
        }
    }

    // Locked cabinet against the south wall: 1 wide, 1 tall, 0.45 deep, front faces +z.
    void BuildCabinet(Transform parent, Vector3 pos)
    {
        Transform cab = new GameObject("Cabinet").transform;
        cab.SetParent(parent, false);
        cab.localPosition = pos;

        Cube(cab, "Back", new Vector3(0f, 0.5f, -0.21f), new Vector3(1f, 1f, 0.03f), cabinetWood, true);
        Cube(cab, "SideA", new Vector3(-0.485f, 0.5f, 0f), new Vector3(0.03f, 1f, 0.45f), cabinetWood, true);
        Cube(cab, "SideB", new Vector3(0.485f, 0.5f, 0f), new Vector3(0.03f, 1f, 0.45f), cabinetWood, true);
        Cube(cab, "Top", new Vector3(0f, 0.985f, 0f), new Vector3(1f, 0.03f, 0.45f), cabinetWood, true);
        Cube(cab, "Bottom", new Vector3(0f, 0.015f, 0f), new Vector3(1f, 0.03f, 0.45f), cabinetWood, true);
        Cube(cab, "TopSlab", new Vector3(0f, 1.02f, 0.01f), new Vector3(1.08f, 0.04f, 0.5f), cabinetWood, true);

        Note(cab, "Note_Cabinet", new Vector3(0f, 0.04f, 0f), 10f,
             "Dad's rule for the box:\n\n" +
             "1st  the cushions on the sofa\n" +
             "2nd  the hour the clock stopped at\n" +
             "3rd  the red books on the shelf\n" +
             "4th  the doors leading out of this room\n\n" +
             "Count carefully. Only what is on the sofa counts.");

        // The locked door, hinged on its left edge, swinging into the room
        Transform hinge = new GameObject("CabinetHinge").transform;
        hinge.SetParent(cab, false);
        hinge.localPosition = new Vector3(-0.5f, 0f, 0.225f);

        GameObject panel = Cube(hinge, "CabinetDoor", new Vector3(0.5f, 0.5f, 0f), new Vector3(1f, 0.97f, 0.03f), cabinetWood, true);
        Cube(hinge, "DoorInset", new Vector3(0.5f, 0.5f, 0.02f), new Vector3(0.78f, 0.74f, 0.01f), cabinetWood, false);
        Cube(hinge, "Handle", new Vector3(0.9f, 0.5f, 0.03f), new Vector3(0.04f, 0.14f, 0.03f), brass, false);

        HingedDoor door = panel.AddComponent<HingedDoor>();
        door.hinge = hinge;
        door.openAngle = -90f;
        door.doorNumber = -1;
        door.requiredItem = "Brass Key";
        door.lockName = "The cabinet";

        // decor on top (no clock, no red books)
        GameObject d = Holder("CabinetDecor", parent, pos, 0f);
        Prim(PrimitiveType.Cylinder, d.transform, "Vase", new Vector3(-0.3f, 1.14f, 0.01f), new Vector3(0.13f, 0.1f, 0.13f), glass);
        Prim(PrimitiveType.Sphere, d.transform, "Leaves", new Vector3(-0.3f, 1.33f, 0.01f), new Vector3(0.26f, 0.2f, 0.26f), plant);
        Cube(d.transform, "Frame", new Vector3(0.25f, 1.17f, 0.05f), new Vector3(0.26f, 0.32f, 0.02f), brass, false, 160f);
        Cube(d.transform, "FramePhoto", new Vector3(0.25f, 1.17f, 0.04f), new Vector3(0.2f, 0.26f, 0.005f), cream, false, 160f);
    }

    [ContextMenu("Remove Room 1 Living")]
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

    // A flat disc facing -z (toward the room)
    static void Cylinder(Transform parent, string name, Vector3 pos, float diameter, Material mat)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        g.name = name;
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        g.transform.localScale = new Vector3(diameter, 0.02f, diameter);
        g.GetComponent<Renderer>().sharedMaterial = mat;
        KillCollider(g);
    }

    void Note(Transform parent, string name, Vector3 pos, float yaw, string text)
    {
        GameObject g = Cube(parent, name, pos, new Vector3(0.3f, 0.01f, 0.4f), paper, true, yaw);
        g.GetComponent<Collider>().isTrigger = true;   // you can walk over it
        g.AddComponent<ReadableNote>().text = text;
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
