using System.Collections;
using UnityEngine;

// A box with a 3-digit padlock. Press E on it, set the digits with + and -, then click "Try code".
// When the code is right the padlock disappears, the lid opens and the key inside can be picked up.
public class PadlockBox : MonoBehaviour, IEscapeUsable
{
    public string code = "527";
    public Transform lidHinge;
    public GameObject padlock;      // hidden when solved
    public GameObject reward;       // switched on when solved (the key)
    public float lidOpenAngle = 105f;

    bool solved;
    bool uiOpen;
    int[] digits;
    string status = "";
    GUIStyle titleStyle, digitStyle, statusStyle, buttonStyle;

    public void Use()
    {
        if (solved)
        {
            EscapeGame.Instance.Say("The box is already open.");
            return;
        }
        digits = new int[code.Length];
        status = "";
        uiOpen = true;
        EscapeGame.Freeze(true);
    }

    void CloseUI()
    {
        uiOpen = false;
        EscapeGame.Freeze(false);
    }

    void TryCode()
    {
        string entered = "";
        foreach (int d in digits) entered += d;

        if (entered != code)
        {
            status = "Wrong code.";
            return;
        }

        solved = true;
        CloseUI();
        if (padlock != null) padlock.SetActive(false);
        if (reward != null) reward.SetActive(true);
        EscapeGame.Instance.Say("Click! The box opens. There is a key inside.");
        StartCoroutine(OpenLid());
    }

    IEnumerator OpenLid()
    {
        Quaternion start = lidHinge.localRotation;
        Quaternion end = start * Quaternion.Euler(0f, 0f, lidOpenAngle);
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / 0.8f;
            lidHinge.localRotation = Quaternion.Slerp(start, end, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }
        lidHinge.localRotation = end;
    }

    void OnGUI()
    {
        if (!uiOpen) return;

        if (titleStyle == null)
        {
            titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 30, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            digitStyle = new GUIStyle(GUI.skin.label) { fontSize = 56, alignment = TextAnchor.MiddleCenter };
            statusStyle = new GUIStyle(GUI.skin.label) { fontSize = 24, alignment = TextAnchor.MiddleCenter };
            buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 30 };
        }

