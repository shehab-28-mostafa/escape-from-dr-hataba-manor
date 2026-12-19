using UnityEngine;

// Created by Room2Builder. Press E on a switch to flip it between UP and DOWN.
// When the switches match "pattern" (true = UP), the magnetic lock on the key case releases.
public class BreakerBox : MonoBehaviour, IEscapeUsable
{
    public bool[] pattern;
    public Transform[] levers;
    public MagLockCase lockCase;

    public bool[] state;
    public bool solved;

    const float CentreY = 0.35f;   // local height of the middle of each slot
    const float Travel = 0.09f;    // how far a lever moves up or down

    void Start()
    {
        state = new bool[pattern.Length];   // every switch starts DOWN
        for (int i = 0; i < levers.Length; i++) SetLever(i);
    }

    public void Use()
    {
        EscapeGame game = EscapeGame.Instance;
        if (solved)
        {
            game.Say("The breaker box is humming. The switches are locked in place.");
            return;
        }

        // Work out which switch the player is aiming at
        EscapePlayer player = FindAnyObjectByType<EscapePlayer>();
        Camera cam = player != null ? player.GetComponentInChildren<Camera>() : null;
        if (cam == null) return;

        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        if (!Physics.Raycast(ray, out RaycastHit hit, 3.5f)) return;
        if (hit.collider.GetComponentInParent<BreakerBox>() != this) return;

        Vector3 local = transform.InverseTransformPoint(hit.point);
        int best = -1;
        float bestDist = 0.06f;
        for (int i = 0; i < levers.Length; i++)
        {
            float d = Mathf.Abs(local.x - levers[i].localPosition.x);
            if (d < bestDist) { bestDist = d; best = i; }
        }

        if (best < 0)
        {
            game.Say("Aim at one of the four switches.");
            return;
        }

        state[best] = !state[best];
        SetLever(best);
        game.Say("Switch " + (best + 1) + ": " + (state[best] ? "UP" : "DOWN"));

        for (int i = 0; i < pattern.Length; i++)
            if (state[i] != pattern[i]) return;

        solved = true;
        game.Say("Clunk. The magnetic lock on the case switches off.");
        if (lockCase != null) lockCase.Release();
    }

    void SetLever(int i)
    {
        Vector3 p = levers[i].localPosition;
        p.y = CentreY + (state[i] ? Travel : -Travel);
        levers[i].localPosition = p;
    }
}
