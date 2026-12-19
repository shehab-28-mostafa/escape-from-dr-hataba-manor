using System.Collections;
using UnityEngine;

// Textures for the corridor (the hall between the two rows of rooms). Everything is painted in code (no image files needed).
// It runs by itself when you press Play (unless already applied) and lays flat panels just in front of the real hall surfaces:
//   - a chequered marble floor with a worn red runner carpet down the middle (cracked tiles, grime, a dark stain)
//   - dark green wood panelling with a chair rail, teal damask wallpaper above it, stained and peeling, with dark drips
//   - a cracked, water-stained ceiling
//   - optional skirting boards (tick box below)
// The panels have no colliders and leave every doorway open. It does not change any other script, and the room textures are separate.
// It also works in the editor, without pressing Play: use the menu Tools > Escape House > Apply Corridor Textures (and Remove Corridor Textures).
// The pictures it paints are saved in Assets/Generated Textures (save the scene afterwards).
public class CorridorTextures : MonoBehaviour
{
    public bool skirtingBoards = true;

    const string SurfacesName = "Hall Surfaces";

    // Inner faces of the hall: the walls are 0.25 thick and centred on x = +-3 and z = +-12, the ceiling is at 3.2.
    const float X0 = -2.875f, X1 = 2.875f, Z0 = -11.875f, Z1 = 11.875f, Height = 3.2f;
    const float DoorHalf = 0.8f, DoorHeight = 2.4f;
    static readonly float[] SideDoors = { -8f, 0f, 8f };       // door centres along z (both sides of the hall)
    const float ExitX = 0f;                                    // the exit door in the front wall (z = -12)

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (FindAnyObjectByType<CorridorTextures>() == null)
            new GameObject("CorridorTextures").AddComponent<CorridorTextures>();
    }

    IEnumerator Start()
    {
        yield return null;
        Apply();
    }

    [ContextMenu("Apply Corridor Textures")]
    public void Apply()
    {
        DoApply();
        ProcTex.MarkDirty();
    }

    // Applies the textures in the editor (no Play needed). Same as the menu Tools > Escape House > Apply Corridor Textures.
    public static void ApplyInEditor()
    {
        GameObject g = new GameObject("tmp_CorridorTextures") { hideFlags = HideFlags.HideAndDontSave };
        g.AddComponent<CorridorTextures>().Apply();
        ProcTex.Kill(g);
    }
#if UNITY_EDITOR
    [UnityEditor.MenuItem("Tools/Escape House/Apply Corridor Textures")]
    static void MenuApply() { ApplyInEditor(); }
#endif

#if UNITY_EDITOR
    [UnityEditor.MenuItem("Tools/Escape House/Remove Corridor Textures")]
    static void MenuRemove()
    {
        GameObject g = GameObject.Find(SurfacesName);
        if (g != null) { ProcTex.Kill(g); ProcTex.MarkDirty(); }
    }