        float s = Screen.height / 720f;
        GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1f));
        float w = Screen.width / s;
        float h = 720f;

        int n = digits.Length;
        float panelW = Mathf.Max(440f, n * 110f + 100f);
        Rect panel = new Rect((w - panelW) / 2f, (h - 420f) / 2f, panelW, 420f);
        GUI.Box(panel, "");
        GUI.Box(panel, "");

        titleStyle.normal.textColor = Color.white;
        digitStyle.normal.textColor = Color.white;
        statusStyle.normal.textColor = new Color(1f, 0.5f, 0.45f);

        GUI.Label(new Rect(panel.x, panel.y + 12f, panelW, 44f), "Padlock", titleStyle);

        for (int i = 0; i < n; i++)
        {
            float x = panel.x + (panelW - n * 110f) / 2f + i * 110f + 10f;
            if (GUI.Button(new Rect(x, panel.y + 70f, 90f, 60f), "+", buttonStyle))
                digits[i] = (digits[i] + 1) % 10;
            GUI.Label(new Rect(x, panel.y + 135f, 90f, 80f), digits[i].ToString(), digitStyle);
            if (GUI.Button(new Rect(x, panel.y + 220f, 90f, 60f), "-", buttonStyle))
                digits[i] = (digits[i] + 9) % 10;
        }

        GUI.Label(new Rect(panel.x, panel.y + 290f, panelW, 36f), status, statusStyle);

        if (GUI.Button(new Rect(panel.x + 30f, panel.yMax - 80f, 170f, 55f), "Try code", buttonStyle))
            TryCode();
        if (GUI.Button(new Rect(panel.xMax - 200f, panel.yMax - 80f, 170f, 55f), "Close", buttonStyle))
            CloseUI();

        if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Escape)
            CloseUI();
    }

    // Builds the whole box out of cubes. position = the point on the table top where the box sits.
    public static GameObject Build(Transform parent, Vector3 position, string code, int keyNumber)
    {
        GameObject root = new GameObject("Padlock Box");
        root.transform.SetParent(parent, false);
        root.transform.localPosition = position;

        // Take the project's default material and tint copies of it
        GameObject probe = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Material source = probe.GetComponent<Renderer>().sharedMaterial;
        if (Application.isPlaying) Destroy(probe); else DestroyImmediate(probe);

        Material wood = Tint(source, new Color(0.45f, 0.28f, 0.14f));
        Material lidWood = Tint(source, new Color(0.52f, 0.33f, 0.17f));
        Material metal = Tint(source, new Color(0.62f, 0.64f, 0.68f));
        Material dark = Tint(source, new Color(0.08f, 0.08f, 0.08f));

        // Open-topped box: floor and four walls (0.5 wide, 0.34 deep, 0.22 tall)
        Part(root.transform, "Floor", new Vector3(0f, 0.015f, 0f), new Vector3(0.5f, 0.03f, 0.34f), wood);
        Part(root.transform, "WallBack", new Vector3(0f, 0.11f, 0.155f), new Vector3(0.5f, 0.22f, 0.03f), wood);
        Part(root.transform, "WallFront", new Vector3(0f, 0.11f, -0.155f), new Vector3(0.5f, 0.22f, 0.03f), wood);
        Part(root.transform, "WallLeft", new Vector3(-0.235f, 0.11f, 0f), new Vector3(0.03f, 0.22f, 0.28f), wood);
        Part(root.transform, "WallRight", new Vector3(0.235f, 0.11f, 0f), new Vector3(0.03f, 0.22f, 0.28f), wood);

        // Lid, hinged along its far (-x) edge
        Transform hinge = new GameObject("LidHinge").transform;
        hinge.SetParent(root.transform, false);
        hinge.localPosition = new Vector3(-0.25f, 0.22f, 0f);
        Part(hinge, "Lid", new Vector3(0.25f, 0.015f, 0f), new Vector3(0.5f, 0.03f, 0.34f), lidWood);

        // Padlock on the +x side (the side you walk up to from the hall)
        GameObject padlock = new GameObject("Padlock");
        padlock.transform.SetParent(root.transform, false);
        Part(padlock.transform, "PadlockBody", new Vector3(0.28f, 0.17f, 0f), new Vector3(0.05f, 0.10f, 0.12f), metal);
        Part(padlock.transform, "Wheel1", new Vector3(0.31f, 0.17f, -0.035f), new Vector3(0.015f, 0.04f, 0.03f), dark);
        Part(padlock.transform, "Wheel2", new Vector3(0.31f, 0.17f, 0f), new Vector3(0.015f, 0.04f, 0.03f), dark);
        Part(padlock.transform, "Wheel3", new Vector3(0.31f, 0.17f, 0.035f), new Vector3(0.015f, 0.04f, 0.03f), dark);
        Part(padlock.transform, "ShackleLeft", new Vector3(0.28f, 0.245f, -0.04f), new Vector3(0.02f, 0.06f, 0.02f), metal);
        Part(padlock.transform, "ShackleRight", new Vector3(0.28f, 0.245f, 0.04f), new Vector3(0.02f, 0.06f, 0.02f), metal);
        Part(padlock.transform, "ShackleTop", new Vector3(0.28f, 0.28f, 0f), new Vector3(0.02f, 0.02f, 0.10f), metal);

        // The key inside, hidden until the box is opened
        GameObject key = PickupItem.MakeKey(keyNumber, root.transform, new Vector3(0f, 0.06f, 0f));
        key.SetActive(false);

        PadlockBox box = root.AddComponent<PadlockBox>();
        box.code = code;
        box.lidHinge = hinge;
        box.padlock = padlock;
        box.reward = key;
        return root;
    }

    static Material Tint(Material source, Color c)
    {
        Material m = new Material(source);
        m.color = c;
        return m;
    }

    static void Part(Transform parent, string partName, Vector3 pos, Vector3 size, Material mat)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = partName;
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localScale = size;
        g.GetComponent<Renderer>().sharedMaterial = mat;
    }
}
