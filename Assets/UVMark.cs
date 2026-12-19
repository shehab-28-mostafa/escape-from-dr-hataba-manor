using UnityEngine;

// Hidden marking: its renderers are invisible until the player's flashlight (key F) is switched on,
// pointed at it, close enough and with a clear line of sight. Works without touching EscapePlayer:
// it just reads the "Flashlight" light that EscapePlayer creates on the camera.
public class UVMark : MonoBehaviour
{
    public float maxDistance = 7f;

    Renderer[] parts;
    Light flash;
    Vector3 centre;
    bool shown = true;

    void Start()
    {
        parts = GetComponentsInChildren<Renderer>();
        Bounds b = parts[0].bounds;
        foreach (Renderer r in parts) b.Encapsulate(r.bounds);
        centre = b.center;
        Show(false);
    }

    void Update()
    {
        if (flash == null)
        {
            EscapePlayer p = FindAnyObjectByType<EscapePlayer>();
            if (p != null) flash = p.GetComponentInChildren<Light>(true);
            if (flash == null) return;
        }
        Show(Lit());
    }

    bool Lit()
    {
        if (!flash.enabled) return false;

        Vector3 origin = flash.transform.position;
        Vector3 to = centre - origin;
        float dist = to.magnitude;
        if (dist > Mathf.Min(maxDistance, flash.range)) return false;
        if (Vector3.Angle(flash.transform.forward, to) > flash.spotAngle * 0.45f) return false;
        // Something solid between the light and the marking hides it
        if (Physics.Raycast(origin, to.normalized, dist - 0.03f)) return false;
        return true;
    }

    void Show(bool on)
    {
        if (on == shown) return;
        shown = on;
        foreach (Renderer r in parts) r.enabled = on;
    }
}
