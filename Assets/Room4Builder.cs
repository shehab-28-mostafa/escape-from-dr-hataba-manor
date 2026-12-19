using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

// Room 4 (Study, Door 4) puzzle: three heavy objects must be carried to the pressure plate.
// Put this on EscapeHouse, then use its three-dot menu: Build Room 4 Puzzle / Remove Room 4 Puzzle.
//
// Solution:
//   1. Statue      - on a stand in the north-west corner (by the door side)
//   2. Toolbox     - on the floor in the south-west corner
//   3. Heavy Book  - on a stool in the north-east corner
//   Press E on each to pick it up, then press E on the pressure plate (south-east of the room).
//   When all three are on the plate, the drawer in the east wall chest slides out with Key 5.
// Everything is created under one object "Room4 Puzzle". Nothing from earlier rooms is touched.
public class Room4Builder : MonoBehaviour
{
    public const string RootName = "Room4 Puzzle";

    public int keyNumber = 5;
    public float roomLightIntensity = 0.6f;   // set to 0 for a dark study

    Material wood, darkWood, stone, red, dark, cream, brass, steel, plateMat, paperMat, bookRed;

    [ContextMenu("Build Room 4 Puzzle")]
    public void Build()
    {
        Remove();

        GameObject rootObj = new GameObject(RootName);
        rootObj.transform.SetParent(transform, false);
#if UNITY_EDITOR
        if (!Application.isPlaying) Undo.RegisterCreatedObjectUndo(rootObj, "Room 4 Puzzle");
#endif
        Transform root = rootObj.transform;

        GameObject probe = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Material src = probe.GetComponent<Renderer>().sharedMaterial;
        if (Application.isPlaying) Destroy(probe); else DestroyImmediate(probe);

        wood = Tint(src, 0.50f, 0.34f, 0.18f);
        darkWood = Tint(src, 0.32f, 0.20f, 0.10f);
        stone = Tint(src, 0.55f, 0.55f, 0.52f);
        red = Tint(src, 0.75f, 0.12f, 0.10f);
        dark = Tint(src, 0.08f, 0.08f, 0.08f);
        cream = Tint(src, 0.93f, 0.90f, 0.78f);
        brass = Tint(src, 0.85f, 0.65f, 0.15f);
        steel = Tint(src, 0.45f, 0.47f, 0.50f);
        plateMat = Tint(src, 0.30f, 0.32f, 0.36f);
        paperMat = Tint(src, 0.96f, 0.93f, 0.78f);
        bookRed = Tint(src, 0.45f, 0.08f, 0.10f);

        // Dim light (the model has no interior lights)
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

        // ---------- The three heavy objects ----------
        // Statue on a stand, north-west corner
        Cube(root, "StatueStand", new Vector3(4.5f, 0.5f, 3.4f), new Vector3(0.5f, 1f, 0.5f), stone, true);
        MakePickup(MakeStatue(root, new Vector3(4.5f, 1f, 3.4f), 0f), "Statue", new Vector3(0f, 0.35f, 0f), new Vector3(0.3f, 0.7f, 0.3f));

        // Toolbox on the floor, south-west corner
        MakePickup(MakeToolbox(root, new Vector3(4.6f, 0f, -3.3f), 25f), "Toolbox", new Vector3(0f, 0.12f, 0f), new Vector3(0.5f, 0.26f, 0.24f));

        // Heavy book on a stool, north-east corner
        Cube(root, "BookStool", new Vector3(12f, 0.2f, 3.4f), new Vector3(0.6f, 0.4f, 0.6f), darkWood, true);
        MakePickup(MakeBook(root, new Vector3(12f, 0.4f, 3.4f), -15f), "Heavy Book", new Vector3(0f, 0.06f, 0f), new Vector3(0.36f, 0.14f, 0.26f));

        // ---------- Pressure plate (south-east) ----------
        GameObject plateObj = new GameObject("PressurePlate");
        plateObj.transform.SetParent(root, false);
        plateObj.transform.localPosition = new Vector3(11f, 0f, -2.5f);
        Transform pt = plateObj.transform;
        Cube(pt, "PlateTile", new Vector3(0f, 0.03f, 0f), new Vector3(1.2f, 0.06f, 1.2f), plateMat, true);
        Cube(pt, "PlateRim", new Vector3(0f, 0.065f, 0f), new Vector3(1.0f, 0.01f, 1.0f), brass, false);

        GameObject vStatue = MakeStatue(pt, new Vector3(-0.3f, 0.07f, -0.25f), 0f);
        GameObject vToolbox = MakeToolbox(pt, new Vector3(0.25f, 0.07f, -0.25f), 10f);
        GameObject vBook = MakeBook(pt, new Vector3(0f, 0.07f, 0.3f), 20f);

        // ---------- Chest with the drawer against the east wall (front faces -x) ----------
        GameObject chestObj = new GameObject("DrawerChest");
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
        plate.required = new[] { "Statue", "Toolbox", "Heavy Book" };
        plate.visuals = new[] { vStatue, vToolbox, vBook };
        plate.drawer = drawer;

        // ---------- Hint plaque on the wall above the chest ----------
        GameObject plaque = Cube(root, "Plaque", new Vector3(12.865f, 1.3f, -2.5f), new Vector3(0.02f, 0.4f, 0.6f), paperMat, false);
        BoxCollider pc = plaque.AddComponent<BoxCollider>();
        pc.isTrigger = true;
        plaque.AddComponent<ReadableNote>().text =
            "Engraved on the plaque:\n\n" +
            "The drawer only yields to a balanced scale.\n\n" +
            "Lay three weighty things on the plate:\n" +
            "something carved,\n" +
            "something for repairs,\n" +
            "and something full of words.";
    }

