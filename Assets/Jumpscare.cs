using System.Collections;
using UnityEngine;

// Random jumpscares for the room timer. Everything is made in code (no images or audio files).
// Created automatically by RoomTimer; nothing to add by hand.
//   6 looks:  Photo (your own picture, see below), Face (a screaming face lunges at you), Eyes (red eyes open in the dark and rush at you),
//             Static (TV noise with flickering faces), Jaws (huge teeth slam shut), Ghost (a figure runs at you in 3D)
//   Photo: put a picture named jumpscare_face (png or jpg) in Assets/Resources. With onlyPhoto ticked it is used every time;
//   untick it to mix the photo in with the other scares.
//   3 sounds: Screech, Growl, Strings. A random sound is paired with a random look, never the same look twice in a row.
public class Jumpscare : MonoBehaviour
{
    static Jumpscare instance;
    public static Jumpscare Instance
    {
        get
        {
            if (instance == null) instance = new GameObject("Jumpscare").AddComponent<Jumpscare>();
            return instance;
        }
    }

    public float length = 1.5f;      // how long the scare lasts (seconds)
    public bool onlyPhoto = true;    // true = always the photo (if it exists), false = random mix of all scares

    const int Rate = 22050;
    const int StaticW = 64, StaticH = 36;

    enum Kind { Face, Eyes, Static, Jaws, Ghost, Photo }

    Texture2D faceTex, eyeTex, jawTex, noiseTex, photoTex;
    AudioClip[] sounds;
    AudioSource src;
    Kind kind;
    int lastKind = -1;
    bool active;
    float t, cover;
    Vector2 eyeAt;
    GameObject figure;
    Vector3 figureDir;
    Rect full;

