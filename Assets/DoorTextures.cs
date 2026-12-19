using System.Collections;
using UnityEngine;

// Textures for all the doors. Everything is painted in code (no image files needed).
// It runs by itself when you press Play, after DoorBuilder has made the doors. It finds every door by its
// HingedDoor component, so it does not depend on object names and does not change DoorBuilder.
//   - the 6 room doors: old panelled wood, three slightly different versions so they do not look copied
//   - the exit door (the one in the front wall): riveted steel with a hazard stripe at the bottom
//   - optional extras (tick boxes below): brass handles on both sides, and a wooden frame around every doorway
// The numbers on the doors are not touched. Doors are never given a collider by this script, so nothing changes for the player.
// It also works in the editor, without pressing Play: build the doors, then use the menu Tools > Escape House > Apply Door Textures.
// The pictures it paints are saved in Assets/Generated Textures (save the scene afterwards). To undo it, rebuild the doors.
public class DoorTextures : MonoBehaviour
{
    public bool addHandles = true;
    public bool addFrames = true;
    public float frameDepth = 0.31f;        // a bit more than the wall thickness (0.25)
    public float frameWidth = 0.10f;

    const string FramesName = "Door Frames";
    const string DoneMark = "_DoorTexturesDone";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (FindAnyObjectByType<DoorTextures>() == null)
            new GameObject("DoorTextures").AddComponent<DoorTextures>();
    }

    // One frame after Start, so DoorBuilder (which builds the doors in its Start) is finished.
    IEnumerator Start()
    {
        yield return null;
        Apply();
    }

    [ContextMenu("Apply Door Textures")]
    public void Apply()
    {
        DoApply();
        ProcTex.MarkDirty();
    }

    // Applies the textures in the editor (no Play needed). Same as the menu Tools > Escape House > Apply Door Textures.
    public static void ApplyInEditor()
    {
        GameObject g = new GameObject("tmp_DoorTextures") { hideFlags = HideFlags.HideAndDontSave };
        g.AddComponent<DoorTextures>().Apply();
        ProcTex.Kill(g);
    }
#if UNITY_EDITOR
    [UnityEditor.MenuItem("Tools/Escape House/Apply Door Textures")]
    static void MenuApply() { ApplyInEditor(); }
