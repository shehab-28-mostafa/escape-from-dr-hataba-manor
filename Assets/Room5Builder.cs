using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

// Room 5 (Door 5): a dark, messy, horrifying STORAGE ROOM: cobwebs, blood, a hanging-bag slaughterhouse corner, a doll, skulls...
// No lights are added: the flashlight (F) is the only light. Textures are added at Play by Room5StorageTextures.cs.
// THE FROZEN KEY. Put this on EscapeHouse, then use its three-dot menu:
//   Build Room 5 Puzzle  / Remove Room 5 Puzzle
//
// Solution (for testing):
//   1. Read the note on the workbench (it says where the hairdryer is).
//   2. Pick up the Hairdryer from the old table in the north-west corner (press E).
//   3. Press E on the ice block on the workbench: it melts and the key drops.
//   4. Pick up the key: Key 6 opens Door 6.
// Everything is created under one object "Room5 Puzzle". Building again replaces the old version of this room.
public class Room5Builder : MonoBehaviour
{
    public const string RootName = "Room5 Puzzle";

    public int keyNumber = 6;
    public string heatItemName = "Hairdryer";
    public int seed = 7;                                                   // change it to shuffle the clutter
    public Vector3 dresserPosition = new Vector3(-5.5f, 0f, 11.625f);      // floor point under the workbench with the ice
    public Vector3 bedsideTablePosition = new Vector3(-11f, 0f, 10.8f);    // floor point under the old table with the hairdryer

    // Areas the clutter must keep free: x min, x max, z min, z max (door, walkways, furniture)
    static readonly Vector4[] Clear =
    {
        new Vector4(-9.8f, -3.1f, 6.9f, 9.1f),     // from the door into the room
        new Vector4(-6.8f, -4.2f, 6.9f, 11.9f),    // to the workbench
        new Vector4(-12.0f, -10.0f, 8.8f, 11.9f),  // to the old table and barrels
        new Vector4(-5.0f, -3.1f, 4.1f, 6.2f),     // crate stack
        new Vector4(-8.6f, -7.4f, 5.0f, 6.2f)      // tipped crate
    };

    // If you forget to build, the room is built when you press Play.
    void Start()
    {
        if (!Exists()) BuildRoom5Puzzle();
    }

    bool Exists()
    {
        foreach (Transform child in transform)
            if (child.name == RootName) return true;
        return false;
    }