    void Awake()
    {
        photoTex = Resources.Load<Texture2D>("jumpscare_face");
        if (photoTex == null)
            Debug.LogWarning("Jumpscare: no picture named jumpscare_face in Assets/Resources, so the built-in scares are used.");
        faceTex = MakeFace();
        eyeTex = MakeEye();
        jawTex = MakeJaw();
        noiseTex = new Texture2D(StaticW, StaticH, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
        sounds = new[] { MakeScreech(), MakeGrowl(), MakeStrings() };

        src = gameObject.AddComponent<AudioSource>();
        src.spatialBlend = 0f;
        src.playOnAwake = false;
    }

    // Plays one random jumpscare. When it returns the screen is fully black (call FadeIn next).
    // "each" is called every frame, so the caller can keep the lights off.
    public IEnumerator Run(System.Action each)
    {
        int k;
        if (photoTex != null && onlyPhoto) k = (int)Kind.Photo;
        else do { k = Random.Range(0, photoTex != null ? 6 : 5); } while (k == lastKind);
        lastKind = k;
        kind = (Kind)k;
        eyeAt = new Vector2(Random.Range(0.3f, 0.7f), Random.Range(0.35f, 0.6f));

        src.clip = sounds[Random.Range(0, sounds.Length)];
        src.volume = 1f;
        src.Play();

        if (kind == Kind.Ghost) figure = BuildFigure();
        t = 0f;
        active = true;
        while (t < length)
        {
            t += Time.deltaTime;
            if (each != null) each();
            if (figure != null) MoveFigure();
            yield return null;
        }
        active = false;
        cover = 1f;
        if (figure != null) Destroy(figure);
    }

    public IEnumerator FadeIn()
    {
        while (cover > 0f)
        {
            cover -= Time.deltaTime / 0.7f;
            yield return null;
        }
        cover = 0f;
    }

    // ------------------------------------------------------------------ drawing

    void OnGUI()
    {
        if (Event.current.type != EventType.Repaint) return;
        if (!active && cover <= 0f) return;
        GUI.depth = -1000;

        float W = Screen.width, H = Screen.height;
        full = new Rect(0f, 0f, W, H);
        Vector2 mid = new Vector2(W / 2f, H / 2f);

        if (active)
        {
            float p = t / length;
            GUI.color = Color.black;
            GUI.DrawTexture(full, Texture2D.whiteTexture);

            switch (kind)
            {
                case Kind.Face:
                {
                    if (p > 0.25f)
                    {
                        float q = (p - 0.25f) / 0.75f;
                        float size = H * Mathf.Lerp(0.8f, 1.8f, q * q);
                        GUI.color = new Color(1f, 1f - 0.5f * q, 1f - 0.5f * q, 1f);
                        Quad(faceTex, mid + Jit(H * 0.02f * (1f + 3f * q)), size, size);
                        if (q < 0.1f) Flash(Color.white, 0.8f * (1f - q / 0.1f));
                    }
                    break;
                }
                case Kind.Eyes:
                {
                    float q = Mathf.Clamp01((p - 0.45f) / 0.55f);
                    float size = H * (0.2f + 3.2f * q * q * q);
                    Vector2 c = Vector2.Lerp(new Vector2(eyeAt.x * W, eyeAt.y * H), mid, q);
                    GUI.color = new Color(1f, 1f, 1f, Mathf.Clamp01(p / 0.3f));
                    Quad(eyeTex, c + new Vector2(-size * 0.55f, 0f), size, size * 0.6f);
                    Quad(eyeTex, c + new Vector2(size * 0.55f, 0f), size, size * 0.6f);
                    if (q > 0.7f) Flash(new Color(0.8f, 0f, 0f), (q - 0.7f) / 0.3f);
                    break;
                }
                case Kind.Static:
                {
                    Color32[] px = new Color32[StaticW * StaticH];
                    for (int i = 0; i < px.Length; i++)
                    {
                        byte g = (byte)Random.Range(30, 255);
                        px[i] = new Color32(g, g, g, 255);
                    }
                    noiseTex.SetPixels32(px);
                    noiseTex.Apply();
                    GUI.color = Color.white;
                    GUI.DrawTexture(full, noiseTex);
                    if (p > 0.35f && p < 0.8f && ((int)(t * 20f) % 2 == 0))
                    {
                        GUI.color = new Color(0.85f, 0.85f, 0.85f, 1f);
                        Quad(faceTex, mid + Jit(H * 0.03f), H * 1.3f, H * 1.3f);
                    }
                    if (p > 0.9f) Flash(Color.white, (p - 0.9f) / 0.1f);
                    break;
                }
                case Kind.Jaws:
                {
                    float e = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(p / 0.4f));
                    Vector2 sh = p > 0.4f ? Jit(H * 0.02f) : Vector2.zero;
                    GUI.color = Color.white;
                    GUI.DrawTexture(new Rect(sh.x, Mathf.Lerp(-H * 0.5f, 0f, e) + sh.y, W, H * 0.5f), jawTex);
                    GUI.DrawTextureWithTexCoords(new Rect(sh.x, Mathf.Lerp(H, H * 0.5f, e) + sh.y, W, H * 0.5f),
                                                 jawTex, new Rect(0.5f / 8f, 1f, 1f, -1f));
                    if (p > 0.4f) Flash(new Color(0.7f, 0f, 0f), 0.35f + 0.3f * Mathf.Sin(t * 40f));
                    break;
                }
                case Kind.Photo:
                {
                    if (p > 0.2f)
                    {
                        float q = (p - 0.2f) / 0.8f;
                        float size = H * Mathf.Lerp(0.95f, 1.9f, q * q);
                        bool blink = q > 0.45f && q < 0.65f && ((int)(t * 15f) % 2 == 0);
                        if (!blink)
                        {
                            Vector2 c = mid + Jit(H * 0.015f * (1f + 4f * q));
                            float tint = 1f - 0.45f * q;
                            GUI.color = new Color(1f, tint, tint, 1f);
                            if (q > 0.6f)
                            {
                                // glitch: the picture is cut into 8 strips that slide sideways
                                for (int s = 0; s < 8; s++)
                                {
                                    float v0 = s / 8f;
                                    float top = c.y + size / 2f - (v0 + 0.125f) * size;
                                    float dx = Random.Range(-1f, 1f) * H * 0.04f;
                                    GUI.DrawTextureWithTexCoords(new Rect(c.x - size / 2f + dx, top, size, size / 8f),
                                                                 photoTex, new Rect(0f, v0, 1f, 0.125f));
                                }
                            }
                            else Quad(photoTex, c, size, size);
                        }
                        if (q < 0.08f) Flash(Color.white, 0.9f * (1f - q / 0.08f));
                        if (q > 0.85f) Flash(new Color(0.7f, 0f, 0f), (q - 0.85f) / 0.15f);
                    }
                    break;
                }
                case Kind.Ghost:
                {
                    // the figure itself is in the 3D scene; this only adds the final flash
                    if (p > 0.8f) Flash(new Color(0.9f, 0f, 0f), (p - 0.8f) / 0.2f);
                    break;
                }
            }
        }

        if (cover > 0f) Flash(Color.black, cover);
        GUI.color = Color.white;
    }

