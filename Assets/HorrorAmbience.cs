using UnityEngine;

// Horror-movie atmosphere. Nothing to add by hand: it creates itself when you press Play.
//  - a dark, dissonant drone that loops forever
//  - every 12 to 35 seconds, a random scare sound: distant thump, howling wind, or a metal scrape
// All sounds are generated in code, so no audio files are needed.
public class HorrorAmbience : MonoBehaviour
{
    public float droneVolume = 0.35f;
    public float scareVolume = 0.7f;
    public float minDelay = 12f;
    public float maxDelay = 35f;

    const int Rate = 22050;

    AudioSource drone;
    AudioSource scare;
    AudioClip[] scares;
    float nextScare;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        new GameObject("HorrorAmbience").AddComponent<HorrorAmbience>();
    }

    void Start()
    {
        drone = gameObject.AddComponent<AudioSource>();
        drone.clip = MakeDrone();
        drone.loop = true;
        drone.volume = droneVolume;
        drone.spatialBlend = 0f;
        drone.Play();

        scare = gameObject.AddComponent<AudioSource>();
        scare.spatialBlend = 0f;
        scares = new[] { MakeThump(), MakeWind(), MakeScrape() };

        nextScare = Time.time + Random.Range(minDelay, maxDelay);
    }

    void Update()
    {
        if (Time.time < nextScare) return;
        nextScare = Time.time + Random.Range(minDelay, maxDelay);

        scare.panStereo = Random.Range(-0.8f, 0.8f);     // comes from the left or the right
        scare.pitch = Random.Range(0.8f, 1.1f);
        scare.PlayOneShot(scares[Random.Range(0, scares.Length)], scareVolume * Random.Range(0.6f, 1f));
    }

    // 16 seconds, built from tones that fit the loop length exactly, so it repeats with no click
    static AudioClip MakeDrone()
    {
        int n = Rate * 16;
        float[] d = new float[n];
        float two = 2f * Mathf.PI;
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)Rate;
            float lfo1 = 0.65f + 0.35f * Mathf.Sin(two * t * (2f / 16f));
            float lfo2 = 0.60f + 0.40f * Mathf.Sin(two * t * (3f / 16f) + 1f);
            float s = Mathf.Sin(two * 55f * t) * 0.50f
                    + Mathf.Sin(two * 55.5f * t) * 0.40f                // beats slowly against 55 Hz
                    + Mathf.Sin(two * 82.5f * t) * 0.25f * lfo1
                    + Mathf.Sin(two * 78f * t) * 0.18f * lfo2           // dissonant interval
                    + Mathf.Sin(two * 110.25f * t) * 0.12f * lfo1;
            d[i] = s * 0.35f;
        }
        return Clip("Drone", d);
    }

    // A heavy dull knock, like something falling in another room
    static AudioClip MakeThump()
    {
        int n = (int)(Rate * 1.4f);
        float[] d = new float[n];
        System.Random rng = new System.Random(11);
        float phase = 0f, low = 0f;
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)Rate;
            phase += (35f + 55f * Mathf.Exp(-t * 6f)) / Rate;
            float body = Mathf.Sin(2f * Mathf.PI * phase) * Mathf.Exp(-t * 4f);
            low += (((float)rng.NextDouble() * 2f - 1f) - low) * 0.05f;
            d[i] = (body * 0.9f + low * Mathf.Exp(-t * 25f) * 2f) * 0.8f;
        }
        return Clip("Thump", d);
    }

    // Wind howling through gaps: noise whose filter sweeps up and down
    static AudioClip MakeWind()
    {
        float length = 5f;
        int n = (int)(Rate * length);
        float[] d = new float[n];
        System.Random rng = new System.Random(5);
        float low = 0f, low2 = 0f;
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)Rate;
            float cutoff = 0.015f + 0.05f * (0.5f + 0.5f * Mathf.Sin(t * 1.7f)) * (0.6f + 0.4f * Mathf.Sin(t * 4.1f));
            low += (((float)rng.NextDouble() * 2f - 1f) - low) * cutoff;
            low2 += (low - low2) * cutoff;                              // second pass = smoother, more tonal
            float env = Mathf.Pow(Mathf.Sin(Mathf.PI * t / length), 2f);
            d[i] = low2 * env * 7f;
        }
        return Clip("Wind", d);
    }

    // A long rusty scrape, like furniture dragged across the floor upstairs
    static AudioClip MakeScrape()
    {
        float length = 1.8f;
        int n = (int)(Rate * length);
        float[] d = new float[n];
        System.Random rng = new System.Random(9);
        float low = 0f, phase = 0f;
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)Rate;
            float noise = (float)rng.NextDouble() * 2f - 1f;
            low += (noise - low) * 0.12f;
            float rough = noise - low;                                  // high-passed noise = scratchy
            phase += (600f + 500f * Mathf.Sin(t * 3f)) / Rate;
            float whine = Mathf.Sin(2f * Mathf.PI * phase) * 0.25f;
            float pulse = 0.5f + 0.5f * Mathf.Sin(t * 22f);
            float env = Mathf.Min(1f, t * 8f) * Mathf.Clamp01((length - t) / 0.5f);
            d[i] = (rough * 0.5f + whine) * pulse * env * 0.5f;
        }
        return Clip("Scrape", d);
    }

    static AudioClip Clip(string name, float[] data)
    {
        AudioClip clip = AudioClip.Create(name, data.Length, 1, Rate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
