using UnityEngine;

// Draws digits and a few letters out of solid cubes (like a seven-segment display).
// Unlike TextMesh, this is real geometry, so walls hide it properly.
// Reads correctly when viewed from the -Z side of the object looking toward +Z (x runs to the right).
// Supports the digits 0-9 and the letters E, X, I, T (enough for "EXIT").
public static class BlockText
{
    // Seven-segment layout: a = top, b = top right, c = bottom right, d = bottom,
    // e = bottom left, f = top left, g = middle
    static readonly string[] Digits =
    {
        "abcdef",   // 0
        "bc",       // 1
        "abged",    // 2
        "abgcd",    // 3
        "fgbc",     // 4
        "afgcd",    // 5
        "afgedc",   // 6
        "abc",      // 7
        "abcdefg",  // 8
        "abcdfg"    // 9
    };

    public static GameObject Create(Transform parent, string text, Vector3 localPosition,
                                    float yaw, float height, Material material)
    {
        GameObject root = new GameObject("Text_" + text);
        root.transform.SetParent(parent, false);
        root.transform.localPosition = localPosition;
        root.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);

        float w = height * 0.6f;       // glyph width
        float gap = height * 0.25f;    // space between glyphs
        float t = height * 0.14f;      // stroke thickness
        float d = 0.012f;              // depth

        float total = text.Length * w + (text.Length - 1) * gap;
        float x = -total / 2f + w / 2f;
        foreach (char c in text)
        {
            Glyph(root.transform, c, x, w, height, t, d, material);
            x += w + gap;
        }
        return root;
    }

    static void Glyph(Transform parent, char c, float cx, float w, float h, float t, float d, Material mat)
    {
        if (c >= '0' && c <= '9')
        {
            foreach (char seg in Digits[c - '0']) Segment(parent, seg, cx, w, h, t, d, mat);
            return;
        }

        switch (c)
        {
            case 'E':
                foreach (char seg in "afged") Segment(parent, seg, cx, w, h, t, d, mat);
                break;
            case 'T':
                Segment(parent, 'a', cx, w, h, t, d, mat);
                Stroke(parent, new Vector3(cx, 0f, 0f), new Vector3(t, h, d), 0f, mat);
                break;
            case 'I':
                Segment(parent, 'a', cx, w, h, t, d, mat);
                Segment(parent, 'd', cx, w, h, t, d, mat);
                Stroke(parent, new Vector3(cx, 0f, 0f), new Vector3(t, h, d), 0f, mat);
                break;
            case 'X':
                float len = Mathf.Sqrt(w * w + h * h);
                float angle = Mathf.Atan2(w, h) * Mathf.Rad2Deg;
                Stroke(parent, new Vector3(cx, 0f, 0f), new Vector3(t, len, d), -angle, mat);
                Stroke(parent, new Vector3(cx, 0f, 0f), new Vector3(t, len, d), angle, mat);
                break;
        }
    }

    static void Segment(Transform parent, char seg, float cx, float w, float h, float t, float d, Material mat)
    {
        switch (seg)
        {
            case 'a': Stroke(parent, new Vector3(cx, h / 2f - t / 2f, 0f), new Vector3(w, t, d), 0f, mat); break;
            case 'g': Stroke(parent, new Vector3(cx, 0f, 0f), new Vector3(w, t, d), 0f, mat); break;
            case 'd': Stroke(parent, new Vector3(cx, -h / 2f + t / 2f, 0f), new Vector3(w, t, d), 0f, mat); break;
            case 'f': Stroke(parent, new Vector3(cx - w / 2f + t / 2f, h / 4f, 0f), new Vector3(t, h / 2f, d), 0f, mat); break;
            case 'b': Stroke(parent, new Vector3(cx + w / 2f - t / 2f, h / 4f, 0f), new Vector3(t, h / 2f, d), 0f, mat); break;
            case 'e': Stroke(parent, new Vector3(cx - w / 2f + t / 2f, -h / 4f, 0f), new Vector3(t, h / 2f, d), 0f, mat); break;
            case 'c': Stroke(parent, new Vector3(cx + w / 2f - t / 2f, -h / 4f, 0f), new Vector3(t, h / 2f, d), 0f, mat); break;
        }
    }

    static void Stroke(Transform parent, Vector3 pos, Vector3 size, float rotZ, Material mat)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = "Stroke";
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localRotation = Quaternion.Euler(0f, 0f, rotZ);
        g.transform.localScale = size;
        g.GetComponent<Renderer>().sharedMaterial = mat;

        // No collider, so the letters never block the door or the E-key raycast
        Collider c = g.GetComponent<Collider>();
        if (Application.isPlaying) Object.Destroy(c); else Object.DestroyImmediate(c);
    }
}