    [ContextMenu("Build Room 5 Puzzle")]
    public void BuildRoom5Puzzle()
    {
        RemoveRoom5Puzzle();

        GameObject root = new GameObject(RootName);
        root.transform.SetParent(transform, false);
        Transform t = root.transform;

        GameObject probe = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Material source = probe.GetComponent<Renderer>().sharedMaterial;
        Strip(probe);

        Material wood = Tint(source, 0.30f, 0.20f, 0.11f);
        Material darkWood = Tint(source, 0.18f, 0.12f, 0.07f);
        Material metal = Tint(source, 0.30f, 0.32f, 0.34f);
        Material paper = Tint(source, 0.85f, 0.82f, 0.68f);
        Material oldPaper = Tint(source, 0.55f, 0.52f, 0.42f);
        Material pink = Tint(source, 0.85f, 0.25f, 0.45f);
        Material dark = Tint(source, 0.12f, 0.12f, 0.12f);
        Material web = Tint(source, 0.85f, 0.85f, 0.82f);
        Material[] card =
        {
            Tint(source, 0.48f, 0.36f, 0.22f), Tint(source, 0.40f, 0.30f, 0.20f), Tint(source, 0.55f, 0.50f, 0.42f)
        };

        // Dim, see-through ice (Sprites/Default has no lighting, so it is tinted dark to fit the dark room)
        Shader alpha = Shader.Find("Sprites/Default");
        Material ice = alpha != null ? new Material(alpha) : new Material(source);
        ice.color = new Color(0.30f, 0.42f, 0.50f, 0.5f);
        Material water = alpha != null ? new Material(alpha) : new Material(source);
        water.color = new Color(0.20f, 0.30f, 0.40f, 0.6f);

        System.Random rng = new System.Random(seed);

        // ---------------- THE PUZZLE ----------------

        // Workbench with the frozen key
        Vector3 d = dresserPosition;
        Cube(t, "Workbench", d + new Vector3(0f, 0.45f, 0f), new Vector3(1.6f, 0.9f, 0.5f), wood, true);
        Vector3 top = d + new Vector3(0f, 0.9f, 0f);

        Transform iceRoot = new GameObject("IceRoot").transform;     // pivot at the bottom, so it melts downwards
        iceRoot.SetParent(t, false);
        iceRoot.localPosition = top;
        GameObject iceCube = Cube(iceRoot, "Ice", new Vector3(0f, 0.275f, 0f), new Vector3(0.5f, 0.55f, 0.4f), ice, true);

        GameObject puddle = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        puddle.name = "Puddle";
        puddle.transform.SetParent(t, false);
        puddle.transform.localPosition = top + new Vector3(0f, 0.004f, 0f);
        puddle.transform.localScale = new Vector3(0.9f, 0.003f, 0.7f);
        puddle.GetComponent<Renderer>().sharedMaterial = water;
        Strip(puddle.GetComponent<Collider>());
        puddle.SetActive(false);

        GameObject key = PickupItem.MakeKey(keyNumber, t, top + new Vector3(0f, 0.30f, 0f));
        key.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        key.GetComponent<BoxCollider>().enabled = false;            // cannot be taken until it has dropped

        Room5Ice melt = iceRoot.gameObject.AddComponent<Room5Ice>();
        melt.requiredItem = heatItemName;
        melt.key = key.transform;
        melt.iceBlock = iceCube.transform;
        melt.puddle = puddle.transform;
        melt.keyRest = top + new Vector3(0f, 0.03f, 0f);

        // Note on the workbench
        GameObject note = Cube(t, "Note_Workbench", d + new Vector3(-0.55f, 0.905f, 0f), new Vector3(0.3f, 0.01f, 0.4f), paper, true);
        note.transform.localRotation = Quaternion.Euler(0f, 10f, 0f);
        note.GetComponent<Collider>().isTrigger = true;
        note.AddComponent<ReadableNote>().text =
            "A note:\n\nI froze the spare key so nobody could take it.\n" +
            "Ice does not stand a chance against warm air.\n\n" +
            "My hairdryer is on the old table in the north-west corner, behind the barrels.\n" +
            "Mind the spiders.";

        // Old table with the hairdryer
        Vector3 b = bedsideTablePosition;
        Cube(t, "OldTable", b + new Vector3(0f, 0.25f, 0f), new Vector3(0.5f, 0.5f, 0.4f), darkWood, true);

        GameObject dryer = new GameObject("Hairdryer");
        dryer.transform.SetParent(t, false);
        dryer.transform.localPosition = b + new Vector3(0f, 0.5f, 0f);
        dryer.transform.localRotation = Quaternion.Euler(0f, 25f, 0f);
        Cube(dryer.transform, "Body", new Vector3(0f, 0.09f, 0f), new Vector3(0.2f, 0.09f, 0.09f), pink, false);
        Cube(dryer.transform, "Nozzle", new Vector3(0.13f, 0.09f, 0f), new Vector3(0.06f, 0.07f, 0.07f), dark, false);
        Cube(dryer.transform, "Handle", new Vector3(-0.04f, 0.045f, 0f), new Vector3(0.04f, 0.09f, 0.05f), dark, false);
        BoxCollider hit = dryer.AddComponent<BoxCollider>();         // one easy-to-aim trigger box
        hit.isTrigger = true;
        hit.center = new Vector3(0f, 0.07f, 0f);
        hit.size = new Vector3(0.34f, 0.16f, 0.14f);
        dryer.AddComponent<PickupItem>().itemName = heatItemName;

        // ---------------- THE STORAGE-ROOM MESS ----------------

        // Three metal shelving units along the west wall, full of boxes
        for (int i = 0; i < 3; i++)
            Shelf(t, 5.0f + i * 1.5f, metal, card, rng);

        // Barrels in the north-west corner (hiding the hairdryer table)
        Cyl(t, "Barrel", new Vector3(-12.3f, 0.45f, 11.3f), new Vector3(0.6f, 0.45f, 0.6f), darkWood, true);
        Cyl(t, "Barrel", new Vector3(-11.65f, 0.45f, 11.55f), new Vector3(0.6f, 0.45f, 0.6f), darkWood, true);

        // Crate stack in the south-east corner
        Cube(t, "Crate", new Vector3(-4.2f, 0.35f, 4.8f), new Vector3(0.7f, 0.7f, 0.7f), wood, true);
        Cube(t, "Crate", new Vector3(-3.55f, 0.35f, 5.5f), new Vector3(0.7f, 0.7f, 0.7f), wood, true);
        GameObject top1 = Cube(t, "Crate", new Vector3(-4.1f, 1.05f, 4.95f), new Vector3(0.7f, 0.7f, 0.7f), wood, true);
        top1.transform.localRotation = Quaternion.Euler(0f, 18f, 0f);

        // A crate knocked over, planks leaning on the north wall
        GameObject tipped = Cube(t, "TippedCrate", new Vector3(-8.0f, 0.35f, 5.6f), new Vector3(0.7f, 0.7f, 0.7f), wood, true);
        tipped.transform.localRotation = Quaternion.Euler(0f, 25f, 38f);
        for (int i = 0; i < 3; i++)
        {
            GameObject plank = Cube(t, "Plank", new Vector3(-9.3f + i * 0.35f, 0.95f, 11.78f), new Vector3(0.15f, 1.9f, 0.03f), wood, false);
            plank.transform.localRotation = Quaternion.Euler(5f + i * 2f, 0f, 0f);
        }

        // Boxes scattered on the floor (never in the walkways), some stacked
        int placed = 0;
        for (int tries = 0; tries < 400 && placed < 16; tries++)
        {
            float x = Rnd(rng, -11.9f, -3.7f), z = Rnd(rng, 4.5f, 11.5f);
            if (Blocked(x, z, 0.5f)) continue;

            float w = Rnd(rng, 0.3f, 0.7f), h = Rnd(rng, 0.25f, 0.6f), dp = Rnd(rng, 0.3f, 0.7f);
            float yaw = Rnd(rng, 0f, 180f);
            GameObject box = Cube(t, "Box", new Vector3(x, h / 2f, z), new Vector3(w, h, dp), card[rng.Next(card.Length)], true);
            box.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);

            if (rng.NextDouble() < 0.35)
            {
                float h2 = Rnd(rng, 0.15f, 0.3f);
                GameObject box2 = Cube(t, "Box", new Vector3(x, h + h2 / 2f, z), new Vector3(w * 0.7f, h2, dp * 0.7f), card[rng.Next(card.Length)], false);
                box2.transform.localRotation = Quaternion.Euler(0f, yaw + Rnd(rng, -25f, 25f), 0f);
            }
            placed++;
        }