    void Quad(Texture2D tex, Vector2 center, float w, float h)
    {
        GUI.DrawTexture(new Rect(center.x - w / 2f, center.y - h / 2f, w, h), tex, ScaleMode.StretchToFill, true);
    }

    void Flash(Color c, float a)
    {
        GUI.color = new Color(c.r, c.g, c.b, Mathf.Clamp01(a));
        GUI.DrawTexture(full, Texture2D.whiteTexture);
    }

    static Vector2 Jit(float amount) { return Random.insideUnitCircle * amount; }

    // ------------------------------------------------------------------ 3D ghost

    GameObject BuildFigure()
    {
        Camera cam = Camera.main;
        if (cam == null) return null;

        Material black = Unlit(new Color(0.02f, 0.02f, 0.03f));
        Material pale = Unlit(new Color(0.86f, 0.86f, 0.80f));
        Material red = Unlit(new Color(1f, 0.1f, 0.05f));

        GameObject root = new GameObject("Jumpscare Figure");
        Part(root, PrimitiveType.Capsule, new Vector3(0f, 0.95f, 0f), new Vector3(0.75f, 0.95f, 0.45f), Vector3.zero, black);
        Part(root, PrimitiveType.Sphere, new Vector3(0f, 1.95f, 0f), new Vector3(0.42f, 0.56f, 0.42f), Vector3.zero, pale);
        Part(root, PrimitiveType.Sphere, new Vector3(-0.1f, 2.0f, 0.17f), new Vector3(0.09f, 0.05f, 0.05f), Vector3.zero, red);
        Part(root, PrimitiveType.Sphere, new Vector3(0.1f, 2.0f, 0.17f), new Vector3(0.09f, 0.05f, 0.05f), Vector3.zero, red);
        Part(root, PrimitiveType.Cube, new Vector3(0f, 1.8f, 0.19f), new Vector3(0.17f, 0.22f, 0.04f), Vector3.zero, black);
        Part(root, PrimitiveType.Capsule, new Vector3(-0.5f, 1.4f, 0.3f), new Vector3(0.11f, 0.55f, 0.11f), new Vector3(70f, 0f, -12f), black);
        Part(root, PrimitiveType.Capsule, new Vector3(0.5f, 1.4f, 0.3f), new Vector3(0.11f, 0.55f, 0.11f), new Vector3(70f, 0f, 12f), black);

        Vector3 f = cam.transform.forward;
        f.y = 0f;
        figureDir = f.sqrMagnitude < 0.01f ? Vector3.forward : f.normalized;
        return root;
    }

    void MoveFigure()
    {
        Camera cam = Camera.main;
        if (cam == null) return;
        float stand = 0.55f;                                          // it stands still first, then rushes
        float q = Mathf.Clamp01((t - stand) / 0.3f);
        float dist = Mathf.Lerp(7f, 0.8f, q * q);
        Vector3 cp = cam.transform.position;
        Vector3 pos = cp + figureDir * dist + (t < stand ? Jit(0.03f).x * Vector3.right : Vector3.zero);
        pos.y = cp.y - 1.75f;
        figure.transform.position = pos;
        figure.transform.rotation = Quaternion.LookRotation(-figureDir);
    }

    static Material Unlit(Color c)
    {
        Material m = new Material(Shader.Find("Sprites/Default"));
        m.color = c;
        return m;
    }

    static void Part(GameObject root, PrimitiveType type, Vector3 pos, Vector3 scale, Vector3 euler, Material mat)
    {
        GameObject g = GameObject.CreatePrimitive(type);
        Destroy(g.GetComponent<Collider>());
        g.transform.SetParent(root.transform, false);
        g.transform.localPosition = pos;
        g.transform.localScale = scale;
        g.transform.localRotation = Quaternion.Euler(euler);
        g.GetComponent<Renderer>().sharedMaterial = mat;
    }

