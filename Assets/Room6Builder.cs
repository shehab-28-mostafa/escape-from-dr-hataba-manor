using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

// Room 6 = THE BEDROOM, with the three-lock trunk puzzle. Put this on EscapeHouse, then use its three-dot menu:
//   Build Room 6 Puzzle  /  Remove Room 6 Puzzle  /  Print Room 6 Solution
// Everything is created under ONE object, "Room6 Puzzle", split into tidy groups:
//   Trunk, Bed, Nightstands, Dresser, Wardrobe, ColourPanel, SwitchBox, Decor, Lighting
// so rebuilding never touches any other room. The puzzle logic is unchanged (Room6Chest and Room6Control).
//
// Solution (for testing):
//   Lock 1: four coloured buttons on the east wall. The note on the right nightstand says:
//           sky, fire, sun, grass -> Blue, Red, Yellow, Green.
//   Lock 2: three hidden items. Gold Coin on top of the wardrobe (east wall), Silver Gear on the floor under the
//           bed (look in from the east side), Green Gem in the open compartment of the LEFT nightstand.
//           Press E on the dresser by the north wall to put them in their slots.
//   Lock 3: three switches on the south wall (note next to them): UP, DOWN, UP.
//   Then press E on the trunk at the foot of the bed: it holds the Master Key.
public class Room6Builder : MonoBehaviour
{
    public const string RootName = "Room6 Puzzle";

    [Header("Lighting")]
    public float roomLightIntensity = 0.6f;
    public bool bedsideLamp = true;           // warm lamp on the right nightstand
    public bool lampFlicker = true;           // uses LightFlicker if that script is in the project
    public bool moonlight = true;             // cold light through the window

    [Header("Decoration")]
    public bool decor = true;                 // rug, bookshelf, window, mirror, pictures, toys, skirting boards
    public int seed = 6;                      // changes the books and the little details

    // Inner faces of Room 6 (x 3..13, z 4..12, walls 0.25 thick, ceiling at 3.2)
    const float X0 = 3.125f, X1 = 12.875f, Z0 = 4.125f, Z1 = 11.875f;
    const float BedX = 8f;
    const float NightLeftX = 6.55f, NightRightX = 9.45f, NightZ = 11.62f;

    // If you forget to build, the room is built when you press Play.
    void Start()
    {
        if (!Exists()) BuildRoom6Puzzle();
    }

    bool Exists()
    {
        foreach (Transform child in transform)
            if (child.name == RootName) return true;
        return false;
    }

    [ContextMenu("Print Room 6 Solution")]
    void PrintSolution()
    {
        Debug.Log("Room 6 solution:\n" +
                  "1. Buttons (east wall): Blue, Red, Yellow, Green\n" +
                  "2. Gold Coin = top of the wardrobe, Silver Gear = under the bed (east side), Green Gem = left nightstand. Put them on the dresser.\n" +
                  "3. Switches (south wall): UP, DOWN, UP\n" +
                  "4. Press E on the trunk at the foot of the bed.");
    }

    [ContextMenu("Build Room 6 Puzzle")]
    public void BuildRoom6Puzzle()
    {
        RemoveRoom6Puzzle();

        GameObject root = new GameObject(RootName);
        root.transform.SetParent(transform, false);
        Transform t = root.transform;

        GameObject probe = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Material source = probe.GetComponent<Renderer>().sharedMaterial;
        Strip(probe);

        Palette p = new Palette(source);
        System.Random rng = new System.Random(seed);

        Room6Chest chest = BuildTrunk(Group(t, "Trunk"), p);
        BuildBed(Group(t, "Bed"), p);
        BuildNightstands(Group(t, "Nightstands"), p);
        BuildDresser(Group(t, "Dresser"), p, chest);
        BuildWardrobe(Group(t, "Wardrobe"), p);
        BuildColourPanel(Group(t, "ColourPanel"), p, chest);
        BuildSwitchBox(Group(t, "SwitchBox"), p, chest);

        if (decor)
        {
            Transform d = Group(t, "Decor");
            BuildRug(d, p);
            BuildBookshelf(d, p, rng);
            BuildWindow(d, p);
            BuildMirror(d, p);
            BuildPictures(d, p);
            BuildToys(d, p);
            BuildTrim(d, p);
        }

        BuildLighting(Group(t, "Lighting"), p);

#if UNITY_EDITOR
        if (!Application.isPlaying) Undo.RegisterCreatedObjectUndo(root, "Build Room 6");
#endif
        Debug.Log("Room6Builder: bedroom built (" + root.GetComponentsInChildren<Transform>().Length + " objects).");
    }

    [ContextMenu("Remove Room 6 Puzzle")]
    public void RemoveRoom6Puzzle()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);
            if (child.name != RootName) continue;
#if UNITY_EDITOR
            if (!Application.isPlaying) { Undo.DestroyObjectImmediate(child.gameObject); continue; }
