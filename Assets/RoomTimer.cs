using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// A countdown for every room (1-6). When a room's timer reaches zero:
//   - every sound is muted and every light goes off for about 2 seconds,
//   - then a random jumpscare plays (see Jumpscare.cs),
//   - while the screen is black, that room's puzzle is rebuilt from a snapshot taken when Play started,
//   - the items that belong to that room are removed from your inventory,
//   - you are moved back into the hall in front of that room's door.
// Other rooms, doors and unlocked doors are not touched.
// A room's timer stops for good once you pick up its reward (Key 2..6, Master Key).
// The timer only runs while you are inside the room. Set tickWhileOutside to keep it running after you leave.
// Creates itself when Play starts; nothing to add by hand (optional: add it to EscapeHouse to edit the times).
public class RoomTimer : MonoBehaviour
{
    public float[] seconds = { 180f, 180f, 180f, 180f, 180f, 300f };   // Room 1..6
    public float blackoutSeconds = 2f;                                  // silence and darkness before the jumpscare
    public bool tickWhileOutside = false;

    static readonly string[] Rewards = { "Key 2", "Key 3", "Key 4", "Key 5", "Key 6", "Master Key" };

    // xMin, zMin, xMax, zMax of each room (house coordinates)
    static readonly Vector4[] Rects =
    {
        new Vector4(-13f, -12f, -3f, -4f), new Vector4(3f, -12f, 13f, -4f),
        new Vector4(-13f,  -4f, -3f,  4f), new Vector4(3f,  -4f, 13f,  4f),
        new Vector4(-13f,   4f, -3f, 12f), new Vector4(3f,   4f, 13f, 12f)
    };

    class Room
    {
        public Transform live, parent;
        public GameObject template;
        public string rootName;
        public readonly List<string> items = new List<string>();
        public float left;
        public bool started, solved, warned;
    }

