using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

// Put this on the EscapeHouse object, then use the three-dot menu on this component:
//   Build Doors  - builds the 7 numbered doors and puts Key 1 on the hall table
//   Remove Doors - deletes the doors
//   Create Key   - makes the key whose number is typed in "Key Number To Create"
//   Build Room 1 Puzzle  - the whole living-room puzzle (padlock box with Key 2, notes, clock, shelf, cabinet)
//   Remove Room 1 Puzzle - deletes them
// Everything it builds stays in the scene, so you can move it by hand.
public class DoorBuilder : MonoBehaviour
{
    const float Width = 1.6f;
    const float Height = 2.4f;
    const float Thickness = 0.12f;

    public Vector3 key1Position = new Vector3(0f, 0.79f, -6f);   // on the hall table (house coordinates)
    public int keyNumberToCreate = 2;
    public Vector3 room1BoxPosition = new Vector3(-8f, 0.75f, -7.95f);   // top of the living room side table

    // If you forget to click "Build Doors", the doors are built when you press Play.
    void Start()
    {
        if (!HasDoors()) BuildDoors();
    }

    bool HasDoors()
    {
        foreach (Transform child in transform)
            if (child.name.StartsWith("Hinge_")) return true;
        return false;
    }

    [ContextMenu("Build Doors")]
    public void BuildDoors()
    {
        RemoveDoors();
        RemoveChild("Key_1");

        // name, doorway centre (house coordinates), runs along X?, open angle, door number (0 = exit)
        Make("Front", new Vector3(0, 0, -12), true, -90f, 0);

        Make("Left1", new Vector3(-3, 0, -8), false, -90f, 1);
        Make("Right1", new Vector3(3, 0, -8), false, 90f, 2);
        Make("Left2", new Vector3(-3, 0, 0), false, -90f, 3);
        Make("Right2", new Vector3(3, 0, 0), false, 90f, 4);
        Make("Left3", new Vector3(-3, 0, 8), false, -90f, 5);
        Make("Right3", new Vector3(3, 0, 8), false, 90f, 6);

        GameObject key = PickupItem.MakeKey(1, transform, key1Position);
        RegisterUndo(key);
    }

    [ContextMenu("Remove Doors")]
    public void RemoveDoors()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);
            if (child.name.StartsWith("Hinge_")) Kill(child.gameObject);
        }
    }

    [ContextMenu("Create Key")]
    public void CreateKey()
    {
        RemoveChild("Key_" + keyNumberToCreate);
        // Appears in the hall at eye height. Move it where you want it.
        GameObject key = PickupItem.MakeKey(keyNumberToCreate, transform, new Vector3(0f, 1.2f, -3f));
        RegisterUndo(key);
    }

    [ContextMenu("Build Room 1 Puzzle")]
    public void BuildRoom1Puzzle()
    {
        RemoveRoom1Puzzle();
        RegisterUndo(Room1Builder.Build(transform, room1BoxPosition));
    }

    [ContextMenu("Remove Room 1 Puzzle")]
    public void RemoveRoom1Puzzle()
    {
        RemoveChild(Room1Builder.RootName);

        // Objects from the first version of the puzzle
        RemoveChild("Padlock Box");
        RemoveChild("Note_1");
        RemoveChild("Note_2");
        RemoveChild("Note_3");
    }

    void RemoveChild(string childName)
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);
            if (child.name == childName) Kill(child.gameObject);
        }
    }

    void Kill(GameObject g)
    {
#if UNITY_EDITOR
        if (!Application.isPlaying) { Undo.DestroyObjectImmediate(g); return; }
#endif
        Destroy(g);
    }

    void RegisterUndo(GameObject g)
    {
#if UNITY_EDITOR
        if (!Application.isPlaying) Undo.RegisterCreatedObjectUndo(g, "Escape House");
#endif
    }

    void Make(string doorName, Vector3 centre, bool alongX, float openAngle, int number)
    {
        Vector3 widthAxis = alongX ? Vector3.right : Vector3.forward;

        // The hinge sits at one edge of the doorway
        Transform hinge = new GameObject("Hinge_" + doorName).transform;
        hinge.SetParent(transform, false);
        hinge.localPosition = centre - widthAxis * (Width / 2f);

        // The door panel hangs from the hinge
        GameObject panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
        panel.name = "DoorPanel_" + doorName;
        panel.transform.SetParent(hinge, false);
        panel.transform.localPosition = widthAxis * (Width / 2f) + Vector3.up * (Height / 2f);
        panel.transform.localScale = alongX
            ? new Vector3(Width, Height, Thickness)
            : new Vector3(Thickness, Height, Width);

        Renderer r = panel.GetComponent<Renderer>();
        Material m = new Material(r.sharedMaterial);
        m.color = new Color(0.36f, 0.2f, 0.09f);
        r.sharedMaterial = m;

        HingedDoor door = panel.AddComponent<HingedDoor>();
        door.hinge = hinge;
        door.openAngle = openAngle;
        door.doorNumber = number;
        door.isExit = number == 0;

        // The number, on both sides of the door (children of the hinge so they swing with it).
        // Built from solid cubes so walls hide it properly.
        Material labelMat = new Material(m);
        labelMat.color = new Color(1f, 0.85f, 0.35f);
        string label = number == 0 ? "EXIT" : number.ToString();
        float off = Thickness / 2f + 0.008f;
        if (alongX)
        {
            BlockText.Create(hinge, label, new Vector3(Width / 2f, 1.8f, -off), 0f, 0.3f, labelMat);
            BlockText.Create(hinge, label, new Vector3(Width / 2f, 1.8f, off), 180f, 0.3f, labelMat);
        }
        else
        {
            BlockText.Create(hinge, label, new Vector3(-off, 1.8f, Width / 2f), 90f, 0.3f, labelMat);
            BlockText.Create(hinge, label, new Vector3(off, 1.8f, Width / 2f), -90f, 0.3f, labelMat);
        }

        RegisterUndo(hinge.gameObject);
    }
}