#endif

    void DoApply()
    {        if (GameObject.Find(SurfacesName) != null) return;            // already done

        GameObject probe = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Material source = probe.GetComponent<Renderer>().sharedMaterial;
        ProcTex.Kill(probe);

        Texture2D floorTex = ProcTex.Make(256, Floor, "Hall_floor"), wallTex = ProcTex.Make(256, Wall, "Hall_wall"), ceilTex = ProcTex.Make(256, Ceiling, "Hall_ceiling");
        Texture2D woodTex = ProcTex.Make(128, ProcTex.Wood, "Hall_wood");

        Transform s = new GameObject(SurfacesName).transform;
        GameObject house = GameObject.Find("EscapeHouse");
        if (house != null) s.SetParent(house.transform, false);

        float w = X1 - X0, d = Z1 - Z0, h = Height;
        // one repeat of the floor is 5.75 m x 5.75 m (the hall's width), so the runner stays in the middle
        ProcTex.Panel(s, "HallFloor", new Vector3(0f, 0.003f, (Z0 + Z1) / 2f), Vector3.up, Vector3.forward, w, d,
                      ProcTex.Mat(source, floorTex, Color.white, 1f, d / w, 0f, 0f, 0.3f));
        ProcTex.Panel(s, "HallCeiling", new Vector3(0f, h - 0.004f, (Z0 + Z1) / 2f), Vector3.down, Vector3.forward, w, d,
                      ProcTex.Mat(source, ceilTex, Color.white, w / 2.5f, d / 2.5f));

        // the two long walls, cut at every doorway
        float[] cuts = new float[SideDoors.Length * 2];
        for (int i = 0; i < SideDoors.Length; i++) { cuts[i * 2] = SideDoors[i] - DoorHalf; cuts[i * 2 + 1] = SideDoors[i] + DoorHalf; }
        WallRun(s, source, wallTex, "HallWallW", new Vector3(X0 + 0.004f, 0f, 0f), Vector3.right, true, Z0, Z1, cuts);
        WallRun(s, source, wallTex, "HallWallE", new Vector3(X1 - 0.004f, 0f, 0f), Vector3.left, true, Z0, Z1, cuts);

        // the two end walls: the front one (south) has the exit doorway
        WallRun(s, source, wallTex, "HallWallN", new Vector3(0f, 0f, Z1 - 0.004f), Vector3.back, false, X0, X1, new float[0]);
        WallRun(s, source, wallTex, "HallWallS", new Vector3(0f, 0f, Z0 + 0.004f), Vector3.forward, false, X0, X1, new float[] { ExitX - DoorHalf, ExitX + DoorHalf });

        if (skirtingBoards)
        {
            Material board = ProcTex.Mat(source, woodTex, new Color(0.16f, 0.10f, 0.06f), 1f, 1f);
            SkirtRun(s, board, X0 + 0.02f, true, Z0, Z1, cuts);
            SkirtRun(s, board, X1 - 0.02f, true, Z0, Z1, cuts);
            SkirtRun(s, board, Z1 - 0.02f, false, X0, X1, new float[0]);
            SkirtRun(s, board, Z0 + 0.02f, false, X0, X1, new float[] { ExitX - DoorHalf, ExitX + DoorHalf });
        }
    }

    // A wall made of pieces: between the doorways, and over each doorway (the "lintel").
    // alongZ = the wall runs along z (a long side wall); "a".."b" is its extent, "cuts" are pairs of doorway edges.
    // The texture phase is matched between the pieces so wallpaper stripes carry on past each door.
    static void WallRun(Transform parent, Material source, Texture2D tex, string name, Vector3 plane, Vector3 normal, bool alongZ, float a, float b, float[] cuts)
    {
        float h = Height;
        float start = a;
        int piece = 0;
        for (int i = 0; i <= cuts.Length; i += 2)
        {
            float end = i < cuts.Length ? cuts[i] : b;
            if (end - start > 0.01f) WallPiece(parent, source, tex, name + "_" + piece++, plane, normal, alongZ, start, end, 0f, h);
            if (i < cuts.Length)
            {
                WallPiece(parent, source, tex, name + "_Lintel" + piece++, plane, normal, alongZ, cuts[i], cuts[i + 1], DoorHeight, h);
                start = cuts[i + 1];
            }
        }
    }

    static void WallPiece(Transform parent, Material source, Texture2D tex, string name, Vector3 plane, Vector3 normal, bool alongZ, float from, float to, float yBottom, float yTop)
    {
        float width = to - from, height = yTop - yBottom;
        Vector3 pos = plane + (alongZ ? new Vector3(0f, 0f, (from + to) / 2f) : new Vector3((from + to) / 2f, 0f, 0f));
        pos.y = (yBottom + yTop) / 2f;

        Material m = ProcTex.Mat(source, tex, Color.white, width / Height, height / Height, 0f, yBottom / Height);
        GameObject q = ProcTex.Panel(parent, name, pos, normal, Vector3.up, width, height, m);

        // where the left edge of this piece is, measured along the direction the texture runs
        Vector3 uDir = q.transform.localRotation * Vector3.right;
        Vector3 p0 = pos - uDir * (width / 2f);
        float phase = Mathf.Repeat(Vector3.Dot(p0, uDir) / Height, 1f);
        m.mainTextureOffset = new Vector2(phase, yBottom / Height);
    }

    static void SkirtRun(Transform parent, Material mat, float fixedPos, bool alongZ, float a, float b, float[] cuts)
    {
        float start = a;
        int piece = 0;
        for (int i = 0; i <= cuts.Length; i += 2)
        {
            float end = i < cuts.Length ? cuts[i] : b;
            if (end - start > 0.01f)
            {
                float mid = (start + end) / 2f, len = end - start;
                GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cube);
                ProcTex.Kill(g.GetComponent<Collider>());
                g.name = "HallSkirting" + piece++;
                g.transform.SetParent(parent, false);
                g.transform.localPosition = alongZ ? new Vector3(fixedPos, 0.08f, mid) : new Vector3(mid, 0.08f, fixedPos);
                g.transform.localScale = alongZ ? new Vector3(0.04f, 0.16f, len) : new Vector3(len, 0.16f, 0.04f);
                g.GetComponent<Renderer>().sharedMaterial = mat;
            }
            if (i < cuts.Length) start = cuts[i + 1];
        }
    }

    // ---------------------------------------------------------------- painters

    // Chequered marble 12 x 12 tiles per repeat, with a red runner (about 1.8 m wide) down the middle.
    static Color Floor(float u, float v)
    {
        const int N = 12;
        float fu = u * N, fv = v * N;
        int ix = Mathf.FloorToInt(fu), iy = Mathf.FloorToInt(fv);
        float fx = fu - ix, fy = fv - iy;
        bool light = ProcTex.Mod(ix + iy, 2) == 0;

        Color c;
        if (light)
        {
            float g = 0.80f + 0.30f * ProcTex.Fbm(u, v, 6, 3, 301);
            g *= 1f - 0.3f * (1f - ProcTex.Smooth(0f, 0.03f, Mathf.Abs(ProcTex.Fbm(u, v, 5, 3, 302) - 0.5f)));          // marble veins
            c = new Color(0.66f * g, 0.62f * g, 0.54f * g);
        }
        else
        {
            float g = 0.80f + 0.50f * ProcTex.Fbm(u, v, 8, 3, 303);
            c = new Color(0.10f * g, 0.10f * g, 0.11f * g);
        }
        float edge = Mathf.Min(Mathf.Min(fx, 1f - fx), Mathf.Min(fy, 1f - fy));
        c *= Mathf.Lerp(0.15f, 1f, ProcTex.Smooth(0f, 0.045f, edge));                                          // dirty grout
        c *= 1f - 0.65f * ProcTex.Crack(u, v, 4, 304, 0.010f);                                                   // cracked tiles
        c = Color.Lerp(c, new Color(0.12f, 0.09f, 0.06f), ProcTex.Smooth(0.6f, 0.75f, ProcTex.Fbm(u, v, 4, 4, 305)) * 0.6f);   // dirt

        float ru = Mathf.Abs(u - 0.5f);
        const float half = 0.16f;
        if (ru < half + 0.01f)
        {
            float bord = half - ru;                                                   // distance from the carpet edge
            Color carpet = new Color(0.40f, 0.06f, 0.07f);
            if (bord < 0f) carpet = new Color(0.05f, 0.03f, 0.03f);                   // dark edge shadow
            else if (bord < 0.012f) carpet = new Color(0.55f, 0.42f, 0.15f);          // gold edge line
            else if (bord < 0.032f) carpet = new Color(0.20f, 0.03f, 0.04f);
            else if (bord < 0.040f) carpet = new Color(0.50f, 0.38f, 0.14f);          // second gold line
            else
            {
                float du = Mathf.Abs(Mathf.Repeat((u - 0.5f) / half * 1.5f + 0.5f, 1f) - 0.5f) * 2f;
                float dv = Mathf.Abs(Mathf.Repeat(v * 8f, 1f) - 0.5f) * 2f;
                float diamond = du + dv;
                if (diamond < 0.35f) carpet = new Color(0.16f, 0.02f, 0.03f);
                else if (diamond < 0.7f) carpet = new Color(0.50f, 0.36f, 0.13f);
            }
            carpet *= 0.80f + 0.40f * ProcTex.VNoise(u * 180f, v * 180f, 180, 180, 306);                          // wool
            carpet = Color.Lerp(carpet, new Color(0.24f, 0.17f, 0.14f), (1f - ProcTex.Smooth(0f, 0.1f, ru)) * ProcTex.Fbm(u, v, 5, 3, 307) * 0.7f);   // worn path
            carpet = Color.Lerp(carpet, new Color(0.07f, 0.015f, 0.015f), ProcTex.Smooth(0.64f, 0.70f, ProcTex.Fbm(u, v, 3, 3, 308)) * 0.85f);        // dark stain
            c = bord < 0f ? Color.Lerp(c, carpet, 0.6f) : carpet;
        }
        c.a = 1f;
        return c;
    }

    // dark green panelling under the chair rail, teal damask wallpaper above
    static Color Wall(float u, float v)
    {
        const float rail = 0.34f;
        Color c;

        if (v < rail)
        {
            float pu = Mathf.Repeat(u * 4f, 1f), pv = v / rail;
            float edge = Mathf.Min(Mathf.Min(pu, 1f - pu) * 0.8f, Mathf.Min(pv, 1f - pv) * 1.09f);
            float g = 0.7f + 0.3f * ProcTex.VNoise(u * 40f, v * 6f, 40, 6, 321);
            if (edge < 0.015f) g *= 0.35f;
            else if (edge < 0.075f) g *= 1.0f;
            else g *= 0.82f + 0.18f * ProcTex.Smooth(0.075f, 0.12f, edge);
            c = new Color(0.11f * g, 0.20f * g, 0.16f * g);                                   // old green paint
            float peel = ProcTex.Smooth(0.62f, 0.66f, ProcTex.Fbm(u, v, 5, 4, 322));
            c = Color.Lerp(c, new Color(0.26f, 0.17f, 0.10f) * (0.6f + 0.4f * g), peel * 0.9f);    // paint peeled off the wood
        }
        else if (v < rail + 0.022f)
        {
            float g = 0.8f + 0.2f * ProcTex.VNoise(u * 48f, v * 6f, 48, 6, 323);
            c = new Color(0.30f * g, 0.20f * g, 0.12f * g);                                   // chair rail
        }
        else
        {
            float s = Mathf.Repeat(u * 8f, 1f);
            int k = ProcTex.Mod(Mathf.FloorToInt(u * 8f), 2);
            c = k == 0 ? new Color(0.17f, 0.27f, 0.26f) : new Color(0.11f, 0.19f, 0.19f);
            c *= 0.9f + 0.2f * ProcTex.VNoise(u * 140f, v * 140f, 140, 140, 324);

            float dv = Mathf.Repeat(v * 8f, 1f);                                              // damask medallions
            float e = ((s - 0.5f) / 0.30f) * ((s - 0.5f) / 0.30f) + ((dv - 0.5f) / 0.42f) * ((dv - 0.5f) / 0.42f);
            if (e < 1f) c = Color.Lerp(c, k == 0 ? new Color(0.27f, 0.40f, 0.36f) : new Color(0.20f, 0.30f, 0.28f), 0.8f);
            if (e < 0.3f) c *= 0.55f;
            if (s < 0.02f || s > 0.98f) c = Color.Lerp(c, new Color(0.45f, 0.38f, 0.18f), 0.5f);

            float up = ProcTex.Smooth(rail, 1f, v);
            float drip = ProcTex.VNoise(u * 36f, v * 3f, 36, 3, 325);
            c = Color.Lerp(c, new Color(0.22f, 0.05f, 0.04f), ProcTex.Smooth(0.80f, 0.88f, drip) * 0.75f * (0.4f + 0.6f * up));      // dark drips
            c = Color.Lerp(c, new Color(0.18f, 0.13f, 0.07f), up * ProcTex.Smooth(0.5f, 0.85f, ProcTex.VNoise(u * 24f, v * 2f, 24, 2, 326)) * 0.6f);   // water streaks
            c = Color.Lerp(c, new Color(0.04f, 0.06f, 0.04f), ProcTex.Smooth(0.54f, 0.62f, ProcTex.Fbm(u, v, 5, 4, 327)) * ProcTex.Smooth(0.55f, 0.95f, v) * 0.9f);    // mould
            c = Color.Lerp(c, new Color(0.42f, 0.38f, 0.32f), ProcTex.Smooth(0.75f, 0.78f, ProcTex.Fbm(u, v, 4, 3, 328)) * 0.8f);   // torn paper shows plaster
            c *= 1f - 0.45f * ProcTex.Crack(u, v, 3, 329, 0.006f);
            c *= Mathf.Lerp(1f, 0.55f, ProcTex.Smooth(0.85f, 1f, v));
        }
        c.a = 1f;
        return c;
    }

    static Color Ceiling(float u, float v)
    {
        float g = 0.40f + 0.16f * ProcTex.Fbm(u, v, 5, 4, 341);
        Color c = new Color(g, g * 0.96f, g * 0.88f);
        float stain = ProcTex.Fbm(u, v, 3, 3, 36);
        c = Color.Lerp(c, new Color(0.26f, 0.19f, 0.10f), ProcTex.Smooth(0.64f, 0.70f, stain) * 0.8f);
        c *= 1f - 0.4f * (1f - ProcTex.Smooth(0f, 0.012f, Mathf.Abs(stain - 0.66f)));
        c *= 1f - 0.55f * ProcTex.Crack(u, v, 4, 342, 0.008f);
        c.a = 1f;
        return c;
    }
}