    Room[] rooms;
    Transform player;
    GameObject holder;
    int here = -1;
    bool busy;
    GUIStyle style;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (FindAnyObjectByType<RoomTimer>() == null)
            new GameObject("RoomTimer").AddComponent<RoomTimer>();
    }

    // Wait two frames so the room builders have finished, then take the snapshots.
    IEnumerator Start()
    {
        yield return null;
        yield return null;

        holder = new GameObject("RoomTimer Templates");
        holder.SetActive(false);                        // clones inside it never run
        holder.transform.SetParent(transform, false);

        Transform house = FindHouse();
        rooms = new Room[Rects.Length];
        for (int i = 0; i < rooms.Length; i++)
        {
            Room r = new Room();
            rooms[i] = r;
            Transform root = FindRoot(house, i + 1);
            if (root == null)
            {
                Debug.LogWarning("RoomTimer: no puzzle object found for room " + (i + 1) + ", so it gets no timer.");
                continue;
            }
            r.live = root;
            r.parent = root.parent;
            r.rootName = root.name;
            r.template = Instantiate(root.gameObject, holder.transform, false);
            r.template.name = root.name;
            foreach (PickupItem p in r.template.GetComponentsInChildren<PickupItem>(true))
                if (!r.items.Contains(p.itemName)) r.items.Add(p.itemName);
            r.left = SecondsFor(i);
        }
    }

    float SecondsFor(int i) { return i < seconds.Length ? seconds[i] : 300f; }

    static Transform FindHouse()
    {
        DoorBuilder db = FindAnyObjectByType<DoorBuilder>();
        if (db != null) return db.transform;
        GameObject go = GameObject.Find("EscapeHouse");
        return go != null ? go.transform : null;
    }

    static Transform FindRoot(Transform house, int n)
    {
        if (house != null)
        {
            foreach (Transform c in house)
            {
                string s = c.name;
                int len = s.StartsWith("Room " + n) ? 6 : (s.StartsWith("Room" + n) ? 5 : 0);
                if (len == 0) continue;
                if (s.Length > len && char.IsDigit(s[len])) continue;
                return c;
            }
        }
        GameObject g = GameObject.Find("Room" + n + " Puzzle");
        return g != null ? g.transform : null;
    }

    int RoomAtPlayer()
    {
        if (player == null)
        {
            EscapePlayer p = FindAnyObjectByType<EscapePlayer>();
            if (p == null) return -1;
            player = p.transform;
        }
        Vector3 pos = player.position;
        for (int i = 0; i < Rects.Length; i++)
        {
            Vector4 r = Rects[i];
            if (pos.x > r.x + 0.2f && pos.x < r.z - 0.2f && pos.z > r.y + 0.2f && pos.z < r.w - 0.2f) return i;
        }
        return -1;
    }

    void Update()
    {
        if (rooms == null || busy) return;
        EscapeGame game = EscapeGame.Instance;
        here = RoomAtPlayer();

        for (int i = 0; i < rooms.Length; i++)
        {
            Room r = rooms[i];
            if (r.template == null) continue;

            if (!r.solved && game.Has(Rewards[i])) r.solved = true;
            if (r.solved) continue;

            if (i == here) r.started = true;
            bool tick = i == here || (tickWhileOutside && r.started);
            if (!tick || EscapeGame.ModalOpen) continue;       // paused while reading a note or the padlock

            r.left -= Time.deltaTime;
            if (!r.warned && SecondsFor(i) > 90f && r.left <= 60f)
            {
                r.warned = true;
                game.Say("Room " + (i + 1) + ": one minute left!");
            }
            if (r.left <= 0f)
            {
                StartCoroutine(TimeUp(i, i == here));
                break;
            }
        }
    }

    // Time is up: silence + darkness, then the jumpscare, then (hidden by the black screen) the reset.
    IEnumerator TimeUp(int i, bool playerInside)
    {
        busy = true;
        EscapePlayer ep = FindAnyObjectByType<EscapePlayer>();
        bool hadControl = ep != null && ep.enabled;
        if (ep != null) ep.enabled = false;                   // no moving during the scare

        float oldVolume = AudioListener.volume;
        AudioListener.volume = 0f;                            // mute every sound in the game

        List<Light> lights = new List<Light>();
        foreach (Light l in FindObjectsByType<Light>())
            if (l.enabled) lights.Add(l);
        System.Action keepDark = () =>
        {
            foreach (Light l in lights) if (l != null) l.enabled = false;
        };

        for (float t = 0f; t < blackoutSeconds; t += Time.deltaTime)
        {
            keepDark();
            yield return null;
        }

        AudioListener.volume = oldVolume;                     // sound is back for the scare itself
        yield return Jumpscare.Instance.Run(keepDark);        // returns when the screen is black

        ResetRoom(i, playerInside);
        foreach (Light l in lights) if (l != null) l.enabled = true;
        yield return Jumpscare.Instance.FadeIn();

        if (ep != null && hadControl) ep.enabled = true;
        busy = false;
    }

    void ResetRoom(int i, bool playerInside)
    {
        Room r = rooms[i];
        EscapeGame game = EscapeGame.Instance;

        if (r.live != null)
        {
            r.live.gameObject.SetActive(false);
            Destroy(r.live.gameObject);
        }
        foreach (string item in r.items) game.Remove(item);

        GameObject fresh = Instantiate(r.template, r.parent, false);
        fresh.name = r.rootName;
        r.live = fresh.transform;

        r.left = SecondsFor(i);
        r.started = false;
        r.warned = false;

        if (playerInside) MovePlayerOut(i);
        game.Say("Time's up! Room " + (i + 1) + " has reset.");
    }

    // Rooms 1, 3, 5 are on the left of the hall (index 0, 2, 4); the doors are at z = -8, 0, 8.
    void MovePlayerOut(int i)
    {
        float side = i % 2 == 0 ? -1f : 1f;
        float z = i < 2 ? -8f : (i < 4 ? 0f : 8f);
        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        player.position = new Vector3(side * 1.4f, player.position.y, z);
        player.rotation = Quaternion.Euler(0f, side * 90f, 0f);
        if (cc != null) cc.enabled = true;
    }

    void OnGUI()
    {
        if (rooms == null || here < 0 || busy) return;
        Room r = rooms[here];
        if (r.template == null || r.solved) return;

        if (style == null)
            style = new GUIStyle(GUI.skin.label) { fontSize = 34, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };

        float s = Screen.height / 720f;
        GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1f));
        float w = Screen.width / s;

        int t = Mathf.CeilToInt(Mathf.Max(0f, r.left));
        string text = "ROOM " + (here + 1) + "   " + (t / 60) + ":" + (t % 60).ToString("00");
        Rect rect = new Rect(0f, 10f, w, 50f);

        style.normal.textColor = Color.black;
        GUI.Label(new Rect(rect.x + 2f, rect.y + 2f, rect.width, rect.height), text, style);
        style.normal.textColor = r.left < 30f ? new Color(1f, 0.25f, 0.2f) : Color.white;
        GUI.Label(rect, text, style);
    }
}
