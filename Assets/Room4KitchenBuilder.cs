using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

// Room 4 as a KITCHEN (the room behind Door 4, x 3..13, z -4..4). New file: it does not replace Room4Builder.
// Put this on EscapeHouse, then use its three-dot menu: Build Room 4 Kitchen / Remove Room 4 Kitchen.
// Before using it, run "Remove Room 4 Puzzle" on the old Room4Builder component (if you built it) and delete that component.
// WeightPlate.cs and WeightDrawer.cs from the previous Room 4 delivery are reused unchanged.
//
// Solution: the recipe card on the kitchen table says the scale needs one thing made of IRON, one of STONE and one
// full of WATER. Wooden, hollow or empty things do not count. Items are named so you can tell them apart:
//   Cast Iron Pan (on the stove)      correct        Aluminium Pan (counter)   wrong, not iron
//   Marble Mortar (on the table)      correct        Wooden Bowl (table)       wrong, wood
//   Full Water Jug (counter)          correct        Empty Jug (counter)       wrong, empty
//   Whisk, Wooden Spoon               wrong, too light
// Press E on each item to pick it up, then E on the pressure plate (south-east). With the three correct items on the
// plate, the pantry drawer in the east wall slides out with Key 5. Wrong items stay in your inventory and do nothing.
// Everything is created under one object "Room4 Kitchen". Nothing from earlier rooms is touched.
public class Room4KitchenBuilder : MonoBehaviour
{
    public const string RootName = "Room4 Kitchen";

    public int keyNumber = 5;
    public float roomLightIntensity = 0.8f;
    public bool buildFurniture = true;   // untick if the model already has its own kitchen furniture here

    Material cab, top, steel, dark, wood, darkWood, brass, white, stone, ironMat, alu, marble, bowlWood, jugGlass, water, paperMat, plateMat;