        // Paper scraps on the floor
        for (int i = 0; i < 10; i++)
        {
            GameObject scrap = Cube(t, "Paper", new Vector3(Rnd(rng, -12f, -3.5f), 0.008f, Rnd(rng, 4.5f, 11.5f)),
                                    new Vector3(0.2f, 0.004f, 0.28f), oldPaper, false);
            scrap.transform.localRotation = Quaternion.Euler(0f, Rnd(rng, 0f, 180f), 0f);
        }

        // ---------------- COBWEBS (lit material: you only see them in the flashlight beam) ----------------
        Vector3 down = Vector3.down;
        float y = 3.19f;
        Web(t, new Vector3(-12.86f, y, 11.86f), down, Vector3.back, 0.8f, web);     // north-west corner, west wall
        Web(t, new Vector3(-12.86f, y, 11.86f), down, Vector3.right, 1.0f, web);    // north-west corner, north wall
        Web(t, new Vector3(-12.86f, y, 4.14f), down, Vector3.forward, 0.8f, web);   // south-west corner
        Web(t, new Vector3(-3.14f, y, 11.86f), down, Vector3.left, 1.0f, web);      // north-east corner
        Web(t, new Vector3(-3.14f, y, 4.14f), down, Vector3.left, 1.0f, web);       // south-east corner
        Web(t, new Vector3(-8.0f, y, 4.14f), down, Vector3.right, 0.9f, web);       // south wall, middle
        for (int i = 0; i < 8; i++)                                                 // loose strands hanging from the ceiling
        {
            float x = Rnd(rng, -12f, -4f), z = Rnd(rng, 5f, 11f), len = Rnd(rng, 0.3f, 0.9f);
            Strand(t, new Vector3(x, 3.2f, z), new Vector3(x + Rnd(rng, -0.05f, 0.05f), 3.2f - len, z), web);
        }