    // ------------------------------------------------------------------ textures

    static float Ell(float u, float v, float cx, float cy, float rx, float ry)
    {
        float a = (u - cx) / rx, b = (v - cy) / ry;
        return a * a + b * b;
    }

    static Texture2D MakeFace()
    {
        const int N = 192;
        Texture2D tex = new Texture2D(N, N, TextureFormat.RGBA32, false);
        Color32[] px = new Color32[N * N];
        for (int y = 0; y < N; y++)
        {
            for (int x = 0; x < N; x++)
            {
                float u = x / (N - 1f) * 2f - 1f, v = y / (N - 1f) * 2f - 1f;
                Color c = new Color(0f, 0f, 0f, 0f);
                float head = Ell(u, v, 0f, 0f, 0.72f, 0.96f);
                if (head < 1f)
                {
                    float shade = 0.88f - 0.55f * head * head + (Mathf.PerlinNoise(x * 0.07f, y * 0.07f) - 0.5f) * 0.3f;
                    if (Ell(u, v, -0.45f, -0.2f, 0.18f, 0.3f) < 1f || Ell(u, v, 0.45f, -0.2f, 0.18f, 0.3f) < 1f) shade *= 0.55f;   // hollow cheeks
                    c = new Color(shade * 0.95f, shade, shade * 0.9f, 1f);

                    if (Ell(u, v, -0.30f, 0.20f, 0.19f, 0.13f) < 1f || Ell(u, v, 0.30f, 0.20f, 0.19f, 0.13f) < 1f) c = Color.black;
                    if (Ell(u, v, -0.30f, 0.18f, 0.04f, 0.04f) < 1f || Ell(u, v, 0.30f, 0.18f, 0.04f, 0.04f) < 1f) c = new Color(1f, 0.95f, 0.8f, 1f);
                    if (Ell(u, v, 0f, -0.08f, 0.05f, 0.11f) < 1f) c = new Color(0.12f, 0.12f, 0.12f, 1f);

                    float mouth = Ell(u, v, 0f, -0.55f, 0.40f, 0.24f);
                    if (mouth < 1f)
                    {
                        c = Color.black;
                        float edge = 0.24f * Mathf.Sqrt(Mathf.Max(0f, 1f - (u / 0.40f) * (u / 0.40f)));
                        float topTooth = 0.13f * (1f - Mathf.Abs(2f * Mathf.Repeat(u * 6.5f, 1f) - 1f));
                        float botTooth = 0.11f * (1f - Mathf.Abs(2f * Mathf.Repeat(u * 6.5f + 0.5f, 1f) - 1f));
                        if (v > -0.55f + edge - topTooth || v < -0.55f - edge + botTooth) c = new Color(0.9f, 0.88f, 0.74f, 1f);
                    }
                }
                px[y * N + x] = c;
            }
        }
        tex.SetPixels32(px);
        tex.Apply();
        return tex;
    }

