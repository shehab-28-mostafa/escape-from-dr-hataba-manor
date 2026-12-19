using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

// Room 3 (Kitchen, Door 3) puzzle: invisible wall digits that only show under the flashlight,
// a paper giving the reading order, and a safe holding Key 4.
// Put this on EscapeHouse, then use its three-dot menu: Build Room 3 Puzzle / Remove Room 3 Puzzle.
//
// Default solution (code 6813), reading order from the paper:
//   1st wall on your right as you enter the kitchen (north) = 6
//   2nd wall on your left as you enter (south)              = 8
//   3rd the wall the hall door is in (east)                 = 1
//   4th the wall straight ahead as you enter (west)         = 3
// Everything is created under one object "Room3 Puzzle". Nothing from earlier rooms is touched.
public class Room3Builder : MonoBehaviour
{
    public const string RootName = "Room3 Puzzle";

    public int northDigit = 6;
    public int southDigit = 8;
    public int eastDigit = 1;
    public int westDigit = 3;
    public int keyNumber = 4;
    public float digitHeight = 0.5f;
    public float digitY = 1.7f;
    public float roomLightIntensity = 0.6f;   // set to 0 for a pitch-dark kitchen

    [ContextMenu("Build Room 3 Puzzle")]
    public void Build()
    {
        Remove();

        GameObject rootObj = new GameObject(RootName);
        rootObj.transform.SetParent(transform, false);
#if UNITY_EDITOR
        if (!Application.isPlaying) Undo.RegisterCreatedObjectUndo(rootObj, "Room 3 Puzzle");
#endif
        Transform root = rootObj.transform;

        GameObject probe = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Material src = probe.GetComponent<Renderer>().sharedMaterial;
        if (Application.isPlaying) Destroy(probe); else DestroyImmediate(probe);

        Material uv = Tint(src, 0.45f, 0.95f, 1f);
        Material paper = Tint(src, 0.96f, 0.93f, 0.78f);
        Material wood = Tint(src, 0.50f, 0.34f, 0.18f);
        Material steel = Tint(src, 0.30f, 0.32f, 0.35f);
        Material dark = Tint(src, 0.07f, 0.07f, 0.08f);
        Material brass = Tint(src, 0.85f, 0.65f, 0.15f);

        // Dim light so the kitchen is not pure black (the model has no interior lights)
        if (roomLightIntensity > 0f)
        {
            GameObject lo = new GameObject("Room3 Light");
            lo.transform.SetParent(root, false);
            lo.transform.localPosition = new Vector3(-8f, 2.8f, 0f);
            Light l = lo.AddComponent<Light>();
            l.type = LightType.Point;
            l.range = 14f;
            l.intensity = roomLightIntensity;
        }

        // ---------- Hidden digits (inner wall faces: north z=3.875, south z=-3.875, west x=-12.875, east x=-3.125) ----------
        // Yaw makes each digit readable from inside the room. Offset 0.02 keeps it clear of the wall.
        Digit(root, "UV_North", northDigit, new Vector3(-6.5f, digitY, 3.855f), 0f, uv);
        Digit(root, "UV_South", southDigit, new Vector3(-8.0f, digitY, -3.855f), 180f, uv);
        Digit(root, "UV_East", eastDigit, new Vector3(-3.145f, digitY, 2.5f), 90f, uv);
        Digit(root, "UV_West", westDigit, new Vector3(-12.855f, digitY, 0f), -90f, uv);

        string code = "" + northDigit + southDigit + eastDigit + westDigit;

        // ---------- Side table with the paper (north wall, right of the entrance) ----------
        Cube(root, "SideTable", new Vector3(-5f, 0.375f, 3.4f), new Vector3(0.8f, 0.75f, 0.6f), wood, true);
        GameObject sheet = Cube(root, "Paper_Order", new Vector3(-5f, 0.755f, 3.4f), new Vector3(0.3f, 0.01f, 0.4f), paper, false,
                                Quaternion.Euler(0f, 12f, 0f));
        BoxCollider bc = sheet.AddComponent<BoxCollider>();
        bc.isTrigger = true;
        sheet.AddComponent<ReadableNote>().text =
            "Scrawled on a scrap of paper:\n\n" +
            "The safe code is four numbers. I wrote one on every wall in ink you can only see under a light.\n\n" +
            "Read them in this order:\n" +
            "1st  the wall on your right as you walk in\n" +
            "2nd  the wall on your left as you walk in\n" +
            "3rd  the wall the hall door is in\n" +
            "4th  the wall straight ahead as you walk in";

        // ---------- Safe on the east wall, south of the doorway ----------
        GameObject safeObj = new GameObject("Safe");
        safeObj.transform.SetParent(root, false);
        safeObj.transform.localPosition = new Vector3(-3.45f, 0f, -2.6f);
        Transform s = safeObj.transform;
        // 0.5 deep (x), 0.7 wide (z), 0.8 tall. Back against the east wall (+x), front faces the room (-x).
        Cube(s, "Back", new Vector3(0.235f, 0.4f, 0f), new Vector3(0.03f, 0.8f, 0.7f), steel, true);
        Cube(s, "Top", new Vector3(0f, 0.785f, 0f), new Vector3(0.5f, 0.03f, 0.7f), steel, true);
        Cube(s, "Bottom", new Vector3(0f, 0.015f, 0f), new Vector3(0.5f, 0.03f, 0.7f), steel, true);
        Cube(s, "SideA", new Vector3(0f, 0.4f, -0.335f), new Vector3(0.5f, 0.8f, 0.03f), steel, true);
        Cube(s, "SideB", new Vector3(0f, 0.4f, 0.335f), new Vector3(0.5f, 0.8f, 0.03f), steel, true);

        // Door hinged on its -z edge, swinging out into the room
        Transform hinge = new GameObject("SafeHinge").transform;
        hinge.SetParent(s, false);
        hinge.localPosition = new Vector3(-0.235f, 0f, -0.335f);
        Cube(hinge, "SafeDoor", new Vector3(0f, 0.4f, 0.335f), new Vector3(0.03f, 0.76f, 0.64f), steel, true);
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

    [ContextMenu("Remove Room 3 Puzzle")]
    public void Remove()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform ch = transform.GetChild(i);
            if (ch.name != RootName) continue;
#if UNITY_EDITOR
            if (!Application.isPlaying) { Undo.DestroyObjectImmediate(ch.gameObject); continue; }
#endif
            Destroy(ch.gameObject);
        }
    }

    static void Digit(Transform parent, string name, int value, Vector3 pos, float yaw, Material mat)
    {
        GameObject g = BlockText.Create(parent, value.ToString(), pos, yaw, 0.5f, mat);
        g.name = name;
        g.AddComponent<UVMark>();
    }

    static Material Tint(Material source, float r, float g, float b)
    {
        Material m = new Material(source);
        m.color = new Color(r, g, b);
        return m;
    }

    static GameObject Cube(Transform parent, string name, Vector3 pos, Vector3 size, Material mat, bool solid)
    {
        return Cube(parent, name, pos, size, mat, solid, Quaternion.identity);
    }

    static GameObject Cube(Transform parent, string name, Vector3 pos, Vector3 size, Material mat, bool solid, Quaternion rot)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = name;
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localRotation = rot;
        g.transform.localScale = size;
        g.GetComponent<Renderer>().sharedMaterial = mat;
        if (!solid)
        {
            Collider col = g.GetComponent<Collider>();
            if (Application.isPlaying) Destroy(col); else DestroyImmediate(col);
        }
        return g;
    }
}
