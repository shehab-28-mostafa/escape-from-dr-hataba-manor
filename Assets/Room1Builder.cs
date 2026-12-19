using UnityEngine;

// Builds everything for the living-room puzzle. Called from DoorBuilder > "Build Room 1 Puzzle".
//
// The solution (for testing):
//   1. Read the note on the side table: it says the rules are in the locked cabinet and the key is up high.
//   2. The brass key lies on top of the bookshelf.
//   3. The cabinet note lists the order: sofa cushions, clock hour, red books, doors out of the room.
//   4. 3 cushions on the sofa, clock at 9:00, 5 red books, 1 door  ->  code 3951
//   5. The padlock box opens and holds Key 2.
public static class Room1Builder
{
    public const string RootName = "Room1 Puzzle";
    public const string Code = "3951";

    public static GameObject Build(Transform house, Vector3 boxPosition)
    {
        GameObject root = new GameObject(RootName);
        root.transform.SetParent(house, false);
        Transform t = root.transform;

        // Tinted copies of the project's default material
        GameObject probe = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Material source = probe.GetComponent<Renderer>().sharedMaterial;
        if (Application.isPlaying) Object.Destroy(probe); else Object.DestroyImmediate(probe);

        Material shelfWood = Tint(source, 0.30f, 0.18f, 0.09f);
        Material cabinetWood = Tint(source, 0.42f, 0.27f, 0.14f);
        Material brass = Tint(source, 0.85f, 0.65f, 0.15f);
        Material paper = Tint(source, 0.96f, 0.93f, 0.78f);
        Material red = Tint(source, 0.75f, 0.10f, 0.10f);
        Material blue = Tint(source, 0.12f, 0.30f, 0.65f);
        Material green = Tint(source, 0.15f, 0.50f, 0.25f);
        Material orange = Tint(source, 0.90f, 0.50f, 0.10f);
        Material white = Tint(source, 0.95f, 0.95f, 0.92f);
        Material dark = Tint(source, 0.08f, 0.08f, 0.08f);

        // --- Sofa pushed against the south wall (built here so the room does not depend on the house model) ---
        Material sofaRed = Tint(source, 0.48f, 0.18f, 0.15f);
        Material tableWood = Tint(source, 0.54f, 0.35f, 0.17f);
        Cube(t, "Sofa", new Vector3(-8f, 0.3f, -11.2f), new Vector3(3f, 0.6f, 1f), sofaRed);
        Cube(t, "SofaBack", new Vector3(-8f, 0.9f, -11.7f), new Vector3(3f, 0.7f, 0.3f), sofaRed);

        // --- Small side table (like the hall table) that the padlock box sits on ---
        Transform sideTable = new GameObject("SideTable").transform;
        sideTable.SetParent(t, false);
        sideTable.localPosition = new Vector3(-8f, 0f, -8f);
        Cube(sideTable, "Top", new Vector3(0f, 0.725f, 0f), new Vector3(0.8f, 0.05f, 0.8f), tableWood);
        Cube(sideTable, "Pedestal", new Vector3(0f, 0.35f, 0f), new Vector3(0.12f, 0.7f, 0.12f), tableWood);

        // --- Padlock box on the side table (holds Key 2) ---
        PadlockBox.Build(t, boxPosition, Code, 2);

        // --- Note on the side table ---
        Note(t, "Note_Table", new Vector3(-8.32f, 0.755f, -8.38f), 15f, paper,
             "A note:\n\nThe box on the table needs four numbers.\n" +
             "The order is written down inside the locked cabinet.\n\n" +
             "The brass key? I put it somewhere high, out of the kids' reach.");

        // --- Cushions: 3 on the sofa, 1 decoy on the floor ---
        Cube(t, "Cushion1", new Vector3(-9.0f, 0.68f, -11.1f), new Vector3(0.7f, 0.16f, 0.4f), red);
        Cube(t, "Cushion2", new Vector3(-8.0f, 0.68f, -11.1f), new Vector3(0.7f, 0.16f, 0.4f), blue);
        Cube(t, "Cushion3", new Vector3(-7.0f, 0.68f, -11.1f), new Vector3(0.7f, 0.16f, 0.4f), orange);
        // Tossed in front of the sofa, clearly not on it (still not counted by the puzzle)
        Cube(t, "CushionOnFloor", new Vector3(-7.5f, 0.08f, -10.15f), new Vector3(0.7f, 0.16f, 0.4f), green,
             Quaternion.Euler(0f, -35f, 0f));

        // --- Wall clock stopped at 9:00, on the north wall ---
        BuildClock(t, new Vector3(-8f, 2.1f, -4.15f), white, dark);

        // --- Bookshelf: 9 books, 5 of them red ---
        Vector3 shelf = new Vector3(-11f, 1.1f, -4.4f);
        Cube(t, "Bookshelf", shelf, new Vector3(2.4f, 2.2f, 0.5f), shelfWood);
        Material[] books = { red, blue, red, green, red, orange, red, blue, red };
        for (int i = 0; i < 9; i++)
        {
            int row = i / 3, col = i % 3;
            Cube(t, "Book" + (i + 1),
                 new Vector3(shelf.x - 0.75f + col * 0.75f, 1.75f - row * 0.5f, shelf.z - 0.30f),
                 new Vector3(0.5f, 0.42f, 0.1f), books[i]);
        }

        // --- Brass key on top of the bookshelf ---
        GameObject brassKey = PickupItem.MakeKey(0, t, new Vector3(shelf.x - 0.4f, 2.22f, shelf.z - 0.18f));
        brassKey.name = "BrassKey";
        brassKey.GetComponent<PickupItem>().itemName = "Brass Key";

        // --- Locked cabinet against the south wall ---
        BuildCabinet(t, new Vector3(-11.3f, 0f, -11.625f), cabinetWood, brass, paper);

        return root;
    }