    static Texture2D MakeEye()
    {
        const int N = 64;
        Texture2D tex = new Texture2D(N, N, TextureFormat.RGBA32, false);
        Color32[] px = new Color32[N * N];
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                float u = x / (N - 1f) * 2f - 1f, v = (y / (N - 1f) * 2f - 1f) * 2.2f;
                float d = Mathf.Sqrt(u * u + v * v);
                float a = Mathf.Pow(Mathf.Clamp01(1f - d), 1.5f);
                Color c = Color.Lerp(Color.white, new Color(1f, 0.1f, 0.05f), Mathf.Clamp01((d - 0.05f) / 0.35f));
                px[y * N + x] = new Color(c.r, c.g, c.b, a);
            }
        tex.SetPixels32(px);
        tex.Apply();
        return tex;
    }

    // top jaw: dark gums on top, 8 pale teeth hanging from the bottom edge (the bottom jaw is this, flipped)
    static Texture2D MakeJaw()
    {
        const int W = 256, H = 128;
        Texture2D tex = new Texture2D(W, H, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Repeat };
        Color32[] px = new Color32[W * H];
        for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++)
            {
                float uu = x / (float)W, v = y / (float)H;
                float tooth = 0.45f * (1f - Mathf.Abs(2f * Mathf.Repeat(uu * 8f, 1f) - 1f));
                Color c = new Color(0f, 0f, 0f, 0f);
                if (v < tooth) c = new Color(0.92f, 0.9f, 0.76f, 1f);
                else if (v >= 0.35f) c = new Color(0.25f, 0.02f, 0.02f, 1f);
                px[y * W + x] = c;
            }
        tex.SetPixels32(px);
        tex.Apply();
        return tex;
    }

    // ------------------------------------------------------------------ sounds

    static float Saw(float phase) { return Mathf.Repeat(phase, 1f) * 2f - 1f; }

    static AudioClip ToClip(string name, float[] d)
    {
        float peak = 0.001f;
        for (int i = 0; i < d.Length; i++)
        {
            d[i] = (float)System.Math.Tanh(d[i] * 1.6f);       // hard, distorted edge
            peak = Mathf.Max(peak, Mathf.Abs(d[i]));
        }
        for (int i = 0; i < d.Length; i++) d[i] *= 0.95f / peak;
        AudioClip clip = AudioClip.Create(name, d.Length, 1, Rate, false);
        clip.SetData(d, 0);
        return clip;
    }

    static float Env(float t, float len, float release)
    {
        return Mathf.Clamp01(t / 0.01f) * Mathf.Clamp01((len - t) / release);
    }

    // rising, shrieking scream: two clashing saws with vibrato plus noise
    static AudioClip MakeScreech()
    {
        float len = 1.45f;
        float[] d = new float[(int)(Rate * len)];
        System.Random rng = new System.Random(11);
        float p1 = 0f, p2 = 0f;
        for (int i = 0; i < d.Length; i++)
        {
            float t = i / (float)Rate;
            float f = 700f + 1500f * Mathf.Pow(t / len, 0.7f) + 90f * Mathf.Sin(6.2832f * 9f * t);
            p1 += f / Rate;
            p2 += f * 1.414f / Rate;
            float noise = (float)rng.NextDouble() * 2f - 1f;
            d[i] = (Saw(p1) * 0.6f + Saw(p2) * 0.4f + noise * (t < 0.15f ? 0.5f : 0.15f)) * Env(t, len, 0.3f);
        }
        return ToClip("screech", d);
    }

    // low monster roar: rumbling saw with fast tremolo and filtered noise
    static AudioClip MakeGrowl()
    {
        float len = 1.45f;
        float[] d = new float[(int)(Rate * len)];
        System.Random rng = new System.Random(12);
        float p = 0f, lp = 0f;
        for (int i = 0; i < d.Length; i++)
        {
            float t = i / (float)Rate;
            p += (55f + 30f * Mathf.PerlinNoise(1.3f, t * 6f)) / Rate;
            float noise = (float)rng.NextDouble() * 2f - 1f;
            lp += 0.08f * (noise - lp);
            float am = 0.6f + 0.4f * Mathf.Sin(6.2832f * 31f * t);
            float hit = t < 0.08f ? noise * 2f : 0f;
            d[i] = (Saw(p) * 0.8f + lp * 3f + hit) * am * Env(t, len, 0.4f);
        }
        return ToClip("growl", d);
    }

    // sudden screeching violin-style stab: clustered high notes that decay
    static AudioClip MakeStrings()
    {
        float len = 1.45f;
        float[] d = new float[(int)(Rate * len)];
        System.Random rng = new System.Random(13);
        float[] freqs = { 1175f, 1245f, 1760f, 1865f, 2349f };
        float[] ph = new float[freqs.Length];
        for (int i = 0; i < d.Length; i++)
        {
            float t = i / (float)Rate;
            float s = 0f;
            for (int k = 0; k < freqs.Length; k++)
            {
                ph[k] += freqs[k] * (1f + 0.04f * t) / Rate;
                s += Saw(ph[k]) * 0.2f;
            }
            float noise = (float)rng.NextDouble() * 2f - 1f;
            s += noise * (t < 0.1f ? 0.8f : 0f);
            d[i] = s * Mathf.Exp(-t * 2.2f) * Mathf.Clamp01(t / 0.003f) * Mathf.Clamp01((len - t) / 0.2f);
        }
        return ToClip("strings", d);
    }
}