    [ContextMenu("Remove Room 4 Puzzle")]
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

    // ---- object builders (no colliders on the parts) ----

    GameObject MakeStatue(Transform parent, Vector3 pos, float yaw)
    {
        GameObject g = Holder("Statue", parent, pos, yaw);
        Cube(g.transform, "Base", new Vector3(0f, 0.05f, 0f), new Vector3(0.3f, 0.1f, 0.3f), stone, false);
        Prim(PrimitiveType.Cylinder, g.transform, "Torso", new Vector3(0f, 0.3f, 0f), new Vector3(0.2f, 0.2f, 0.2f), stone);
        Prim(PrimitiveType.Sphere, g.transform, "Head", new Vector3(0f, 0.6f, 0f), new Vector3(0.2f, 0.2f, 0.2f), stone);
        return g;
    }

    GameObject MakeToolbox(Transform parent, Vector3 pos, float yaw)
    {
        GameObject g = Holder("Toolbox", parent, pos, yaw);
        Cube(g.transform, "Body", new Vector3(0f, 0.1f, 0f), new Vector3(0.5f, 0.2f, 0.22f), red, false);
        Cube(g.transform, "LidLine", new Vector3(0f, 0.2f, 0f), new Vector3(0.51f, 0.012f, 0.23f), dark, false);
        Cube(g.transform, "Handle", new Vector3(0f, 0.25f, 0f), new Vector3(0.22f, 0.03f, 0.03f), steel, false);
        Cube(g.transform, "HandlePostA", new Vector3(-0.1f, 0.225f, 0f), new Vector3(0.03f, 0.05f, 0.03f), steel, false);
        Cube(g.transform, "HandlePostB", new Vector3(0.1f, 0.225f, 0f), new Vector3(0.03f, 0.05f, 0.03f), steel, false);
        return g;
    }

    GameObject MakeBook(Transform parent, Vector3 pos, float yaw)
    {
        GameObject g = Holder("Heavy Book", parent, pos, yaw);
        Cube(g.transform, "Cover", new Vector3(0f, 0.06f, 0f), new Vector3(0.35f, 0.12f, 0.25f), bookRed, false);
        Cube(g.transform, "Pages", new Vector3(0.012f, 0.06f, 0f), new Vector3(0.335f, 0.1f, 0.255f), cream, false);
        return g;
    }

    static GameObject Holder(string name, Transform parent, Vector3 pos, float yaw)
    {
        GameObject g = new GameObject(name);
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
        return g;
    }

    static void MakePickup(GameObject g, string itemName, Vector3 centre, Vector3 size)
    {
        BoxCollider bc = g.AddComponent<BoxCollider>();
        bc.isTrigger = true;
        bc.center = centre;
        bc.size = size;
        g.AddComponent<PickupItem>().itemName = itemName;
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

    static GameObject Cube(Transform parent, string name, Vector3 pos, Vector3 size, Material mat, bool solid)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = name;
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localScale = size;
        g.GetComponent<Renderer>().sharedMaterial = mat;
        if (!solid) KillCollider(g);
        return g;
    }
}