#endif

    void DoApply()
    {
        HingedDoor[] doors = FindObjectsByType<HingedDoor>();
        if (doors.Length == 0)
        {
            Debug.LogWarning("DoorTextures: no doors found, so there is nothing to texture.");
            return;
        }

        GameObject probe = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Material source = probe.GetComponent<Renderer>().sharedMaterial;
        ProcTex.Kill(probe);

        Texture2D[] wood = { ProcTex.Make(256, (u, v) => DoorWood(u, v, 3), "Door_wood1"), ProcTex.Make(256, (u, v) => DoorWood(u, v, 7), "Door_wood2"), ProcTex.Make(256, (u, v) => DoorWood(u, v, 12), "Door_wood3") };
        Texture2D steel = ProcTex.Make(256, SteelDoor, "Door_steel");
        Texture2D frameTex = ProcTex.Make(128, ProcTex.Wood, "Door_frame");
        Texture2D brassTex = ProcTex.Make(64, Brass, "Door_brass");

        Material brass = ProcTex.Mat(source, brassTex, new Color(0.85f, 0.66f, 0.28f), 1f, 1f, 0f, 0f, 0.4f);
        Material darkSteel = ProcTex.Mat(source, brassTex, new Color(0.35f, 0.36f, 0.38f), 1f, 1f, 0f, 0f, 0.3f);
        Material frameWood = ProcTex.Mat(source, frameTex, new Color(0.27f, 0.15f, 0.08f), 1f, 1f);
        Material frameSteel = ProcTex.Mat(source, steel, new Color(0.7f, 0.7f, 0.7f), 1f, 1f);

        Transform frames = null;
        bool wantFrames = addFrames && GameObject.Find(FramesName) == null;

        int n = 0;
        foreach (HingedDoor door in doors)
        {
            Renderer r = door.GetComponent<Renderer>();
            if (r == null) continue;

            Transform panel = door.transform;
            Transform hinge = door.hinge != null ? door.hinge : panel.parent;
            if (hinge == null) continue;
            if (hinge.Find(DoneMark) != null) continue;                           // this door was done before
            new GameObject(DoneMark).transform.SetParent(hinge, false);

            Vector3 s = panel.localScale;                                         // relative to the hinge
            bool alongX = s.x > s.z;
            float width = alongX ? s.x : s.z, thick = alongX ? s.z : s.x, height = s.y;
            Vector3 wAxis = alongX ? Vector3.right : Vector3.forward;
            Vector3 tAxis = alongX ? Vector3.forward : Vector3.right;
            float dirW = Vector3.Dot(panel.localPosition, wAxis) >= 0f ? 1f : -1f;      // from the hinge towards the free edge

            // the exit door is the one in the front wall (z = -12); the others are the numbered room doors
            bool exit = panel.position.z < -11f;

            if (exit) r.sharedMaterial = ProcTex.Mat(r.sharedMaterial, steel, new Color(0.9f, 0.9f, 0.9f), 1f, 1f, 0f, 0f, 0.25f);
            else
            {
                int variant = ProcTex.Mod(Mathf.RoundToInt(panel.position.x * 3f + panel.position.z * 7f), 3);
                r.sharedMaterial = ProcTex.Mat(r.sharedMaterial, wood[variant], r.sharedMaterial.color, 1f, 1f);
            }

            if (addHandles)
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    float off = thick / 2f + 0.012f;
                    Vector3 basePos = panel.localPosition + wAxis * (dirW * (width / 2f - 0.17f)) + Vector3.up * (1.0f - height / 2f);
                    Vector3 plateSize = alongX ? new Vector3(0.07f, 0.22f, 0.012f) : new Vector3(0.012f, 0.22f, 0.07f);
                    Part(hinge, PrimitiveType.Cube, "DoorPlate", basePos + tAxis * (side * off), plateSize, exit ? darkSteel : brass);
                    if (exit)
                    {
                        // a heavy vertical pull bar on two posts
                        Part(hinge, PrimitiveType.Cylinder, "DoorBar", basePos + tAxis * (side * (off + 0.05f)), new Vector3(0.035f, 0.26f, 0.035f), darkSteel);
                    }
                    else
                    {
                        Part(hinge, PrimitiveType.Sphere, "DoorKnob", basePos + tAxis * (side * (off + 0.035f)), new Vector3(0.075f, 0.075f, 0.075f), brass);
                    }
                }
            }

            if (wantFrames && hinge.parent != null)
            {
                if (frames == null)
                {
                    frames = new GameObject(FramesName).transform;
                    frames.SetParent(hinge.parent, false);                          // same space as the hinges
                }

                // doorway centre in the space of the hinge's parent (the doors are closed when the game starts)
                Vector3 centre = hinge.localPosition + hinge.localRotation * panel.localPosition;
                Vector3 wa = hinge.localRotation * wAxis, ta = hinge.localRotation * tAxis;
                Vector3 aw = new Vector3(Mathf.Abs(wa.x), 0f, Mathf.Abs(wa.z)), at = new Vector3(Mathf.Abs(ta.x), 0f, Mathf.Abs(ta.z));
                Material fm = exit ? frameSteel : frameWood;
                float fw = frameWidth, fd = frameDepth;

                // left and right of the opening, and over it
                for (int side = -1; side <= 1; side += 2)
                {
                    Vector3 p = centre + wa * (side * (width / 2f + fw / 2f));
                    Part(frames, PrimitiveType.Cube, "DoorFrame", new Vector3(p.x, (height + fw) / 2f, p.z),
                         aw * fw + at * fd + Vector3.up * (height + fw), fm);
                }
                Part(frames, PrimitiveType.Cube, "DoorFrame", new Vector3(centre.x, height + fw / 2f, centre.z),
                     aw * (width + 2f * fw) + at * fd + Vector3.up * fw, fm);
            }
            n++;
        }
        Debug.Log("DoorTextures: textured " + n + " doors.");
    }

    // small decoration pieces; never given a collider
    static GameObject Part(Transform parent, PrimitiveType type, string name, Vector3 pos, Vector3 size, Material mat)
    {
        GameObject g = GameObject.CreatePrimitive(type);
        ProcTex.Kill(g.GetComponent<Collider>());
        g.name = name;
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localScale = size;
        g.GetComponent<Renderer>().sharedMaterial = mat;
        return g;
    }

    // ---------------------------------------------------------------- painters
    // The door is 1.6 m wide (u) and 2.4 m high (v): the layout below is in metres.

    static readonly float[] Shade = { 0.85f, 0.70f, 1.20f, 0.55f };       // left, right, bottom, top bevel of a recessed panel

    static Color DoorWood(float u, float v, int seed)
    {
        float x = u * 1.6f, y = v * 2.4f;
        float grain = ProcTex.VNoise(u * 70f, v * 3f, 70, 3, seed);
        float fine = ProcTex.VNoise(u * 220f, v * 12f, 220, 12, seed + 1);
        float g = 0.62f + 0.28f * grain + 0.10f * fine;

        // two columns of three recessed panels
        float best = -10f;
        int side = 0;
        for (int c = 0; c < 2; c++)
            for (int r = 0; r < 3; r++)
            {
                float x0 = c == 0 ? 0.20f : 0.84f, x1 = x0 + 0.56f;
                float y0 = r == 0 ? 0.28f : (r == 1 ? 1.04f : 1.70f), y1 = r == 0 ? 0.92f : (r == 1 ? 1.58f : 2.22f);
                float eL = x - x0, eR = x1 - x, eB = y - y0, eT = y1 - y;
                float d = Mathf.Min(Mathf.Min(eL, eR), Mathf.Min(eB, eT));
                if (d > best)
                {
                    best = d;
                    float m = d;
                    side = m == eL ? 0 : (m == eR ? 1 : (m == eB ? 2 : 3));
                }
            }
        if (best > 0f)
            g *= Mathf.Lerp(0.88f, Shade[side], 1f - ProcTex.Smooth(0f, 0.045f, best));     // bevelled, recessed panel
        else if (best > -0.012f)
            g *= 0.4f;                                                                    // groove around each panel

        g *= Mathf.Lerp(0.5f, 1f, ProcTex.Smooth(0f, 0.7f, y));                           // scuffed and dirty near the floor
        g *= 1f - 0.4f * ProcTex.Smooth(0.58f, 0.74f, ProcTex.Fbm(u, v, 4, 3, seed + 5));  // old stains
        float scratch = 1f - ProcTex.Smooth(0f, 0.01f, Mathf.Abs(ProcTex.VNoise(u * 5f, v * 60f, 5, 60, seed + 6) - 0.5f));
        g *= 1f - 0.3f * scratch;
        g = Mathf.Lerp(g, 1.0f, 0.5f * ProcTex.Smooth(0.78f, 0.84f, ProcTex.Fbm(u, v, 5, 4, seed + 8)));   // flaked varnish shows pale wood
        return ProcTex.Grey(g, 1f, 0.97f, 0.92f);
    }

    // riveted steel door: plates, rust streaks, hazard stripe at the bottom
    static Color SteelDoor(float u, float v)
    {
        float x = u * 1.6f, y = v * 2.4f;
        float g = 0.46f + 0.16f * ProcTex.Fbm(u, v, 4, 3, 201);
        g *= 0.94f + 0.1f * ProcTex.VNoise(u * 120f, v * 8f, 120, 8, 202);                // brushed
        Color c = new Color(g * 0.9f, g * 0.98f, g * 0.95f);

        // plate seams: a vertical seam in the middle and horizontal seams every 0.6 m
        float seamV = Mathf.Abs(x - 0.8f), seamH = Mathf.Abs(Mathf.Repeat(y, 0.6f) - 0.3f);
        if (seamV < 0.006f || seamH > 0.294f) c *= 0.45f;

        // rivets along the edges and along the seams
        float step = 0.1f;
        float bestD = 1f;
        float cx = (Mathf.Floor(x / step) + 0.5f) * step, cy = (Mathf.Floor(y / step) + 0.5f) * step;
        float[] lineY = { 0.05f, 2.35f };
        foreach (float ly in lineY) bestD = Mathf.Min(bestD, Mathf.Sqrt((x - cx) * (x - cx) + (y - ly) * (y - ly)));
        float[] lineX = { 0.05f, 1.55f, 0.74f, 0.86f };
        foreach (float lx in lineX) bestD = Mathf.Min(bestD, Mathf.Sqrt((x - lx) * (x - lx) + (y - cy) * (y - cy)));
        if (bestD < 0.014f) c = Color.Lerp(c, new Color(0.7f, 0.72f, 0.72f), 0.8f);
        else if (bestD < 0.022f) c *= 0.55f;

        // rust streaks running down from the rivets and the seams
        float streak = ProcTex.VNoise(u * 60f, v * 2f, 60, 2, 203);
        float rust = ProcTex.Smooth(0.55f, 0.85f, streak) * (1f - 0.6f * v) + ProcTex.Smooth(0.66f, 0.8f, ProcTex.Fbm(u, v, 5, 4, 204));
        c = Color.Lerp(c, new Color(0.42f, 0.2f, 0.08f), Mathf.Clamp01(rust) * 0.7f);

        // hazard stripe, worn
        if (y < 0.22f && y > 0.1f)
        {
            bool yellow = Mathf.Repeat((x + y) * 7f, 1f) < 0.5f;
            Color h = yellow ? new Color(0.75f, 0.6f, 0.1f) : new Color(0.07f, 0.07f, 0.07f);
            c = Color.Lerp(c, h, 0.85f - 0.6f * ProcTex.Smooth(0.5f, 0.7f, ProcTex.Fbm(u, v, 8, 3, 205)));
        }
        c *= 1f - 0.4f * ProcTex.Crack(u, v, 3, 206, 0.01f);
        c.a = 1f;
        return c;
    }

    static Color Brass(float u, float v)
    {
        float g = 0.78f + 0.22f * ProcTex.Fbm(u, v, 4, 3, 251);
        g *= 1f - 0.5f * ProcTex.Smooth(0.62f, 0.78f, ProcTex.Fbm(u, v, 6, 3, 252));          // tarnish
        return ProcTex.Grey(g, 1f, 0.97f, 0.9f);
    }
}