    [ContextMenu("Build Room 4 Kitchen")]
    public void Build()
    {
        Remove();

        GameObject rootObj = new GameObject(RootName);
        rootObj.transform.SetParent(transform, false);
#if UNITY_EDITOR
        if (!Application.isPlaying) Undo.RegisterCreatedObjectUndo(rootObj, "Room 4 Kitchen");
#endif
        Transform root = rootObj.transform;

        GameObject probe = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Material src = probe.GetComponent<Renderer>().sharedMaterial;
        if (Application.isPlaying) Destroy(probe); else DestroyImmediate(probe);

        cab = Tint(src, 0.82f, 0.78f, 0.68f);
        top = Tint(src, 0.22f, 0.22f, 0.24f);
        steel = Tint(src, 0.62f, 0.64f, 0.67f);
        dark = Tint(src, 0.08f, 0.08f, 0.09f);
        wood = Tint(src, 0.50f, 0.34f, 0.18f);
        darkWood = Tint(src, 0.32f, 0.20f, 0.10f);
        brass = Tint(src, 0.85f, 0.65f, 0.15f);
        white = Tint(src, 0.92f, 0.93f, 0.94f);
        stone = Tint(src, 0.55f, 0.55f, 0.52f);
        ironMat = Tint(src, 0.12f, 0.12f, 0.13f);
        alu = Tint(src, 0.78f, 0.79f, 0.82f);
        marble = Tint(src, 0.90f, 0.90f, 0.88f);
        bowlWood = Tint(src, 0.62f, 0.42f, 0.22f);
        jugGlass = Tint(src, 0.75f, 0.88f, 0.95f);
        water = Tint(src, 0.15f, 0.40f, 0.85f);
        paperMat = Tint(src, 0.96f, 0.93f, 0.78f);
        plateMat = Tint(src, 0.30f, 0.32f, 0.36f);

        if (roomLightIntensity > 0f)
        {
            GameObject lo = new GameObject("Room4 Light");
            lo.transform.SetParent(root, false);
            lo.transform.localPosition = new Vector3(8f, 2.8f, 0f);
            Light l = lo.AddComponent<Light>();
            l.type = LightType.Point;
            l.range = 14f;
            l.intensity = roomLightIntensity;
        }

        if (buildFurniture) BuildKitchen(root);

        // ---------- Pickable items (3 correct, 5 wrong) ----------
        MakePan(root, "Cast Iron Pan", new Vector3(5.65f, 0.95f, 3.4f), 0f, ironMat);
        MakePan(root, "Aluminium Pan", new Vector3(4.7f, 0.94f, 3.45f), 20f, alu);
        MakeMortar(root, new Vector3(7.5f, 0.78f, -0.1f));
        MakeBowl(root, new Vector3(7.4f, 0.78f, -0.55f));
        MakeSpoon(root, new Vector3(6.6f, 0.78f, -0.6f));
        MakeJug(root, "Full Water Jug", new Vector3(9.5f, 0.94f, 3.45f), true);
        MakeJug(root, "Empty Jug", new Vector3(10.9f, 0.94f, 3.45f), false);
        MakeWhisk(root, new Vector3(7.1f, 0.94f, 3.45f));

        // ---------- Recipe card on the table ----------
        GameObject card = Cube(root, "RecipeCard", new Vector3(6.6f, 0.785f, -0.25f), new Vector3(0.3f, 0.01f, 0.22f), paperMat, false, 15f);
        BoxCollider cc = card.AddComponent<BoxCollider>();
        cc.isTrigger = true;
        cc.size = new Vector3(1f, 8f, 1f);
        card.AddComponent<ReadableNote>().text =
            "A stained recipe card, written in pencil:\n\n" +
            "The pantry drawer opens when the scale is balanced. It takes three things, one from each group:\n\n" +
            "1. something made of iron\n" +
            "2. something made of stone\n" +
            "3. something full of water\n\n" +
            "Wood is too light. Anything empty or hollow does not count either.\n\n" +
            "Put all three on the pressure plate.";

        // ---------- Pressure plate (south-east) ----------
        GameObject plateObj = new GameObject("PressurePlate");
        plateObj.transform.SetParent(root, false);
        plateObj.transform.localPosition = new Vector3(11f, 0f, -2.5f);
        Transform pt = plateObj.transform;
        Cube(pt, "PlateTile", new Vector3(0f, 0.03f, 0f), new Vector3(1.2f, 0.06f, 1.2f), plateMat, true);
        Cube(pt, "PlateRim", new Vector3(0f, 0.065f, 0f), new Vector3(1.0f, 0.01f, 1.0f), brass, false);
        GameObject vPan = BuildPan(pt, "PlacedPan", new Vector3(-0.25f, 0.07f, -0.2f), 10f, ironMat);
        GameObject vMortar = BuildMortar(pt, "PlacedMortar", new Vector3(0.25f, 0.07f, -0.2f));
        GameObject vJug = BuildJug(pt, "PlacedJug", new Vector3(0f, 0.07f, 0.28f), true);

        // ---------- Pantry drawer on the east wall (front faces -x) ----------
        GameObject chestObj = new GameObject("PantryDrawer");
        chestObj.transform.SetParent(root, false);
        chestObj.transform.localPosition = new Vector3(12.625f, 0f, -2.5f);
        Transform ch = chestObj.transform;
        Cube(ch, "Base", new Vector3(0f, 0.15f, 0f), new Vector3(0.5f, 0.3f, 1f), darkWood, true);
        Cube(ch, "TopSlab", new Vector3(0f, 0.66f, 0f), new Vector3(0.5f, 0.08f, 1f), darkWood, true);
        Cube(ch, "Back", new Vector3(0.235f, 0.46f, 0f), new Vector3(0.03f, 0.32f, 1f), darkWood, true);
        Cube(ch, "SideA", new Vector3(0f, 0.46f, -0.485f), new Vector3(0.5f, 0.32f, 0.03f), darkWood, true);
        Cube(ch, "SideB", new Vector3(0f, 0.46f, 0.485f), new Vector3(0.5f, 0.32f, 0.03f), darkWood, true);

        Transform tray = new GameObject("DrawerTray").transform;
        tray.SetParent(ch, false);
        Cube(tray, "TrayFloor", new Vector3(0f, 0.32f, 0f), new Vector3(0.44f, 0.02f, 0.88f), wood, true);
        Cube(tray, "TrayBack", new Vector3(0.2f, 0.42f, 0f), new Vector3(0.02f, 0.2f, 0.88f), wood, true);
        Cube(tray, "TrayA", new Vector3(0f, 0.42f, -0.435f), new Vector3(0.44f, 0.2f, 0.02f), wood, true);
        Cube(tray, "TrayB", new Vector3(0f, 0.42f, 0.435f), new Vector3(0.44f, 0.2f, 0.02f), wood, true);
        Cube(tray, "DrawerFront", new Vector3(-0.235f, 0.46f, 0f), new Vector3(0.03f, 0.3f, 0.94f), wood, true);
        Cube(tray, "DrawerHandle", new Vector3(-0.26f, 0.46f, 0f), new Vector3(0.03f, 0.04f, 0.2f), brass, false);

        GameObject key = PickupItem.MakeKey(keyNumber, tray, new Vector3(0f, 0.38f, 0f));
        key.SetActive(false);

        WeightDrawer drawer = chestObj.AddComponent<WeightDrawer>();
        drawer.tray = tray;
        drawer.reward = key;

        WeightPlate plate = plateObj.AddComponent<WeightPlate>();
        plate.required = new[] { "Cast Iron Pan", "Marble Mortar", "Full Water Jug" };
        plate.visuals = new[] { vPan, vMortar, vJug };
        plate.drawer = drawer;

        // ---------- Plaque above the drawer ----------
        GameObject plaque = Cube(root, "Plaque", new Vector3(12.865f, 1.3f, -2.5f), new Vector3(0.02f, 0.4f, 0.6f), paperMat, false);
        BoxCollider pc = plaque.AddComponent<BoxCollider>();
        pc.isTrigger = true;
        plaque.AddComponent<ReadableNote>().text =
            "Engraved on the plaque:\n\nPantry drawer. It opens only when the scale is balanced.\n\n" +
            "The recipe card on the kitchen table says what the scale wants.";
    }

