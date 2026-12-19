using System.Collections.Generic;
using UnityEngine;

// Keeps track of the items you carry, which doors are unlocked, and draws the on-screen text.
// You never need to add this to anything. It creates itself when the game starts.
public class EscapeGame : MonoBehaviour
{
    public const int RoomDoorCount = 6;

    static EscapeGame instance;
    public static EscapeGame Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindAnyObjectByType<EscapeGame>();
                if (instance == null)
                    instance = new GameObject("EscapeGame").AddComponent<EscapeGame>();
            }
            return instance;
        }
    }

    // True while a note or the padlock panel is on screen (movement is switched off)
    public static bool ModalOpen { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        ModalOpen = false;
        EscapeGame game = Instance;
        game.enabled = true;
    }

    // Stops the player moving and shows the mouse (on = true), or gives control back (on = false)
    public static void Freeze(bool on)
    {
        ModalOpen = on;
        EscapePlayer player = FindAnyObjectByType<EscapePlayer>();
        if (player != null) player.enabled = !on;
        Cursor.lockState = on ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = on;
    }

    readonly List<string> items = new List<string>();
    readonly HashSet<int> unlockedDoors = new HashSet<int>();
    string message = "";
    string noteText;
    float messageUntil;
    bool won;

    GUIStyle centerStyle, leftStyle, bigStyle, noteStyle, buttonStyle;

    public bool Has(string item) { return items.Contains(item); }
    public void Add(string item) { if (!items.Contains(item)) items.Add(item); }
    public void Remove(string item) { items.Remove(item); }

    public int UnlockedCount { get { return unlockedDoors.Count; } }
    public void MarkUnlocked(int doorNumber) { unlockedDoors.Add(doorNumber); }

    public void Say(string text)
    {
        message = text;
        messageUntil = Time.time + 3.5f;
    }

    public void Win() { won = true; }

    public void ShowNote(string text)
    {
        noteText = text;
        Freeze(true);
    }

    void CloseNote()
    {
        noteText = null;
        Freeze(false);
    }

    void OnGUI()
    {
        if (centerStyle == null)
        {
            centerStyle = new GUIStyle(GUI.skin.label) { fontSize = 24, alignment = TextAnchor.MiddleCenter };
            leftStyle = new GUIStyle(GUI.skin.label) { fontSize = 22, alignment = TextAnchor.UpperLeft };
            bigStyle = new GUIStyle(GUI.skin.label) { fontSize = 64, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            noteStyle = new GUIStyle(GUI.skin.label) { fontSize = 26, alignment = TextAnchor.MiddleCenter, wordWrap = true };
            buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 26 };
        }

        float s = Screen.height / 720f;
        GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1f));
        float w = Screen.width / s;
        float h = 720f;

        // Crosshair
        if (!ModalOpen)
            Shadow(new Rect(w / 2f - 20f, h / 2f - 20f, 40f, 40f), "+", centerStyle);

        // Message near the bottom
        if (Time.time < messageUntil)
            Shadow(new Rect(0f, h - 120f, w, 40f), message, centerStyle);

        // Inventory
        string inv = items.Count == 0 ? "Items: none" : "Items: " + string.Join(", ", items);
        Shadow(new Rect(16f, 12f, 900f, 40f),
               inv + "     Rooms unlocked: " + unlockedDoors.Count + "/" + RoomDoorCount, leftStyle);

        if (won)
            Shadow(new Rect(0f, h / 2f - 60f, w, 120f), "You escaped!", bigStyle);

        // Note reading panel
        if (noteText != null)
        {
            Rect panel = new Rect(w / 2f - 320f, h / 2f - 190f, 640f, 380f);
            GUI.Box(panel, "");
            GUI.Box(panel, "");
            noteStyle.normal.textColor = Color.white;
            GUI.Label(new Rect(panel.x + 30f, panel.y + 20f, panel.width - 60f, 250f), noteText, noteStyle);
            if (GUI.Button(new Rect(panel.center.x - 90f, panel.yMax - 80f, 180f, 55f), "Close", buttonStyle))
                CloseNote();
            if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Escape)
                CloseNote();
        }
    }

    void Shadow(Rect r, string text, GUIStyle style)
    {
        style.normal.textColor = Color.black;
        GUI.Label(new Rect(r.x + 2f, r.y + 2f, r.width, r.height), text, style);
        style.normal.textColor = Color.white;
        GUI.Label(r, text, style);
    }
}
