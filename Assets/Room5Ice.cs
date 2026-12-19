using System.Collections;
using UnityEngine;

// Room 5 (Bedroom): the key frozen in ice. Created by Room5Builder; nothing to add by hand.
// Press E on the ice while carrying "requiredItem" (the hairdryer): the ice melts, a puddle grows,
// then the key drops out and can be picked up.
public class Room5Ice : MonoBehaviour, IEscapeUsable
{
    public string requiredItem = "Hairdryer";
    public Transform key;        // the key trapped inside (a sibling of this object)
    public Transform iceBlock;   // the ice cube (child of this object)
    public Transform puddle;     // the water that grows while melting
    public Vector3 keyRest;      // where the key lies when it has dropped (same space as the key's local position)
    public float meltTime = 5f;

    bool melting;

    public void Use()
    {
        if (melting) return;
        EscapeGame game = EscapeGame.Instance;

        if (!game.Has(requiredItem))
        {
            game.Say("The key is frozen inside solid ice. You need something hot.");
            return;
        }

        melting = true;
        iceBlock.GetComponent<Collider>().enabled = false;
        game.Say("You use the " + requiredItem + ". The ice starts to melt...");
        PlayHiss();
        StartCoroutine(Melt());
    }

    IEnumerator Melt()
    {
        Vector3 puddleFull = puddle.localScale;
        puddle.localScale = new Vector3(0f, puddleFull.y, 0f);
        puddle.gameObject.SetActive(true);

        float keyStartY = key.localPosition.y;
        Quaternion rotStart = key.localRotation;
        Quaternion rotEnd = Quaternion.Euler(0f, 30f, 0f);
        float fallSpeed = 0f;
        float t = 0f;
        bool landed = false;

        while (t < 1f || !landed)
        {
            float dt = Time.deltaTime;

            if (t < 1f)
            {
                t = Mathf.Min(1f, t + dt / meltTime);
                float s = 1f - t;
                float side = Mathf.Lerp(0.6f, 1f, s);
                transform.localScale = new Vector3(side, s, side);
                puddle.localScale = new Vector3(puddleFull.x * t, puddleFull.y, puddleFull.z * t);
            }

            // The key lets go once the ice has sunk below it
            if (t > 0.45f && !landed)
            {
                fallSpeed += 9.8f * dt;
                Vector3 p = key.localPosition;
                p.y = Mathf.Max(keyRest.y, p.y - fallSpeed * dt);
                key.localPosition = p;
                key.localRotation = Quaternion.Slerp(rotStart, rotEnd, Mathf.InverseLerp(keyStartY, keyRest.y, p.y));

                if (p.y <= keyRest.y)
                {
                    landed = true;
                    key.GetComponent<Collider>().enabled = true;   // now it can be picked up
                    EscapeGame.Instance.Say("The key dropped out of the ice!");
                }
            }
            yield return null;
        }

        iceBlock.gameObject.SetActive(false);
    }

    // A soft hissing sound made in code (no audio file needed)
    void PlayHiss()
    {
        int rate = 22050;
        int n = (int)(rate * meltTime);
        float[] data = new float[n];
        System.Random rng = new System.Random(5);
        float low = 0f;
        for (int i = 0; i < n; i++)
        {
            float fadeIn = Mathf.Clamp01(i / (rate * 0.3f));
            float fadeOut = Mathf.Clamp01((n - i) / (rate * 0.8f));
            low += ((float)rng.NextDouble() * 2f - 1f - low) * 0.35f;
            data[i] = low * 0.5f * Mathf.Min(fadeIn, fadeOut);
        }
        AudioClip clip = AudioClip.Create("Room5Hiss", n, 1, rate, false);
        clip.SetData(data, 0);
        AudioSource.PlayClipAtPoint(clip, transform.position, 0.6f);
    }
}