    void BuildKitchen(Transform root)
    {
        // Counter run along the north wall (front faces -z). centre x, width
        float[,] seg = { { 4.7f, 1.4f }, { 5.9f, 1.0f }, { 7.1f, 1.4f }, { 8.5f, 1.4f }, { 9.9f, 1.4f }, { 11.1f, 1.0f } };
        for (int i = 0; i < seg.GetLength(0); i++)
        {
            float cx = seg[i, 0], w = seg[i, 1];
            Cube(root, "Counter" + i, new Vector3(cx, 0.45f, 3.55f), new Vector3(w, 0.9f, 0.65f), cab, true);
            Cube(root, "CounterTop" + i, new Vector3(cx, 0.92f, 3.54f), new Vector3(w + 0.02f, 0.04f, 0.69f), top, false);
            if (i == 1) continue;   // stove has an oven door instead
            Cube(root, "Seam" + i, new Vector3(cx, 0.45f, 3.222f), new Vector3(0.01f, 0.8f, 0.01f), dark, false);
            Cube(root, "HandleL" + i, new Vector3(cx - 0.08f, 0.7f, 3.212f), new Vector3(0.03f, 0.12f, 0.03f), brass, false);
            Cube(root, "HandleR" + i, new Vector3(cx + 0.08f, 0.7f, 3.212f), new Vector3(0.03f, 0.12f, 0.03f), brass, false);
        }
        // Upper cabinets (not over stove or sink)
        foreach (float cx in new[] { 4.7f, 7.1f, 9.9f, 11.1f })
        {
            float w = cx > 11f ? 1.0f : 1.4f;
            Cube(root, "Upper" + cx, new Vector3(cx, 1.9f, 3.7f), new Vector3(w, 0.7f, 0.35f), cab, false);
            Cube(root, "UpperSeam" + cx, new Vector3(cx, 1.9f, 3.52f), new Vector3(0.01f, 0.6f, 0.01f), dark, false);
        }

        // Stove, oven window, burners, hood
        Cube(root, "OvenWindow", new Vector3(5.9f, 0.4f, 3.22f), new Vector3(0.7f, 0.4f, 0.01f), dark, false);
        Cube(root, "OvenHandle", new Vector3(5.9f, 0.7f, 3.205f), new Vector3(0.6f, 0.03f, 0.03f), steel, false);
        foreach (float bx in new[] { 5.65f, 6.15f })
            foreach (float bz in new[] { 3.4f, 3.7f })
                Prim(PrimitiveType.Cylinder, root, "Burner", new Vector3(bx, 0.945f, bz), new Vector3(0.2f, 0.005f, 0.2f), dark);
        Cube(root, "Hood", new Vector3(5.9f, 2.0f, 3.55f), new Vector3(0.9f, 0.25f, 0.6f), steel, false);
        Cube(root, "HoodChimney", new Vector3(5.9f, 2.7f, 3.75f), new Vector3(0.3f, 1.0f, 0.25f), steel, false);

        // Sink
        Cube(root, "SinkBasin", new Vector3(8.5f, 0.935f, 3.5f), new Vector3(0.9f, 0.02f, 0.45f), dark, false);
        Prim(PrimitiveType.Cylinder, root, "FaucetPost", new Vector3(8.5f, 1.05f, 3.78f), new Vector3(0.04f, 0.11f, 0.04f), steel);
        Cube(root, "FaucetSpout", new Vector3(8.5f, 1.16f, 3.69f), new Vector3(0.03f, 0.03f, 0.2f), steel, false);

        // Fridge in the north-east corner
        Cube(root, "Fridge", new Vector3(12.2f, 1f, 3.4f), new Vector3(1.0f, 2.0f, 0.9f), white, true);
        Cube(root, "FridgeSeam", new Vector3(12.2f, 1.4f, 2.945f), new Vector3(1.0f, 0.015f, 0.01f), dark, false);
        Cube(root, "FridgeHandleA", new Vector3(11.85f, 1.15f, 2.925f), new Vector3(0.04f, 0.5f, 0.04f), steel, false);
        Cube(root, "FridgeHandleB", new Vector3(11.85f, 1.7f, 2.925f), new Vector3(0.04f, 0.4f, 0.04f), steel, false);

        // Table with two chairs
        Cube(root, "TableTop", new Vector3(7f, 0.75f, -0.3f), new Vector3(1.6f, 0.06f, 0.9f), darkWood, true);
        foreach (float lx in new[] { 6.25f, 7.75f })
            foreach (float lz in new[] { -0.7f, 0.1f })
                Cube(root, "TableLeg", new Vector3(lx, 0.36f, lz), new Vector3(0.06f, 0.72f, 0.06f), darkWood, false);
        Cube(root, "ChairSeatS", new Vector3(7f, 0.45f, -1.2f), new Vector3(0.45f, 0.05f, 0.45f), wood, true);
        Cube(root, "ChairBackS", new Vector3(7f, 0.75f, -1.42f), new Vector3(0.45f, 0.5f, 0.05f), wood, true);
        Cube(root, "ChairSeatN", new Vector3(7f, 0.45f, 0.6f), new Vector3(0.45f, 0.05f, 0.45f), wood, true);
        Cube(root, "ChairBackN", new Vector3(7f, 0.75f, 0.82f), new Vector3(0.45f, 0.5f, 0.05f), wood, true);
    }

