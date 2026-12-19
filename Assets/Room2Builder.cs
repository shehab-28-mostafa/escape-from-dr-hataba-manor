using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

// Room 2 (Dining Room) puzzle: breaker box + magnetically locked key case.
// Put this on EscapeHouse (next to DoorBuilder), then use its three-dot menu:
//   Build Room 2 Puzzle / Remove Room 2 Puzzle
//
// Solution: flip the breaker switches (left to right as you look at the box) to the pattern on the torn
// diagram. Default pattern: UP, UP, DOWN, UP. The magnetic lock releases and Key 3 can be picked up.
// Everything is created under one object "Room2 Puzzle". Nothing from Room 1 is touched.
public class Room2Builder : MonoBehaviour
{
    public const string RootName = "Room2 Puzzle";

    public Vector3 breakerPosition = new Vector3(10.5f, 1.2f, -11.875f);   // south wall, base of the box
    public Vector3 diagramPosition = new Vector3(7.5f, 1.6f, -11.875f);    // south wall, centre of the paper
    public Vector3 pedestalPosition = new Vector3(12.3f, 0.45f, -6f);      // east side, centre of the pedestal
    public int keyNumber = 3;
    public bool[] pattern = { true, true, false, true };                   // true = UP

    [ContextMenu("Build Room 2 Puzzle")]
    public void Build()
    {
        Remove();

        GameObject rootObj = new GameObject(RootName);
        rootObj.transform.SetParent(transform, false);
#if UNITY_EDITOR
        if (!Application.isPlaying) Undo.RegisterCreatedObjectUndo(rootObj, "Room 2 Puzzle");
#endif
        Transform root = rootObj.transform;

        GameObject probe = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Material src = probe.GetComponent<Renderer>().sharedMaterial;
        if (Application.isPlaying) Destroy(probe); else DestroyImmediate(probe);

        Material grey = Tint(src, 0.45f, 0.47f, 0.50f);
        Material dark = Tint(src, 0.07f, 0.07f, 0.08f);
        Material red = Tint(src, 0.85f, 0.12f, 0.10f);
        Material white = Tint(src, 0.95f, 0.95f, 0.92f);
        Material paper = Tint(src, 0.96f, 0.93f, 0.78f);
        Material wall = Tint(src, 0.85f, 0.80f, 0.69f);
        Material stone = Tint(src, 0.35f, 0.33f, 0.32f);
        Material track = Tint(src, 0.55f, 0.52f, 0.45f);

        // Room light (the model has no interior lights)
        GameObject lightObj = new GameObject("Room2 Light");
        lightObj.transform.SetParent(root, false);
        lightObj.transform.localPosition = new Vector3(8f, 2.8f, -8f);
        Light l = lightObj.AddComponent<Light>();
        l.type = LightType.Point;
        l.range = 14f;
        l.intensity = 2f;

        // ---------- Pedestal, cage and magnetic lock ----------
        Cube(root, "Pedestal", pedestalPosition, new Vector3(0.6f, 0.9f, 0.6f), stone, true);

        GameObject caseObj = new GameObject("MagLockCase");
        caseObj.transform.SetParent(root, false);
        caseObj.transform.localPosition = pedestalPosition + new Vector3(0f, 0.45f, 0f);   // top of pedestal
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

        // ---------- Breaker box on the south wall (viewer faces -z, so left = +x) ----------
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
        breaker.state = new bool[n];
        breaker.levers = levers;
        breaker.lockCase = lockCase;

        // ---------- Torn diagram next to it ----------
        float pz = diagramPosition.z + 0.005f;
        GameObject sheet = Cube(root, "TornDiagram", new Vector3(diagramPosition.x, diagramPosition.y, pz),
                                new Vector3(0.5f, 0.4f, 0.01f), paper, true);
        sheet.AddComponent<ReadableNote>().text =
            "A torn diagram of the breaker box.\n\nEach column is one switch, left to right as you face the box. " +
            "A marker at the top of a column means UP, at the bottom means DOWN.";
        for (int i = 0; i < n; i++)
        {
            float x = diagramPosition.x + ((n - 1) / 2f - i) * 0.1f;
            Cube(root, "DiagramTrack" + (i + 1), new Vector3(x, diagramPosition.y, pz + 0.007f), new Vector3(0.03f, 0.22f, 0.004f), track, false);
            Cube(root, "DiagramMark" + (i + 1), new Vector3(x, diagramPosition.y + (pattern[i] ? 0.07f : -0.07f), pz + 0.010f),
                 new Vector3(0.05f, 0.05f, 0.006f), dark, false);
        }
        // torn corners (wall-coloured bites)
        Quaternion r45 = Quaternion.Euler(0f, 0f, 45f);
        Cube(root, "Tear1", new Vector3(diagramPosition.x - 0.25f, diagramPosition.y + 0.2f, pz + 0.003f), new Vector3(0.12f, 0.12f, 0.014f), wall, false, r45);
        Cube(root, "Tear2", new Vector3(diagramPosition.x - 0.25f, diagramPosition.y + 0.1f, pz + 0.003f), new Vector3(0.06f, 0.06f, 0.014f), wall, false, r45);
        Cube(root, "Tear3", new Vector3(diagramPosition.x + 0.25f, diagramPosition.y - 0.2f, pz + 0.003f), new Vector3(0.12f, 0.12f, 0.014f), wall, false, r45);
    }

    [ContextMenu("Remove Room 2 Puzzle")]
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