#endif
            Destroy(child.gameObject);
        }
    }

    // ================================================================== the puzzle pieces

    // The old trunk at the foot of the bed (front with the three locks faces the room, -z).
    static Room6Chest BuildTrunk(Transform g, Palette p)
    {
        Transform ct = new GameObject("Chest").transform;
        ct.SetParent(g, false);
        ct.localPosition = new Vector3(BedX, 0f, 9.05f);

        Box(ct, "ChestFloor", new Vector3(0f, 0.025f, 0f), new Vector3(1.2f, 0.05f, 0.7f), p.darkWood, true);
        Box(ct, "ChestFront", new Vector3(0f, 0.3f, -0.325f), new Vector3(1.2f, 0.6f, 0.05f), p.darkWood, true);
        Box(ct, "ChestBack", new Vector3(0f, 0.3f, 0.325f), new Vector3(1.2f, 0.6f, 0.05f), p.darkWood, true);
        Box(ct, "ChestLeft", new Vector3(-0.575f, 0.3f, 0f), new Vector3(0.05f, 0.6f, 0.6f), p.darkWood, true);
        Box(ct, "ChestRight", new Vector3(0.575f, 0.3f, 0f), new Vector3(0.05f, 0.6f, 0.6f), p.darkWood, true);
        for (int s = -1; s <= 1; s += 2)
            Box(ct, "ChestBand", new Vector3(s * 0.2f, 0.3f, -0.352f), new Vector3(0.07f, 0.6f, 0.01f), p.brass, false);

        Transform hinge = new GameObject("LidHinge").transform;       // hinged along the back edge
        hinge.SetParent(ct, false);
        hinge.localPosition = new Vector3(0f, 0.6f, 0.35f);
        Box(hinge, "ChestLid", new Vector3(0f, 0.05f, -0.35f), new Vector3(1.2f, 0.1f, 0.7f), p.wood, true);
        for (int s = -1; s <= 1; s += 2)
            Box(hinge, "ChestBand", new Vector3(s * 0.2f, 0.106f, -0.35f), new Vector3(0.07f, 0.012f, 0.72f), p.brass, false);

        Renderer[] locks = new Renderer[3];
        for (int i = 0; i < 3; i++)
            locks[i] = Box(ct, "ChestLock" + (i + 1), new Vector3((i - 1) * 0.4f, 0.42f, -0.36f),
                           new Vector3(0.14f, 0.18f, 0.06f), Tint(p.source, 0.8f, 0.1f, 0.1f), true).GetComponent<Renderer>();

        GameObject reward = PickupItem.MakeKey(0, ct, new Vector3(0f, 0.1f, 0f));
        reward.name = "MasterKey";
        reward.GetComponent<PickupItem>().itemName = "Master Key";
        reward.SetActive(false);

        Room6Chest chest = ct.gameObject.AddComponent<Room6Chest>();
        chest.locks = locks;
        chest.lidHinge = hinge;
        chest.reward = reward;
        return chest;
    }

    // Double bed with its head against the north wall. Clearance under the frame is 0.45 so the gear can be seen.
    static void BuildBed(Transform g, Palette p)
    {
        const float cx = BedX;

        Box(g, "BedBase", new Vector3(cx, 0.55f, 10.8f), new Vector3(1.7f, 0.2f, 2.1f), p.darkWood, true);
        for (int sx = -1; sx <= 1; sx += 2)
            for (int sz = 0; sz <= 1; sz++)
                Cyl(g, "BedLeg", new Vector3(cx + sx * 0.8f, 0.225f, sz == 0 ? 9.82f : 11.76f), new Vector3(0.07f, 0.225f, 0.07f), p.darkWood, false);

        // head and foot
        Box(g, "BedHead", new Vector3(cx, 0.95f, 11.81f), new Vector3(1.8f, 1.0f, 0.08f), p.darkWood, true);
        Box(g, "BedHeadPanel", new Vector3(cx, 1.0f, 11.765f), new Vector3(1.5f, 0.6f, 0.03f), p.wood, false);
        Box(g, "BedFoot", new Vector3(cx, 0.7f, 9.74f), new Vector3(1.7f, 0.5f, 0.06f), p.darkWood, true);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Box(g, "BedPost", new Vector3(cx + sx * 0.88f, 0.75f, 11.81f), new Vector3(0.09f, 1.5f, 0.09f), p.darkWood, false);
            Box(g, "BedPost", new Vector3(cx + sx * 0.86f, 0.5f, 9.74f), new Vector3(0.08f, 1.0f, 0.08f), p.darkWood, false);
        }

        // bedding
        Box(g, "Mattress", new Vector3(cx, 0.74f, 10.8f), new Vector3(1.62f, 0.18f, 2.0f), p.mattress, false);
        Box(g, "Blanket", new Vector3(cx, 0.86f, 10.4f), new Vector3(1.68f, 0.06f, 1.3f), p.blanket, false);
        for (int sx = -1; sx <= 1; sx += 2)
            Box(g, "BlanketDrop", new Vector3(cx + sx * 0.84f, 0.72f, 10.4f), new Vector3(0.04f, 0.3f, 1.3f), p.blanket, false);
        Box(g, "BlanketDrop", new Vector3(cx, 0.72f, 9.75f), new Vector3(1.68f, 0.3f, 0.04f), p.blanket, false);
        for (int sx = -1; sx <= 1; sx += 2)
            Ball(g, "Pillow", new Vector3(cx + sx * 0.4f, 0.9f, 11.45f), new Vector3(0.62f, 0.16f, 0.4f), p.pillow, false);

        // an old teddy bear propped against the pillows, one eye missing
        Vector3 b = new Vector3(cx, 0f, 11.5f);
        Ball(g, "TeddyBody", b + new Vector3(0f, 0.97f, 0f), new Vector3(0.3f, 0.32f, 0.28f), p.fur, false);
        Ball(g, "TeddyHead", b + new Vector3(0f, 1.2f, -0.02f), new Vector3(0.22f, 0.2f, 0.2f), p.fur, false);
        Ball(g, "TeddyEar", b + new Vector3(-0.09f, 1.3f, -0.02f), new Vector3(0.08f, 0.08f, 0.04f), p.fur, false);
        Ball(g, "TeddyEar", b + new Vector3(0.09f, 1.3f, -0.02f), new Vector3(0.08f, 0.08f, 0.04f), p.fur, false);
        Ball(g, "TeddySnout", b + new Vector3(0f, 1.17f, -0.12f), new Vector3(0.09f, 0.07f, 0.06f), p.fur, false);
        Ball(g, "TeddyNose", b + new Vector3(0f, 1.19f, -0.15f), new Vector3(0.03f, 0.025f, 0.02f), p.black, false);
        Ball(g, "TeddyEyeL", b + new Vector3(-0.05f, 1.23f, -0.115f), new Vector3(0.035f, 0.035f, 0.02f), p.black, false);
        Rot(Box(g, "TeddyEyeX", b + new Vector3(0.05f, 1.23f, -0.115f), new Vector3(0.05f, 0.008f, 0.008f), p.black, false), 0f, 0f, 45f);
        Rot(Box(g, "TeddyEyeX", b + new Vector3(0.05f, 1.23f, -0.115f), new Vector3(0.05f, 0.008f, 0.008f), p.black, false), 0f, 0f, -45f);
        Ball(g, "TeddyArm", b + new Vector3(-0.17f, 1.0f, -0.05f), new Vector3(0.1f, 0.2f, 0.1f), p.fur, false);
        Ball(g, "TeddyArm", b + new Vector3(0.17f, 1.0f, -0.05f), new Vector3(0.1f, 0.2f, 0.1f), p.fur, false);
        Ball(g, "TeddyLeg", b + new Vector3(-0.09f, 0.88f, -0.14f), new Vector3(0.12f, 0.1f, 0.18f), p.fur, false);
        Ball(g, "TeddyLeg", b + new Vector3(0.09f, 0.88f, -0.14f), new Vector3(0.12f, 0.1f, 0.18f), p.fur, false);

        // Task 2 item: the gear lies on the floor under the bed, close to the east edge
        MakeItem(g, "Silver Gear", new Vector3(cx + 0.73f, 0f, 10.6f), 1, p.silver, p.dark);
    }

    // Left nightstand: open lower compartment with the gem. Right nightstand: the clue note and the lamp.
    static void BuildNightstands(Transform g, Palette p)
    {
        Nightstand(g, new Vector3(NightLeftX, 0f, NightZ), p);
        Nightstand(g, new Vector3(NightRightX, 0f, NightZ), p);

        MakeItem(g, "Green Gem", new Vector3(NightLeftX, 0.045f, NightZ - 0.05f), 2, p.gem, p.dark);

        GameObject note = Box(g, "Note_Nightstand", new Vector3(NightRightX - 0.13f, 0.645f, NightZ - 0.03f), new Vector3(0.2f, 0.01f, 0.27f), p.paper, true);
        note.transform.localRotation = Quaternion.Euler(0f, 20f, 0f);
        note.GetComponent<Collider>().isTrigger = true;
        note.AddComponent<ReadableNote>().text =
            "BEDTIME RULES\n\nThe old trunk at the foot of the bed has three locks.\n\n" +
            "1. The four coloured buttons on the east wall. Press them in this order:\n" +
            "the sky, the fire, the sun, the grass.\n\n" +
            "2. A coin, a gear and a gem are hidden in this room. Put them on the dresser by the north wall.\n\n" +
            "3. The switch box on the south wall. Its note is pinned beside it.";
    }

    static void Nightstand(Transform g, Vector3 c, Palette p)
    {
        Box(g, "NightstandTop", c + new Vector3(0f, 0.62f, 0f), new Vector3(0.54f, 0.04f, 0.48f), p.wood, true);
        for (int s = -1; s <= 1; s += 2)
            Box(g, "NightstandSide", c + new Vector3(s * 0.255f, 0.3f, 0f), new Vector3(0.03f, 0.6f, 0.44f), p.wood, true);
        Box(g, "NightstandBack", c + new Vector3(0f, 0.3f, 0.225f), new Vector3(0.48f, 0.6f, 0.03f), p.wood, true);
        Box(g, "NightstandShelf", c + new Vector3(0f, 0.345f, 0f), new Vector3(0.48f, 0.03f, 0.44f), p.wood, true);
        Box(g, "NightstandBottom", c + new Vector3(0f, 0.03f, 0f), new Vector3(0.48f, 0.03f, 0.44f), p.wood, true);
        Box(g, "NightstandDrawer", c + new Vector3(0f, 0.47f, -0.225f), new Vector3(0.48f, 0.22f, 0.03f), p.oak, false);
        Ball(g, "NightstandKnob", c + new Vector3(0f, 0.47f, -0.25f), new Vector3(0.04f, 0.04f, 0.04f), p.brass, false);
    }

    // The dresser is the "stand": press E to put the coin, gear and gem on it.
    static void BuildDresser(Transform g, Palette p, Room6Chest chest)
    {
        Vector3 s = new Vector3(5f, 0f, NightZ);
        GameObject stand = Box(g, "DresserBody", s + new Vector3(0f, 0.45f, 0f), new Vector3(1.6f, 0.9f, 0.5f), p.darkWood, true);
        Room6Control sc = stand.AddComponent<Room6Control>();
        sc.kind = Room6Control.Kind.Stand;
        sc.chest = chest;

        for (int col = 0; col < 2; col++)
            for (int row = 0; row < 3; row++)
            {
                float x = s.x + (col == 0 ? -0.39f : 0.39f), y = 0.16f + row * 0.3f;
                Box(g, "DresserDrawer", new Vector3(x, y, s.z - 0.26f), new Vector3(0.74f, 0.26f, 0.02f), p.wood, false);
                Ball(g, "DresserKnob", new Vector3(x, y, s.z - 0.285f), new Vector3(0.045f, 0.045f, 0.045f), p.brass, false);
            }

        GameObject[] standItems = new GameObject[3];
        Material[] standA = { p.gold, p.silver, p.gem };
        for (int i = 0; i < 3; i++)
        {
            Vector3 q = s + new Vector3((i - 1) * 0.5f, 0.9f, 0f);
            Box(g, "Slot" + (i + 1), q + new Vector3(0f, 0.005f, 0f), new Vector3(0.25f, 0.01f, 0.25f), p.slots[i], false);
            standItems[i] = new GameObject("StandItem" + (i + 1));
            standItems[i].transform.SetParent(g, false);
            standItems[i].transform.localPosition = q + new Vector3(0f, 0.01f, 0f);
            Model(standItems[i].transform, i, standA[i], p.dark);
            standItems[i].SetActive(false);
        }
        chest.standItems = standItems;
    }

    // Tall wardrobe on the east wall, left door ajar, the coin lies on top near the front edge.
    static void BuildWardrobe(Transform g, Palette p)
    {
        const float x = 12.55f, z = 10.6f;
        Box(g, "WardrobeBody", new Vector3(x, 0.95f, z), new Vector3(0.6f, 1.9f, 1.6f), p.darkWood, true);
        Box(g, "WardrobePlinth", new Vector3(x - 0.02f, 0.04f, z), new Vector3(0.64f, 0.08f, 1.64f), p.wood, false);
        Box(g, "WardrobeCrown", new Vector3(x - 0.02f, 1.915f, z), new Vector3(0.64f, 0.03f, 1.64f), p.wood, false);

        Box(g, "WardrobeDoorR", new Vector3(x - 0.315f, 0.98f, z + 0.4f), new Vector3(0.03f, 1.72f, 0.78f), p.wood, false);
        Cyl(g, "WardrobeHandle", new Vector3(x - 0.34f, 0.98f, z + 0.06f), new Vector3(0.02f, 0.07f, 0.02f), p.brass, false);

        // the dark inside, where the left door should be
        Box(g, "WardrobeInside", new Vector3(x - 0.3035f, 0.98f, z - 0.4f), new Vector3(0.006f, 1.72f, 0.78f), p.black, false);
        Transform hinge = new GameObject("WardrobeHinge").transform;
        hinge.SetParent(g, false);
        hinge.localPosition = new Vector3(x - 0.315f, 0.98f, z - 0.79f);
        hinge.localRotation = Quaternion.Euler(0f, -32f, 0f);
        Box(hinge, "WardrobeDoorL", new Vector3(0f, 0f, 0.39f), new Vector3(0.03f, 1.72f, 0.78f), p.wood, false);
        Cyl(hinge, "WardrobeHandle", new Vector3(-0.025f, 0f, 0.72f), new Vector3(0.02f, 0.07f, 0.02f), p.brass, false);

        // Task 2 item: the coin, on top of the wardrobe near the front edge
        MakeItem(g, "Gold Coin", new Vector3(x - 0.15f, 1.93f, 10.3f), 0, p.gold, p.dark);
    }

    // Task 1: four coloured buttons on the east wall.
    static void BuildColourPanel(Transform g, Palette p, Room6Chest chest)
    {
        Box(g, "ButtonPanel", new Vector3(12.85f, 1.4f, 8.5f), new Vector3(0.05f, 0.3f, 1.1f), p.dark, true);
        Material[] mats = { p.red, p.blue, p.green, p.yellow };
        string[] names = { "Red", "Blue", "Green", "Yellow" };
        for (int i = 0; i < 4; i++)
        {
            GameObject b = Box(g, "Button_" + names[i], new Vector3(12.805f, 1.4f, 8.5f + (i - 1.5f) * 0.25f),
                               new Vector3(0.04f, 0.16f, 0.16f), mats[i], true);
            Room6Control c = b.AddComponent<Room6Control>();
            c.kind = Room6Control.Kind.Button;
            c.chest = chest;
            c.index = i;
            c.mover = b.transform;
        }
    }

    // Task 3: three switches in a metal box on the south wall, with a note beside it.
    static void BuildSwitchBox(Transform g, Palette p, Room6Chest chest)
    {
        Box(g, "SwitchBoxBack", new Vector3(11.15f, 1.3f, 4.135f), new Vector3(1.2f, 0.55f, 0.02f), p.metal, false);
        for (int i = 0; i < 3; i++)
        {
            float x = 10.8f + i * 0.35f;
            GameObject plate = Box(g, "LeverPlate" + (i + 1), new Vector3(x, 1.3f, 4.145f), new Vector3(0.2f, 0.3f, 0.04f), p.metal, true);

            Transform pivot = new GameObject("LeverPivot" + (i + 1)).transform;
            pivot.SetParent(g, false);
            pivot.localPosition = new Vector3(x, 1.3f, 4.19f);
            pivot.localRotation = Quaternion.Euler(150f, 0f, 0f);     // starts DOWN
            Box(pivot, "LeverHandle", new Vector3(0f, 0.125f, 0f), new Vector3(0.04f, 0.25f, 0.04f), p.dark, false);
            Box(pivot, "LeverKnob", new Vector3(0f, 0.27f, 0f), new Vector3(0.08f, 0.08f, 0.08f), p.red, false);

            Room6Control c = plate.AddComponent<Room6Control>();
            c.kind = Room6Control.Kind.Lever;
            c.chest = chest;
            c.index = i;
            c.mover = pivot;
        }

        GameObject note = Box(g, "Note_Switches", new Vector3(9.7f, 1.3f, 4.135f), new Vector3(0.3f, 0.4f, 0.02f), p.paper, true);
        note.GetComponent<Collider>().isTrigger = true;
        note.AddComponent<ReadableNote>().text =
            "SWITCH BOX\n\nLights out, the way Mother liked it. The power only works with the switches set like this:\n\nUP   DOWN   UP";
    }

    // ================================================================== decoration

    static void BuildRug(Transform g, Palette p)
    {
        Box(g, "Rug", new Vector3(BedX, 0.011f, 7.2f), new Vector3(3.0f, 0.02f, 2.2f), p.rug, false);
    }

    static void BuildBookshelf(Transform g, Palette p, System.Random rng)
    {
        const float cx = 5.2f, cz = 4.35f;
        for (int s = -1; s <= 1; s += 2)
            Box(g, "BookshelfSide", new Vector3(cx + s * 0.6f, 0.9f, cz), new Vector3(0.04f, 1.8f, 0.4f), p.wood, true);
        Box(g, "BookshelfBack", new Vector3(cx, 0.9f, Z0 + 0.015f), new Vector3(1.2f, 1.8f, 0.02f), p.darkWood, false);
        float[] boards = { 0.05f, 0.5f, 0.95f, 1.4f, 1.78f };
        foreach (float y in boards)
            Box(g, "BookshelfBoard", new Vector3(cx, y, cz), new Vector3(1.16f, 0.03f, 0.4f), p.wood, true);

        for (int shelf = 0; shelf < 4; shelf++)
        {
            float top = boards[shelf] + 0.015f;
            float x = cx - 0.55f;
            while (x < cx + 0.5f)
            {
                if (rng.NextDouble() < 0.12) { x += 0.08f; continue; }               // a gap
                float w = 0.03f + (float)rng.NextDouble() * 0.04f;
                float h = 0.18f + (float)rng.NextDouble() * 0.15f;
                GameObject book = Box(g, "BookItem", new Vector3(x + w / 2f, top + h / 2f, cz + 0.05f), new Vector3(w, h, 0.24f),
                                      p.books[rng.Next(p.books.Length)], false);
                if (rng.NextDouble() < 0.07) Rot(book, 0f, 0f, 12f);
                x += w + 0.004f;
            }
        }
    }

    // Window in the north wall with a moon behind dark glass and torn curtains.
    static void BuildWindow(Transform g, Palette p)
    {
        const float wx = 10.8f;
        Box(g, "WindowGlass", new Vector3(wx, 1.6f, 11.862f), new Vector3(0.9f, 1.1f, 0.016f), p.glass, false);
        Rot(Cyl(g, "WindowMoon", new Vector3(wx + 0.15f, 1.95f, 11.85f), new Vector3(0.2f, 0.003f, 0.2f), p.moon, false), 90f, 0f, 0f);

        Box(g, "WindowFrameTop", new Vector3(wx, 2.17f, 11.845f), new Vector3(1.06f, 0.07f, 0.05f), p.wood, false);
        Box(g, "WindowFrameBottom", new Vector3(wx, 1.03f, 11.845f), new Vector3(1.06f, 0.07f, 0.05f), p.wood, false);
        for (int s = -1; s <= 1; s += 2)
            Box(g, "WindowFrameSide", new Vector3(wx + s * 0.5f, 1.6f, 11.845f), new Vector3(0.07f, 1.2f, 0.05f), p.wood, false);
        Box(g, "WindowFrameBar", new Vector3(wx, 1.6f, 11.845f), new Vector3(0.04f, 1.1f, 0.05f), p.wood, false);
        Box(g, "WindowFrameBar", new Vector3(wx, 1.7f, 11.845f), new Vector3(0.95f, 0.04f, 0.05f), p.wood, false);
        Box(g, "WindowSill", new Vector3(wx, 0.99f, 11.8f), new Vector3(1.2f, 0.04f, 0.14f), p.wood, false);

        Rot(Cyl(g, "CurtainRod", new Vector3(wx, 2.38f, 11.78f), new Vector3(0.025f, 0.78f, 0.025f), p.brass, false), 0f, 0f, 90f);
        Box(g, "CurtainL", new Vector3(wx - 0.52f, 1.63f, 11.77f), new Vector3(0.4f, 1.5f, 0.07f), p.curtain, false);
        Box(g, "CurtainR", new Vector3(wx + 0.52f, 1.83f, 11.77f), new Vector3(0.4f, 1.1f, 0.07f), p.curtain, false);   // torn short
        Rot(Box(g, "CurtainR", new Vector3(wx + 0.34f, 1.2f, 11.73f), new Vector3(0.12f, 0.3f, 0.05f), p.curtain, false), 0f, 0f, -14f);
    }

    static void BuildMirror(Transform g, Palette p)
    {
        const float mx = 5f, my = 1.65f;
        Box(g, "MirrorGlass", new Vector3(mx, my, 11.862f), new Vector3(1.0f, 0.9f, 0.016f), p.mirror, false);
        Box(g, "MirrorFrameTop", new Vector3(mx, my + 0.48f, 11.845f), new Vector3(1.2f, 0.08f, 0.05f), p.gilt, false);
        Box(g, "MirrorFrameBottom", new Vector3(mx, my - 0.48f, 11.845f), new Vector3(1.2f, 0.08f, 0.05f), p.gilt, false);
        for (int s = -1; s <= 1; s += 2)
            Box(g, "MirrorFrameSide", new Vector3(mx + s * 0.56f, my, 11.845f), new Vector3(0.08f, 1.0f, 0.05f), p.gilt, false);
    }

    static void BuildPictures(Transform g, Palette p)
    {
        // above the bed (a little crooked)
        Transform a = new GameObject("PictureLandscape").transform;
        a.SetParent(g, false);
        a.localPosition = new Vector3(BedX, 2.15f, 11.845f);
        a.localRotation = Quaternion.Euler(0f, 0f, -4f);
        Box(a, "PictureFrameA", Vector3.zero, new Vector3(0.9f, 0.6f, 0.04f), p.gilt, false);
        Box(a, "PictureCanvas_Landscape", new Vector3(0f, 0f, -0.0225f), new Vector3(0.78f, 0.48f, 0.006f), p.canvas, false);

        // portrait on the east wall, south of the colour panel
        Transform b = new GameObject("PicturePortrait").transform;
        b.SetParent(g, false);
        b.localPosition = new Vector3(12.855f, 1.7f, 6.2f);
        Box(b, "PictureFrameB", Vector3.zero, new Vector3(0.04f, 0.9f, 0.7f), p.gilt, false);
        Box(b, "PictureCanvas_Portrait", new Vector3(-0.0225f, 0f, 0f), new Vector3(0.006f, 0.78f, 0.58f), p.canvas, false);
    }

    static void BuildToys(Transform g, Palette p)
    {
        Box(g, "ToyBlock", new Vector3(9.9f, 0.06f, 6.4f), new Vector3(0.12f, 0.12f, 0.12f), p.red, false);
        Rot(Box(g, "ToyBlock", new Vector3(10.08f, 0.06f, 6.52f), new Vector3(0.12f, 0.12f, 0.12f), p.blue, false), 0f, 30f, 0f);
        Rot(Box(g, "ToyBlock", new Vector3(9.97f, 0.18f, 6.46f), new Vector3(0.12f, 0.12f, 0.12f), p.yellow, false), 0f, 12f, 0f);
        Ball(g, "ToyBall", new Vector3(6.1f, 0.1f, 9.2f), new Vector3(0.2f, 0.2f, 0.2f), p.red, false);
    }

    // skirting boards on all four walls (the west wall has a gap for the door)
    static void BuildTrim(Transform g, Palette p)
    {
        float cx = (X0 + X1) / 2f, w = X1 - X0;
        Box(g, "Baseboard", new Vector3(cx, 0.07f, Z0 + 0.02f), new Vector3(w, 0.14f, 0.04f), p.wood, false);
        Box(g, "Baseboard", new Vector3(cx, 0.07f, Z1 - 0.02f), new Vector3(w, 0.14f, 0.04f), p.wood, false);
        Box(g, "Baseboard", new Vector3(X1 - 0.02f, 0.07f, (Z0 + Z1) / 2f), new Vector3(0.04f, 0.14f, Z1 - Z0), p.wood, false);
        float a = 7.2f - Z0, b = Z1 - 8.8f;
        Box(g, "Baseboard", new Vector3(X0 + 0.02f, 0.07f, Z0 + a / 2f), new Vector3(0.04f, 0.14f, a), p.wood, false);
        Box(g, "Baseboard", new Vector3(X0 + 0.02f, 0.07f, 8.8f + b / 2f), new Vector3(0.04f, 0.14f, b), p.wood, false);
    }

    // ================================================================== lights

    void BuildLighting(Transform g, Palette p)
    {
        // ceiling lamp
        Cyl(g, "CeilingCord", new Vector3(8f, 3.08f, 8f), new Vector3(0.012f, 0.12f, 0.012f), p.dark, false);
        Cyl(g, "CeilingShade", new Vector3(8f, 2.92f, 8f), new Vector3(0.4f, 0.06f, 0.4f), p.dark, false);
        Ball(g, "CeilingBulb", new Vector3(8f, 2.84f, 8f), new Vector3(0.09f, 0.09f, 0.09f), p.shade, false);
        MakeLight(g, "Room6 Light", new Vector3(8f, 2.75f, 8f), LightType.Point, 14f, roomLightIntensity, new Color(1f, 0.93f, 0.82f));

        // bedside lamp on the right nightstand
        Cyl(g, "LampBase", new Vector3(NightRightX + 0.1f, 0.655f, NightZ + 0.05f), new Vector3(0.14f, 0.015f, 0.14f), p.dark, false);
        Cyl(g, "LampStem", new Vector3(NightRightX + 0.1f, 0.76f, NightZ + 0.05f), new Vector3(0.02f, 0.12f, 0.02f), p.dark, false);
        Cyl(g, "LampShade", new Vector3(NightRightX + 0.1f, 0.93f, NightZ + 0.05f), new Vector3(0.22f, 0.08f, 0.22f), p.shade, false);
        if (bedsideLamp)
        {
            GameObject lamp = MakeLight(g, "Bedside Lamp Light", new Vector3(NightRightX + 0.1f, 0.95f, NightZ + 0.05f),
                                        LightType.Point, 5.5f, 0.7f, new Color(1f, 0.78f, 0.5f));
            if (lampFlicker)
            {
                System.Type flicker = System.Type.GetType("LightFlicker");     // optional: only if the script exists
                if (flicker != null) lamp.AddComponent(flicker);
            }
        }

        // cold light through the window
        if (moonlight)
        {
            GameObject moon = MakeLight(g, "Moonlight", new Vector3(10.95f, 1.9f, 11.7f), LightType.Spot, 8f, 1.2f, new Color(0.55f, 0.65f, 1f));
            moon.transform.localRotation = Quaternion.Euler(35f, 180f, 0f);        // out of the window: -z and a bit down
            moon.GetComponent<Light>().spotAngle = 65f;
        }
    }

    static GameObject MakeLight(Transform parent, string name, Vector3 pos, LightType type, float range, float intensity, Color color)
    {
        GameObject o = new GameObject(name);
        o.transform.SetParent(parent, false);
        o.transform.localPosition = pos;
        Light l = o.AddComponent<Light>();
        l.type = type;
        l.range = range;
        l.intensity = intensity;
        l.color = color;
        return o;
    }

    // ================================================================== materials

    class Palette
    {
        public Material source;
        public Material wood, darkWood, oak, gilt, metal, brass, dark, black, paper, gold, silver, gem, red, blue, green, yellow;
        public Material mattress, blanket, pillow, curtain, rug, fur, canvas, mirror, shade, glass, moon;
        public Material[] slots, books;

        public Palette(Material s)
        {
            source = s;
            wood = Tint(s, 0.38f, 0.25f, 0.14f);
            darkWood = Tint(s, 0.22f, 0.13f, 0.07f);
            oak = Tint(s, 0.50f, 0.36f, 0.20f);
            gilt = Tint(s, 0.62f, 0.50f, 0.22f);
            metal = Tint(s, 0.55f, 0.57f, 0.60f);
            brass = Tint(s, 0.80f, 0.62f, 0.25f);
            dark = Tint(s, 0.12f, 0.12f, 0.12f);
            black = Tint(s, 0.04f, 0.04f, 0.04f);
            paper = Tint(s, 0.96f, 0.93f, 0.78f);
            gold = Tint(s, 1.00f, 0.78f, 0.10f);
            silver = Tint(s, 0.78f, 0.80f, 0.84f);
            gem = Tint(s, 0.10f, 0.75f, 0.30f);
            red = Tint(s, 0.85f, 0.10f, 0.10f);
            blue = Tint(s, 0.10f, 0.30f, 0.85f);
            green = Tint(s, 0.10f, 0.65f, 0.20f);
            yellow = Tint(s, 0.95f, 0.85f, 0.10f);

            mattress = Tint(s, 0.85f, 0.82f, 0.74f);
            blanket = Tint(s, 0.50f, 0.12f, 0.14f);
            pillow = Tint(s, 0.88f, 0.86f, 0.80f);
            curtain = Tint(s, 0.26f, 0.34f, 0.28f);
            rug = Tint(s, 1f, 1f, 1f);
            fur = Tint(s, 0.55f, 0.37f, 0.22f);
            canvas = Tint(s, 1f, 1f, 1f);
            mirror = Tint(s, 0.50f, 0.53f, 0.56f);

            shade = Unlit(1f, 0.75f, 0.40f);          // lit-looking lamp shade and bulb
            glass = Unlit(0.04f, 0.06f, 0.14f);       // night outside
            moon = Unlit(0.85f, 0.90f, 1f);

            slots = new Material[]
            {
                Tint(s, 0.35f, 0.28f, 0.05f), Tint(s, 0.30f, 0.30f, 0.32f), Tint(s, 0.05f, 0.25f, 0.10f)
            };
            books = new Material[]
            {
                Tint(s, 0.45f, 0.12f, 0.12f), Tint(s, 0.15f, 0.25f, 0.40f), Tint(s, 0.20f, 0.35f, 0.22f),
                Tint(s, 0.50f, 0.40f, 0.20f), Tint(s, 0.30f, 0.18f, 0.35f), Tint(s, 0.35f, 0.30f, 0.25f)
            };
        }
    }

    static Material Tint(Material source, float r, float g, float b)
    {
        Material m = new Material(source);
        m.color = new Color(r, g, b);
        return m;
    }

    static Material Unlit(float r, float g, float b)
    {
        Material m = new Material(Shader.Find("Sprites/Default"));
        m.color = new Color(r, g, b, 1f);
        return m;
    }

    // ================================================================== the puzzle items

    // kind: 0 = coin, 1 = gear, 2 = gem. Visual only (no collider).
    static void Model(Transform p, int kind, Material a, Material b)
    {
        if (kind == 0)
            Cyl(p, "Coin", new Vector3(0f, 0.005f, 0f), new Vector3(0.12f, 0.005f, 0.12f), a, false);
        else if (kind == 1)
        {
            Cyl(p, "Gear", new Vector3(0f, 0.006f, 0f), new Vector3(0.16f, 0.006f, 0.16f), a, false);
            Cyl(p, "Hub", new Vector3(0f, 0.013f, 0f), new Vector3(0.06f, 0.007f, 0.06f), b, false);
        }
        else
        {
            GameObject g = Box(p, "Gem", new Vector3(0f, 0.07f, 0f), new Vector3(0.09f, 0.09f, 0.09f), a, false);
            g.transform.localRotation = Quaternion.Euler(45f, 0f, 45f);
        }
    }

    static void MakeItem(Transform parent, string itemName, Vector3 pos, int kind, Material a, Material b)
    {
        GameObject g = new GameObject(itemName.Replace(' ', '_'));
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        Model(g.transform, kind, a, b);
        BoxCollider hit = g.AddComponent<BoxCollider>();              // one easy-to-aim trigger box
        hit.isTrigger = true;
        hit.center = new Vector3(0f, 0.06f, 0f);
        hit.size = new Vector3(0.22f, 0.15f, 0.22f);
        g.AddComponent<PickupItem>().itemName = itemName;
    }

    // ================================================================== small helpers

    static Transform Group(Transform parent, string name)
    {
        Transform t = new GameObject(name).transform;
        t.SetParent(parent, false);
        return t;
    }

    static GameObject Rot(GameObject g, float x, float y, float z)
    {
        g.transform.localRotation = Quaternion.Euler(x, y, z);
        return g;
    }

    static GameObject Box(Transform parent, string name, Vector3 pos, Vector3 size, Material mat, bool collider)
    {
        return Prim(PrimitiveType.Cube, parent, name, pos, size, mat, collider);
    }

    static GameObject Cyl(Transform parent, string name, Vector3 pos, Vector3 size, Material mat, bool collider)
    {
        return Prim(PrimitiveType.Cylinder, parent, name, pos, size, mat, collider);
    }

    static GameObject Ball(Transform parent, string name, Vector3 pos, Vector3 size, Material mat, bool collider)
    {
        return Prim(PrimitiveType.Sphere, parent, name, pos, size, mat, collider);
    }

    static GameObject Prim(PrimitiveType type, Transform parent, string name, Vector3 pos, Vector3 size, Material mat, bool collider)
    {
        GameObject g = GameObject.CreatePrimitive(type);
        g.name = name;
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localScale = size;
        g.GetComponent<Renderer>().sharedMaterial = mat;
        if (!collider) Strip(g.GetComponent<Collider>());
        return g;
    }

    static void Strip(Object o)
    {
        if (Application.isPlaying) Destroy(o); else DestroyImmediate(o);
    }
}
