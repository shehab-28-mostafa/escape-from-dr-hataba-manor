using System.Collections;
using UnityEngine;

// The locked drawer of the Room 4 scale puzzle. WeightPlate calls Open() when the scale is balanced.
// The tray slides out along the chest's -x direction (into the room) and the key inside can be picked up.
public class WeightDrawer : MonoBehaviour, IEscapeUsable
{
    public Transform tray;
    public GameObject reward;
    public float slideDistance = 0.4f;

    bool open;

    public void Use()
    {
        EscapeGame.Instance.Say(open
            ? "The drawer is open."
            : "The drawer is locked. Something in this room must release it.");
    }

    public void Open()
    {
        if (open) return;
        open = true;
        if (reward != null) reward.SetActive(true);
        StartCoroutine(Slide());
    }

    IEnumerator Slide()
    {
        Vector3 start = tray.localPosition;
        Vector3 end = start + Vector3.left * slideDistance;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / 1.0f;
            tray.localPosition = Vector3.Lerp(start, end, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }
        tray.localPosition = end;
    }
}