    [ContextMenu("Remove Room 4 Kitchen")]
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

    // ---- items: Build* makes only the look, Make* adds the pickup ----

    GameObject BuildPan(Transform parent, string name, Vector3 pos, float yaw, Material m)
    {
        GameObject g = Holder(name, parent, pos, yaw);
        Prim(PrimitiveType.Cylinder, g.transform, "Body", new Vector3(0f, 0.03f, 0f), new Vector3(0.3f, 0.03f, 0.3f), m);
        Cube(g.transform, "Handle", new Vector3(0.25f, 0.05f, 0f), new Vector3(0.2f, 0.02f, 0.04f), m, false);
        return g;
    }

    void MakePan(Transform parent, string item, Vector3 pos, float yaw, Material m)
    {
        GameObject g = BuildPan(parent, item, pos, yaw, m);
        Pickup(g, item, new Vector3(0.08f, 0.04f, 0f), new Vector3(0.6f, 0.1f, 0.32f));
    }

    GameObject BuildMortar(Transform parent, string name, Vector3 pos)
    {
        GameObject g = Holder(name, parent, pos, 0f);
        Prim(PrimitiveType.Cylinder, g.transform, "Bowl", new Vector3(0f, 0.05f, 0f), new Vector3(0.24f, 0.05f, 0.24f), marble);
        Prim(PrimitiveType.Cylinder, g.transform, "Hollow", new Vector3(0f, 0.101f, 0f), new Vector3(0.16f, 0.002f, 0.16f), stone);
        Cube(g.transform, "Pestle", new Vector3(0.03f, 0.15f, 0f), new Vector3(0.035f, 0.16f, 0.035f), marble, false, 0f, 25f);
        return g;
    }