        // ---------------- HORROR DRESSING (decoration only: the puzzle above is not affected) ----------------
        Horror(t, rng, source, web);

        // No light is created here on purpose: the player's flashlight is the only light in this room.

#if UNITY_EDITOR
        if (!Application.isPlaying) Undo.RegisterCreatedObjectUndo(root, "Build Room 5");
#endif
    }

    [ContextMenu("Remove Room 5 Puzzle")]
    public void RemoveRoom5Puzzle()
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


    // ---- horror dressing ----

    static void Horror(Transform t, System.Random rng, Material source, Material web)
    {
        Material blood = Tint(source, 0.33f, 0.02f, 0.02f);
        Material dried = Tint(source, 0.17f, 0.01f, 0.01f);
        Material bone = Tint(source, 0.72f, 0.68f, 0.58f);
        Material rope = Tint(source, 0.35f, 0.28f, 0.18f);
        Material rust = Tint(source, 0.32f, 0.17f, 0.08f);
        Material sheet = Tint(source, 0.62f, 0.62f, 0.56f);
        Material dress = Tint(source, 0.30f, 0.04f, 0.07f);
        Material skin = Tint(source, 0.78f, 0.68f, 0.60f);
        Material black = Tint(source, 0.03f, 0.03f, 0.03f);
        Shader unlit = Shader.Find("Sprites/Default");
        Material glow = unlit != null ? new Material(unlit) : new Material(source);
        glow.color = new Color(0.9f, 0.08f, 0.03f);          // not affected by light: glows in the dark

        // Blood on the floor: a drag trail from the door that ends under a hanging bag, plus pools
        Vector3[] path =
        {
            new Vector3(-3.5f, 0f, 8.0f), new Vector3(-6.0f, 0f, 7.9f),
            new Vector3(-8.6f, 0f, 8.4f), new Vector3(-9.6f, 0f, 10.3f)
        };
        for (int i = 0; i < path.Length - 1; i++)
        {
            float len = (path[i + 1] - path[i]).magnitude;
            for (float d = 0f; d < len; d += 0.4f)
            {
                Vector3 p = Vector3.Lerp(path[i], path[i + 1], d / len) + new Vector3(Rnd(rng, -0.12f, 0.12f), 0f, Rnd(rng, -0.12f, 0.12f));
                Pool(t, p, Rnd(rng, 0.12f, 0.24f), rng.NextDouble() < 0.6 ? blood : dried, rng);
            }
        }
        Pool(t, new Vector3(-9.6f, 0f, 10.3f), 0.8f, blood, rng);
        Pool(t, new Vector3(-10.9f, 0f, 5.6f), 0.6f, dried, rng);
        Pool(t, new Vector3(-7.7f, 0f, 5.4f), 0.5f, dried, rng);

        // Two hanging bags (something heavy is wrapped inside) and meat hooks
        HangingBag(t, -9.6f, 10.3f, 1.0f, sheet, rope, blood, rng);
        HangingBag(t, -10.9f, 5.6f, 1.05f, sheet, rope, dried, rng);
        Chain(t, -6.0f, 10.2f, 12, rust);
        Chain(t, -8.2f, 6.0f, 10, rust);
        Chain(t, -4.6f, 9.8f, 14, rust);

        // Bloody handprints and splatters on the walls
        Hand(t, 'N', -11.0f, 1.35f, 1.0f, 8f, blood);
        Hand(t, 'N', -9.4f, 1.70f, 0.9f, -12f, blood);
        Hand(t, 'N', -7.2f, 1.50f, 1.1f, 20f, dried);
        Hand(t, 'N', -6.1f, 1.15f, 1.0f, -5f, blood);
        Hand(t, 'E', 10.3f, 1.20f, 1.0f, 0f, blood);
        Hand(t, 'E', 5.2f, 1.00f, 0.9f, 15f, dried);
        Splat(t, 'N', -8.3f, 2.0f, 0.45f, 22, rng, blood);
        Splat(t, 'E', 5.8f, 1.9f, 0.30f, 12, rng, dried);
        Splat(t, 'S', -7.5f, 1.6f, 0.40f, 14, rng, blood);

        // Scratches: someone counted the days
        Tally(t, 'W', 9.35f, 1.9f, 12, rng, black);

        // A doll sitting in the corner by the door, staring at you
        Doll(t, new Vector3(-3.75f, 0f, 10.7f), 165f, dress, skin, black, blood);

        // Skulls
        Skull(t, new Vector3(-4.1f, 1.50f, 4.95f), 150f, bone, black);
        Skull(t, new Vector3(-12.6f, 1.66f, 6.2f), -80f, bone, black);
        Skull(t, new Vector3(-12.6f, 1.66f, 6.62f), -100f, bone, black);

        // A chair on its side
        Chair(t, new Vector3(-10.4f, 0.27f, 6.5f), 40f, rust);

        // Two red eyes in the dark corner, and egg sacs in the cobwebs
        Prim(PrimitiveType.Sphere, t, "Eyes", new Vector3(-12.38f, 1.45f, 11.8f), new Vector3(0.06f, 0.035f, 0.02f), glow, false);
        Prim(PrimitiveType.Sphere, t, "Eyes", new Vector3(-12.2f, 1.45f, 11.8f), new Vector3(0.06f, 0.035f, 0.02f), glow, false);
        for (int i = 0; i < 6; i++)
            Prim(PrimitiveType.Sphere, t, "EggSac", new Vector3(-12.78f + Rnd(rng, -0.12f, 0.12f), 3.08f + Rnd(rng, -0.1f, 0f), 11.78f + Rnd(rng, -0.12f, 0.05f)),
                 Vector3.one * Rnd(rng, 0.06f, 0.11f), web, false);
    }

    static void Pool(Transform t, Vector3 pos, float radius, Material mat, System.Random rng)
    {
        GameObject g = Cyl(t, "Blood", new Vector3(pos.x, 0.012f, pos.z),
                           new Vector3(radius * 2f * Rnd(rng, 0.85f, 1.15f), 0.003f, radius * 2f * Rnd(rng, 0.85f, 1.15f)), mat, false);
        g.transform.localRotation = Quaternion.Euler(0f, Rnd(rng, 0f, 180f), 0f);
        if (radius < 0.4f) return;
        for (int i = 0; i < 4; i++)
        {
            float a = Rnd(rng, 0f, 6.28f), r = radius * Rnd(rng, 1.2f, 1.7f), s = Rnd(rng, 0.04f, 0.1f);
            Cyl(t, "Blood", new Vector3(pos.x + Mathf.Cos(a) * r, 0.012f, pos.z + Mathf.Sin(a) * r), new Vector3(s, 0.003f, s), mat, false);
        }
    }

    // A long bag wrapped in sheeting, hanging on a rope; blood drips from the bottom onto the floor
    static void HangingBag(Transform t, float x, float z, float ropeLen, Material sheet, Material rope, Material blood, System.Random rng)
    {
        Cube(t, "Rope", new Vector3(x, 3.2f - ropeLen / 2f, z), new Vector3(0.03f, ropeLen, 0.03f), rope, false);
        float centre = 3.2f - ropeLen - 0.8f;
        Prim(PrimitiveType.Capsule, t, "Bag", new Vector3(x, centre, z), new Vector3(0.40f, 0.8f, 0.33f), sheet, true);
        Cube(t, "Rope", new Vector3(x, centre + 0.45f, z), new Vector3(0.26f, 0.03f, 0.22f), rope, false);   // tied round the middle
        float bottom = centre - 0.8f;
        if (bottom > 0.05f)
            Cube(t, "Blood", new Vector3(x, bottom / 2f, z), new Vector3(0.012f, bottom, 0.012f), blood, false);
    }

    static void Chain(Transform t, float x, float z, int links, Material mat)
    {
        float y = 3.2f;
        for (int i = 0; i < links; i++)
        {
            y -= 0.055f;
            GameObject l = Cube(t, "Link", new Vector3(x, y, z), new Vector3(0.035f, 0.06f, 0.012f), mat, false);
            l.transform.localRotation = Quaternion.Euler(0f, i % 2 == 0 ? 0f : 90f, 0f);
        }
        Cube(t, "Hook", new Vector3(x, y - 0.12f, z), new Vector3(0.02f, 0.22f, 0.02f), mat, false);
        Cube(t, "Hook", new Vector3(x, y - 0.23f, z + 0.04f), new Vector3(0.02f, 0.02f, 0.10f), mat, false);
        Cube(t, "Hook", new Vector3(x, y - 0.19f, z + 0.085f), new Vector3(0.02f, 0.07f, 0.02f), mat, false);
    }

    // wall: N (z=12), S (z=4), W (x=-13), E (x=-3). "along" is x on N/S walls and z on W/E walls.
    // The group is flat against the inner face; local +x is to the right when you face the wall.
    static Transform WallGroup(Transform t, char wall, float along, float y, string name)
    {
        const float off = 0.012f;
        Vector3 pos;
        float yaw;
        switch (wall)
        {
            case 'N': pos = new Vector3(along, y, 11.875f - off); yaw = 0f; break;
            case 'S': pos = new Vector3(along, y, 4.125f + off); yaw = 180f; break;
            case 'W': pos = new Vector3(-12.875f + off, y, along); yaw = -90f; break;
            default: pos = new Vector3(-3.125f - off, y, along); yaw = 90f; break;
        }
        GameObject g = new GameObject(name);
        g.transform.SetParent(t, false);
        g.transform.localPosition = pos;
        g.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
        return g.transform;
    }

    static void Hand(Transform t, char wall, float along, float y, float scale, float roll, Material mat)
    {
        Transform g = WallGroup(t, wall, along, y, "BloodHand");
        g.localScale = Vector3.one * scale;
        g.Rotate(0f, 0f, roll, Space.Self);
        Cube(g, "Blood", Vector3.zero, new Vector3(0.09f, 0.10f, 0.01f), mat, false);
        float[] h = { 0.065f, 0.085f, 0.075f, 0.055f };
        for (int i = 0; i < 4; i++)
            Cube(g, "Blood", new Vector3(-0.033f + i * 0.022f, 0.05f + h[i] / 2f, 0f), new Vector3(0.018f, h[i], 0.01f), mat, false);
        GameObject thumb = Cube(g, "Blood", new Vector3(0.06f, 0f, 0f), new Vector3(0.02f, 0.065f, 0.01f), mat, false);
        thumb.transform.localRotation = Quaternion.Euler(0f, 0f, -55f);
        Cube(g, "Blood", new Vector3(-0.02f, -0.23f, 0f), new Vector3(0.014f, 0.36f, 0.008f), mat, false);      // smears running down
        Cube(g, "Blood", new Vector3(0.03f, -0.13f, 0f), new Vector3(0.012f, 0.16f, 0.008f), mat, false);
    }

    static void Splat(Transform t, char wall, float along, float y, float spread, int count, System.Random rng, Material mat)
    {
        Transform g = WallGroup(t, wall, along, y, "BloodSplat");
        for (int i = 0; i < count; i++)
        {
            float dx = Rnd(rng, -spread, spread), dy = Rnd(rng, -spread * 0.7f, spread * 0.7f);
            float s = Rnd(rng, 0.02f, 0.11f) * (1f - 0.5f * Mathf.Sqrt(dx * dx + dy * dy) / spread);
            GameObject b = Cube(g, "Blood", new Vector3(dx, dy, 0f), new Vector3(s, s * Rnd(rng, 0.6f, 1.4f), 0.008f), mat, false);
            b.transform.localRotation = Quaternion.Euler(0f, 0f, Rnd(rng, 0f, 90f));
            if (s > 0.05f && rng.NextDouble() < 0.6)
            {
                float len = Rnd(rng, 0.15f, 0.8f);
                Cube(g, "Blood", new Vector3(dx, dy - s / 2f - len / 2f, 0f), new Vector3(0.012f, len, 0.008f), mat, false);
            }
        }
    }

    // Tally marks scratched into the wall: four strokes and a slash, in groups of five
    static void Tally(Transform t, char wall, float along, float y, int groups, System.Random rng, Material mat)
    {
        for (int gi = 0; gi < groups; gi++)
        {
            Transform g = WallGroup(t, wall, along + (gi % 4) * 0.3f, y - (gi / 4) * 0.3f, "Scratches");
            for (int k = 0; k < 4; k++)
            {
                GameObject s = Cube(g, "Scratch", new Vector3(-0.09f + k * 0.06f, 0f, 0f), new Vector3(0.01f, 0.2f, 0.008f), mat, false);
                s.transform.localRotation = Quaternion.Euler(0f, 0f, Rnd(rng, -4f, 4f));
            }
            GameObject slash = Cube(g, "Scratch", Vector3.zero, new Vector3(0.01f, 0.3f, 0.008f), mat, false);
            slash.transform.localRotation = Quaternion.Euler(0f, 0f, 65f);
        }
    }

    static void Doll(Transform t, Vector3 pos, float yaw, Material dress, Material skin, Material black, Material blood)
    {
        GameObject g = new GameObject("Doll");
        g.transform.SetParent(t, false);
        g.transform.localPosition = pos;
        g.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Transform d = g.transform;
        Cube(d, "DollSkirt", new Vector3(0f, 0.09f, 0f), new Vector3(0.34f, 0.18f, 0.28f), dress, false);
        Cube(d, "DollBody", new Vector3(0f, 0.27f, 0f), new Vector3(0.2f, 0.2f, 0.12f), dress, false);
        Prim(PrimitiveType.Sphere, d, "DollHead", new Vector3(0f, 0.47f, 0f), new Vector3(0.2f, 0.22f, 0.2f), skin, false);
        Prim(PrimitiveType.Sphere, d, "DollHair", new Vector3(0f, 0.52f, -0.025f), new Vector3(0.22f, 0.17f, 0.22f), black, false);
        Prim(PrimitiveType.Sphere, d, "DollEye", new Vector3(-0.05f, 0.48f, 0.09f), new Vector3(0.05f, 0.055f, 0.03f), black, false);
        Prim(PrimitiveType.Sphere, d, "DollEye", new Vector3(0.05f, 0.48f, 0.09f), new Vector3(0.05f, 0.055f, 0.03f), black, false);
        Cube(d, "Blood", new Vector3(-0.05f, 0.42f, 0.098f), new Vector3(0.008f, 0.08f, 0.006f), blood, false);   // tears
        Cube(d, "Blood", new Vector3(0.05f, 0.42f, 0.098f), new Vector3(0.008f, 0.08f, 0.006f), blood, false);
        Cube(d, "Blood", new Vector3(0f, 0.405f, 0.098f), new Vector3(0.08f, 0.012f, 0.006f), blood, false);      // mouth
        Cube(d, "DollArm", new Vector3(-0.13f, 0.28f, 0.1f), new Vector3(0.045f, 0.045f, 0.18f), skin, false);     // reaching out
        Cube(d, "DollArm", new Vector3(0.13f, 0.28f, 0.1f), new Vector3(0.045f, 0.045f, 0.18f), skin, false);
        Cube(d, "DollLeg", new Vector3(-0.06f, 0.04f, 0.2f), new Vector3(0.07f, 0.07f, 0.2f), skin, false);
        Cube(d, "DollLeg", new Vector3(0.06f, 0.04f, 0.2f), new Vector3(0.07f, 0.07f, 0.2f), skin, false);
    }

    static void Skull(Transform t, Vector3 pos, float yaw, Material bone, Material black)
    {
        GameObject g = new GameObject("Skull");
        g.transform.SetParent(t, false);
        g.transform.localPosition = pos;
        g.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Transform s = g.transform;
        Prim(PrimitiveType.Sphere, s, "SkullHead", Vector3.zero, new Vector3(0.17f, 0.19f, 0.18f), bone, false);
        Cube(s, "SkullJaw", new Vector3(0f, -0.105f, 0.02f), new Vector3(0.1f, 0.05f, 0.1f), bone, false);
        Prim(PrimitiveType.Sphere, s, "SkullEye", new Vector3(-0.04f, 0.02f, 0.07f), new Vector3(0.045f, 0.05f, 0.04f), black, false);
        Prim(PrimitiveType.Sphere, s, "SkullEye", new Vector3(0.04f, 0.02f, 0.07f), new Vector3(0.045f, 0.05f, 0.04f), black, false);
        Cube(s, "SkullNose", new Vector3(0f, -0.03f, 0.085f), new Vector3(0.02f, 0.035f, 0.02f), black, false);
    }

    static void Chair(Transform t, Vector3 pos, float yaw, Material mat)
    {
        GameObject g = new GameObject("Chair");
        g.transform.SetParent(t, false);
        g.transform.localPosition = pos;
        g.transform.localRotation = Quaternion.Euler(0f, yaw, 80f);              // lying on its side
        Transform c = g.transform;
        Cube(c, "Plank_Chair", Vector3.zero, new Vector3(0.4f, 0.04f, 0.4f), mat, false);
        Cube(c, "Plank_Chair", new Vector3(0f, 0.25f, -0.18f), new Vector3(0.4f, 0.5f, 0.04f), mat, false);
        for (int i = 0; i < 4; i++)
            Cube(c, "Plank_Chair", new Vector3(i % 2 == 0 ? -0.17f : 0.17f, -0.22f, i < 2 ? -0.17f : 0.17f), new Vector3(0.04f, 0.4f, 0.04f), mat, false);
    }

    // ---- helpers ----

    static bool Blocked(float x, float z, float margin)
    {
        foreach (Vector4 r in Clear)
            if (x > r.x - margin && x < r.y + margin && z > r.z - margin && z < r.w + margin) return true;
        return false;
    }

    static float Rnd(System.Random r, float a, float b)
    {
        return a + (float)r.NextDouble() * (b - a);
    }

    // A metal shelving unit (1.4 wide along z) against the west wall, with boxes on every board
    static void Shelf(Transform t, float zc, Material metal, Material[] card, System.Random rng)
    {
        float xc = -12.6f;
        Cube(t, "ShelfPost", new Vector3(xc, 1.15f, zc - 0.68f), new Vector3(0.5f, 2.3f, 0.04f), metal, true);
        Cube(t, "ShelfPost", new Vector3(xc, 1.15f, zc + 0.68f), new Vector3(0.5f, 2.3f, 0.04f), metal, true);
        for (int b = 0; b < 4; b++)
        {
            float y = 0.15f + b * 0.7f;
            Cube(t, "ShelfBoard", new Vector3(xc, y, zc), new Vector3(0.5f, 0.04f, 1.4f), metal, true);
            int n = rng.Next(2, 4);
            for (int k = 0; k < n; k++)
            {
                float h = Rnd(rng, 0.15f, 0.4f), w = Rnd(rng, 0.2f, 0.4f), dp = Rnd(rng, 0.25f, 0.4f);
                Cube(t, "Box", new Vector3(xc + Rnd(rng, -0.03f, 0.03f), y + 0.02f + h / 2f, zc + Rnd(rng, -0.5f, 0.5f)),
                     new Vector3(dp, h, w), card[rng.Next(card.Length)], false);
            }
        }
    }

    // A quarter-web lying in a wall plane: spokes fan out between directions A and B from the centre c
    static void Web(Transform t, Vector3 c, Vector3 A, Vector3 B, float radius, Material mat)
    {
        const int spokes = 5;
        Vector3[] dir = new Vector3[spokes];
        for (int i = 0; i < spokes; i++)
        {
            float ang = i / (spokes - 1f) * 90f * Mathf.Deg2Rad;
            dir[i] = A * Mathf.Cos(ang) + B * Mathf.Sin(ang);
            Strand(t, c, c + dir[i] * radius, mat);
        }
        for (int ring = 1; ring <= 3; ring++)
        {
            float r = radius * ring / 3f;
            for (int i = 0; i < spokes - 1; i++)
                Strand(t, c + dir[i] * r, c + dir[i + 1] * r, mat);
        }
    }

    static void Strand(Transform t, Vector3 a, Vector3 b, Material mat)
    {
        Vector3 v = b - a;
        GameObject g = Cube(t, "Strand", (a + b) / 2f, new Vector3(0.006f, 0.006f, v.magnitude), mat, false);
        g.transform.localRotation = Quaternion.LookRotation(v);
    }

    static Material Tint(Material source, float r, float g, float b)
    {
        Material m = new Material(source);
        m.color = new Color(r, g, b);
        return m;
    }

    static GameObject Cube(Transform parent, string name, Vector3 pos, Vector3 size, Material mat, bool collider)
    {
        return Prim(PrimitiveType.Cube, parent, name, pos, size, mat, collider);
    }

    static GameObject Cyl(Transform parent, string name, Vector3 pos, Vector3 size, Material mat, bool collider)
    {
        return Prim(PrimitiveType.Cylinder, parent, name, pos, size, mat, collider);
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
