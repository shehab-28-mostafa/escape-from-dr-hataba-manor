using System.Collections;
using UnityEngine;

// Created by Room2Builder. A cage on a pedestal that holds the key until the breaker box is solved.
public class MagLockCase : MonoBehaviour, IEscapeUsable
{
    public GameObject key;
    public Renderer lockLight;
    public Transform plate;

    bool released;

    public void Use()
    {
        if (!released)
            EscapeGame.Instance.Say("A key is held inside by a magnetic lock. Find the power.");
    }

    public void Release()
    {
        if (released) return;
        released = true;

        // The case no longer blocks the view, and the key can be picked up
        BoxCollider block = GetComponent<BoxCollider>();
        if (block != null) block.enabled = false;
        if (key != null)
        {
            BoxCollider kc = key.GetComponent<BoxCollider>();
            if (kc != null) kc.enabled = true;
        }
        if (lockLight != null) lockLight.material.color = new Color(0.1f, 0.85f, 0.2f);
        StartCoroutine(RaisePlate());
    }

    IEnumerator RaisePlate()
    {
        Vector3 start = plate.localPosition;
        Vector3 end = start + Vector3.up * 0.2f;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / 0.7f;
            plate.localPosition = Vector3.Lerp(start, end, t);
            yield return null;
        }
        plate.localPosition = end;
    }
}
