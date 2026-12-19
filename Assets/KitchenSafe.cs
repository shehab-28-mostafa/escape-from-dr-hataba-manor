using System.Collections;
using UnityEngine;

// The kitchen safe. Press E, set the digits with + and -, click "Try code".
// When the code is right the door swings open and Key 4 inside can be picked up.
public class KitchenSafe : MonoBehaviour, IEscapeUsable
{
    public string code = "6813";
    public Transform doorHinge;
    public GameObject reward;
    public float openAngle = -90f;

    bool solved;
    bool uiOpen;
    int[] digits;
    string status = "";
    GUIStyle titleStyle, digitStyle, statusStyle, buttonStyle;

    public void Use()
    {
        if (solved)
        {
            EscapeGame.Instance.Say("The safe is already open.");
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
        if (reward != null) reward.SetActive(true);
        EscapeGame.Instance.Say("Click! The safe opens. There is a key inside.");
        StartCoroutine(OpenDoor());
    }

    IEnumerator OpenDoor()
    {
        Quaternion start = doorHinge.localRotation;
        Quaternion end = start * Quaternion.Euler(0f, openAngle, 0f);
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / 0.9f;
            doorHinge.localRotation = Quaternion.Slerp(start, end, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }
        doorHinge.localRotation = end;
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

        GUI.Label(new Rect(panel.x, panel.y + 12f, panelW, 44f), "Safe", titleStyle);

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
}