    void MakeMortar(Transform parent, Vector3 pos)
    {
        Pickup(BuildMortar(parent, "Marble Mortar", pos), "Marble Mortar", new Vector3(0f, 0.09f, 0f), new Vector3(0.3f, 0.2f, 0.3f));
    }

    void MakeBowl(Transform parent, Vector3 pos)
    {
        GameObject g = Holder("Wooden Bowl", parent, pos, 0f);
        Prim(PrimitiveType.Cylinder, g.transform, "Bowl", new Vector3(0f, 0.04f, 0f), new Vector3(0.26f, 0.04f, 0.26f), bowlWood);
        Prim(PrimitiveType.Cylinder, g.transform, "Hollow", new Vector3(0f, 0.081f, 0f), new Vector3(0.2f, 0.002f, 0.2f), darkWood);
        Pickup(g, "Wooden Bowl", new Vector3(0f, 0.04f, 0f), new Vector3(0.28f, 0.1f, 0.28f));
    }

    void MakeSpoon(Transform parent, Vector3 pos)
    {
        GameObject g = Holder("Wooden Spoon", parent, pos, 20f);
        Cube(g.transform, "Handle", new Vector3(0f, 0.01f, 0f), new Vector3(0.22f, 0.015f, 0.03f), bowlWood, false);
        Cube(g.transform, "Head", new Vector3(0.14f, 0.01f, 0f), new Vector3(0.07f, 0.015f, 0.06f), bowlWood, false);
        Pickup(g, "Wooden Spoon", new Vector3(0.05f, 0.02f, 0f), new Vector3(0.34f, 0.06f, 0.1f));
    }

    GameObject BuildJug(Transform parent, string name, Vector3 pos, bool full)
    {
        GameObject g = Holder(name, parent, pos, 0f);
        Prim(PrimitiveType.Cylinder, g.transform, "Body", new Vector3(0f, 0.14f, 0f), new Vector3(0.15f, 0.14f, 0.15f), jugGlass);
        Prim(PrimitiveType.Cylinder, g.transform, full ? "WaterTop" : "EmptyInside", new Vector3(0f, 0.282f, 0f), new Vector3(0.12f, 0.002f, 0.12f), full ? water : dark);
        Cube(g.transform, "Handle", new Vector3(0.11f, 0.17f, 0f), new Vector3(0.03f, 0.15f, 0.03f), jugGlass, false);
        return g;
    }

    void MakeJug(Transform parent, string item, Vector3 pos, bool full)
    {
        Pickup(BuildJug(parent, item, pos, full), item, new Vector3(0.03f, 0.15f, 0f), new Vector3(0.3f, 0.32f, 0.17f));
    }

    void MakeWhisk(Transform parent, Vector3 pos)
    {
        GameObject g = Holder("Whisk", parent, pos, 0f);
        Prim(PrimitiveType.Cylinder, g.transform, "Handle", new Vector3(0f, 0.1f, 0f), new Vector3(0.03f, 0.1f, 0.03f), steel);
        Prim(PrimitiveType.Sphere, g.transform, "Wires", new Vector3(0f, 0.03f, 0f), new Vector3(0.09f, 0.12f, 0.09f), steel);
        Pickup(g, "Whisk", new Vector3(0f, 0.1f, 0f), new Vector3(0.14f, 0.22f, 0.14f));
    }

    static void Pickup(GameObject g, string itemName, Vector3 centre, Vector3 size)
    {
        BoxCollider bc = g.AddComponent<BoxCollider>();
        bc.isTrigger = true;
        bc.center = centre;
        bc.size = size;
        g.AddComponent<PickupItem>().itemName = itemName;
    }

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