    static void BuildClock(Transform parent, Vector3 pos, Material face, Material dark)
    {
        Transform clock = new GameObject("Clock").transform;
        clock.SetParent(parent, false);
        clock.localPosition = pos;

        Cylinder(clock, "Rim", new Vector3(0f, 0f, 0.015f), 0.70f, dark);
        Cylinder(clock, "Face", Vector3.zero, 0.62f, face);

        // Numerals face the room (readable from the south, looking north), built from solid cubes
        BlockText.Create(clock, "12", new Vector3(0f, 0.2f, -0.03f), 0f, 0.1f, dark);
        BlockText.Create(clock, "3", new Vector3(0.2f, 0f, -0.03f), 0f, 0.1f, dark);
        BlockText.Create(clock, "6", new Vector3(0f, -0.2f, -0.03f), 0f, 0.1f, dark);
        BlockText.Create(clock, "9", new Vector3(-0.2f, 0f, -0.03f), 0f, 0.1f, dark);

        // 9:00 - short fat hour hand pointing to the 9 (left), long thin minute hand pointing to the 12 (up)
        Cube(clock, "HourHand", new Vector3(-0.075f, 0f, -0.035f), new Vector3(0.15f, 0.035f, 0.01f), dark);
        Cube(clock, "MinuteHand", new Vector3(0f, 0.1f, -0.05f), new Vector3(0.022f, 0.22f, 0.01f), dark);
        Cube(clock, "Hub", new Vector3(0f, 0f, -0.06f), new Vector3(0.05f, 0.05f, 0.01f), dark);
    }

    static void BuildCabinet(Transform parent, Vector3 pos, Material wood, Material brass, Material paper)
    {
        Transform cab = new GameObject("Cabinet").transform;
        cab.SetParent(parent, false);
        cab.localPosition = pos;

        // 1.0 wide, 1.0 tall, 0.45 deep. The back is against the wall (-z), the front faces the room (+z).
        Cube(cab, "Back", new Vector3(0f, 0.5f, -0.21f), new Vector3(1f, 1f, 0.03f), wood);
        Cube(cab, "SideA", new Vector3(-0.485f, 0.5f, 0f), new Vector3(0.03f, 1f, 0.45f), wood);
        Cube(cab, "SideB", new Vector3(0.485f, 0.5f, 0f), new Vector3(0.03f, 1f, 0.45f), wood);
        Cube(cab, "Top", new Vector3(0f, 0.985f, 0f), new Vector3(1f, 0.03f, 0.45f), wood);
        Cube(cab, "Bottom", new Vector3(0f, 0.015f, 0f), new Vector3(1f, 0.03f, 0.45f), wood);

        // The note inside
        Note(cab, "Note_Cabinet", new Vector3(0f, 0.04f, 0f), 10f, paper,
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

        GameObject panel = Cube(hinge, "CabinetDoor", new Vector3(0.5f, 0.5f, 0f), new Vector3(1f, 0.97f, 0.03f), wood);
        Cube(hinge, "Handle", new Vector3(0.9f, 0.5f, 0.03f), new Vector3(0.04f, 0.14f, 0.03f), brass);

        HingedDoor door = panel.AddComponent<HingedDoor>();
        door.hinge = hinge;
        door.openAngle = -90f;
        door.doorNumber = -1;
        door.requiredItem = "Brass Key";
        door.lockName = "The cabinet";
    }

    // ---- helpers ----

    static Material Tint(Material source, float r, float g, float b)
    {
        Material m = new Material(source);
        m.color = new Color(r, g, b);
        return m;
    }

    static GameObject Cube(Transform parent, string name, Vector3 pos, Vector3 size, Material mat)
    {
        return Cube(parent, name, pos, size, mat, Quaternion.identity);
    }

    static GameObject Cube(Transform parent, string name, Vector3 pos, Vector3 size, Material mat, Quaternion rot)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = name;
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localRotation = rot;
        g.transform.localScale = size;
        g.GetComponent<Renderer>().sharedMaterial = mat;
        return g;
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
    }

    static void Note(Transform parent, string name, Vector3 pos, float yaw, Material paper, string text)
    {
        GameObject g = Cube(parent, name, pos, new Vector3(0.3f, 0.01f, 0.4f), paper, Quaternion.Euler(0f, yaw, 0f));
        g.GetComponent<Collider>().isTrigger = true;   // you can walk over it
        g.AddComponent<ReadableNote>().text = text;
    }
}
