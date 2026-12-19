using System.Collections;
using UnityEngine;

// Room 6 (Storage): one press-E component used by the colour buttons, the switches and the item stand.
// Created by Room6Builder; nothing to add by hand.
public class Room6Control : MonoBehaviour, IEscapeUsable
{
    public enum Kind { Button, Lever, Stand }

    public Kind kind;
    public Room6Chest chest;
    public int index;
    public Transform mover;                                   // button: the button itself, lever: its pivot
    public Vector3 pushOffset = new Vector3(0.02f, 0f, 0f);   // how far a button sinks (into the wall)

    bool up;
    bool pushing;
    Vector3 basePos;

    void Start()
    {
        if (kind == Kind.Button) basePos = mover.localPosition;
    }

    public void Use()
    {
        switch (kind)
        {
            case Kind.Button:
                if (!pushing) StartCoroutine(Push());
                chest.PressButton(index);
                break;

            case Kind.Lever:
                if (!chest.SetLever(index, !up)) return;
                up = !up;
                mover.localRotation = Quaternion.Euler(up ? 30f : 150f, 0f, 0f);
                break;

            case Kind.Stand:
                chest.TryPlace();
                break;
        }
    }

    IEnumerator Push()
    {
        pushing = true;
        mover.localPosition = basePos + pushOffset;
        yield return new WaitForSeconds(0.15f);
        mover.localPosition = basePos;
        pushing = false;
    }
}
