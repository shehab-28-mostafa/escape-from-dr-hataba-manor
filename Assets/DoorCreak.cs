using System.Collections.Generic;
using UnityEngine;

// Makes every door (and the Room 1 cabinet door) swing slowly and creak like a horror-movie door.
// Nothing to add by hand: it creates itself when you press Play, watches all HingedDoor objects,
// and plays a creak made in code (no audio file needed) while a door is moving.
public class DoorCreak : MonoBehaviour
{
    public float volume = 0.9f;
    public bool slowDoors = true;        // a slow swing lets the creak build up
    public float swingSeconds = 0f;      // how long a door takes to swing; 0 = as long as the creak sound

    const int Rate = 22050;

    class Tracked
    {
        public Transform hinge;
        public AudioSource source;
        public HingedDoor door;
        public bool wasOpen;
    }

    readonly List<Tracked> doors = new List<Tracked>();
    readonly HashSet<Transform> known = new HashSet<Transform>();
    AudioClip[] creaks;
    float nextScan;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (FindAnyObjectByType<DoorCreak>() == null)       // never two of them, or every creak plays twice
            new GameObject("DoorCreak").AddComponent<DoorCreak>();
    }

    void Start()
    {
        // A real recording wins if you add one: put a file named "door_creak" (wav, mp3 or ogg)
        // in a folder called Assets/Resources. Otherwise the generated creaks are used.
        AudioClip real = Resources.Load<AudioClip>("door_creak");
        creaks = real != null ? new[] { real } : new[] { MakeCreak(1), MakeCreak(2), MakeCreak(3) };
    }

    void Update()
    {
        if (Time.time >= nextScan)
        {
            nextScan = Time.time + 2f;       // also finds doors that are built after Play starts
            foreach (HingedDoor door in FindObjectsByType<HingedDoor>())
            {
                if (door.hinge == null || !known.Add(door.hinge)) continue;
                if (slowDoors)
                {
                    float secs = swingSeconds > 0f ? swingSeconds : creaks[0].length;
                    door.speed = Mathf.Abs(door.openAngle) / secs;   // the swing lasts as long as the creak
                }
                if (door.hinge.GetComponent<AudioSource>() != null) continue;

                AudioSource src = door.hinge.gameObject.AddComponent<AudioSource>();
                src.spatialBlend = 1f;       // 3D: louder when you are close
                src.minDistance = 2f;
                src.maxDistance = 18f;
                src.volume = volume;
                src.playOnAwake = false;
                src.loop = false;
                doors.Add(new Tracked { hinge = door.hinge, door = door, source = src, wasOpen = IsOpen(door) });
            }
        }

        // One creak per open and one per close, played from start to end. The sound starts the moment the
        // door's open/closed state changes (not by watching it move), and never restarts while it is playing.
        foreach (Tracked d in doors)
        {
            if (d.hinge == null || d.door == null) continue;
            bool open = IsOpen(d.door);
            if (open == d.wasOpen) continue;
            d.wasOpen = open;
            if (d.source.isPlaying) continue;
            d.source.clip = creaks[Random.Range(0, creaks.Length)];
            d.source.pitch = 1f;
            d.source.Play();
        }
    }

    static readonly System.Reflection.FieldInfo OpenField =
        typeof(HingedDoor).GetField("isOpen", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

    static bool IsOpen(HingedDoor door)
    {
        return OpenField != null && (bool)OpenField.GetValue(door);
    }

    // Rusty hinge: a sawtooth that glides up and down irregularly, pushed through a sweeping resonant filter,
    // chopped by uneven stick-slip pulses, with a low groan underneath and scratchy noise on every slip.
    static AudioClip MakeCreak(int seed)
    {
        float length = 2.6f;
        int n = (int)(Rate * length);
        float[] d = new float[n];
        System.Random rng = new System.Random(seed);
        float so = (float)rng.NextDouble() * 50f;      // different random "shape" for each variant

        float phase = 0f, pulsePhase = 0f, subPhase = 0f, low = 0f, band = 0f, noiseLp = 0f;
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)Rate;

            float drift = Mathf.PerlinNoise(so, t * 1.3f);                 // slow irregular glide, 0..1
            float jitter = Mathf.PerlinNoise(so + 9f, t * 9f);
            float freq = 260f + 520f * drift + 90f * t + 60f * jitter;
            phase += freq / Rate;
            float saw = (phase % 1f) * 2f - 1f;

            pulsePhase += (14f + 22f * Mathf.PerlinNoise(so + 20f, t * 2f)) / Rate;
            float slip = Mathf.Pow(0.5f + 0.5f * Mathf.Sin(2f * Mathf.PI * pulsePhase), 1.5f);

            // resonant band-pass filter that sweeps with the glide: this gives the squealing, wooden tone
            float fc = 700f + 1300f * drift;
            float f = 2f * Mathf.Sin(Mathf.PI * fc / Rate);
            low += f * band;
            float high = saw - low - 0.12f * band;
            band += f * high;

            subPhase += (95f + 25f * drift) / Rate;
            float sub = ((subPhase % 1f) * 2f - 1f) * 0.25f;               // low groan

            float noise = (float)rng.NextDouble() * 2f - 1f;
            noiseLp += (noise - noiseLp) * 0.2f;
            float scratch = (noise - noiseLp) * 0.15f * slip;

            float env = Mathf.Min(1f, t * 6f) * Mathf.Clamp01((length - t) / 0.6f)
                      * (0.55f + 0.45f * Mathf.PerlinNoise(so + 40f, t * 2.5f));

            d[i] = Mathf.Clamp((band * 0.9f * slip + sub * slip * 0.6f + scratch) * env * 0.5f, -1f, 1f);
        }

        AudioClip clip = AudioClip.Create("DoorCreak" + seed, n, 1, Rate, false);
        clip.SetData(d, 0);
        return clip;
    }
}
