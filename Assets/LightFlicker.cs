using UnityEngine;

// Add this to any object that has a Light component (Hall Light, a room light, ...).
// The light flickers around its normal intensity, with occasional short blackouts.
[RequireComponent(typeof(Light))]
public class LightFlicker : MonoBehaviour
{
    [Range(0f, 1f)] public float flickerAmount = 0.4f;    // 0 = steady, 1 = swings all the way to dark
    public float speed = 12f;                              // how fast it flickers
    [Range(0f, 1f)] public float blackoutChance = 0.15f;   // chance per second of a short blackout
    public float blackoutLength = 0.15f;                   // seconds

    Light lamp;
    float baseIntensity;
    float seed;
    float blackoutUntil;

    void Start()
    {
        lamp = GetComponent<Light>();
        baseIntensity = lamp.intensity;        // the intensity you set in the Inspector
        seed = Random.value * 100f;
    }

    void Update()
    {
        if (Time.time < blackoutUntil)
        {
            lamp.intensity = 0f;
            return;
        }
        if (Random.value < blackoutChance * Time.deltaTime)
            blackoutUntil = Time.time + blackoutLength;

        float noise = Mathf.PerlinNoise(seed, Time.time * speed);          // 0..1, smooth random
        lamp.intensity = baseIntensity * (1f - flickerAmount * (1f - noise));
    }
}
