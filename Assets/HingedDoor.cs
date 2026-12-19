using System.Collections;
using UnityEngine;

// Created by DoorBuilder. doorNumber 1-6 are the room doors, isExit is the front door.
public class HingedDoor : MonoBehaviour, IEscapeUsable
{
    public Transform hinge;
    public float openAngle = 90f;
    public float speed = 150f;      // degrees per second
    public int doorNumber;          // which key opens it: "Key <doorNumber>"
    public bool isExit;             // the exit needs every room door unlocked first
    public string requiredItem = "";   // if set, this item opens it instead of "Key <doorNumber>" (used by the cabinet)
    public string lockName = "";       // name used in messages when requiredItem is set

    bool unlocked;
    bool isOpen;
    Coroutine moving;
    Quaternion closedRotation;

    void Start()
    {
        closedRotation = hinge.localRotation;
    }

    public void Use()
    {
        EscapeGame game = EscapeGame.Instance;

        if (!unlocked)
        {
            if (isExit)
            {
                if (game.UnlockedCount < EscapeGame.RoomDoorCount)
                {
                    game.Say("The exit is sealed. Unlock every room first (" +
                             game.UnlockedCount + "/" + EscapeGame.RoomDoorCount + ").");
                    return;
                }
                unlocked = true;
                game.Say("The exit unlocks!");
            }
            else
            {
                bool custom = requiredItem != "";
                string key = custom ? requiredItem : "Key " + doorNumber;
                string who = custom ? lockName : "Door " + doorNumber;
                if (!game.Has(key))
                {
                    game.Say(who + " is locked. It needs " + (custom ? "the " : "") + key + ".");
                    return;
                }
                game.Remove(key);
                if (!custom) game.MarkUnlocked(doorNumber);
                unlocked = true;
                game.Say(who + " unlocked.");
            }
        }

        if (moving != null) return; 

        isOpen = !isOpen;
        if (moving != null) StopCoroutine(moving);
        moving = StartCoroutine(Swing());

        if (isExit && isOpen) game.Win();
    }

    IEnumerator Swing()
    {
        Quaternion target = isOpen
            ? closedRotation * Quaternion.Euler(0f, openAngle, 0f)
            : closedRotation;

        while (Quaternion.Angle(hinge.localRotation, target) > 0.1f)
        {
            hinge.localRotation = Quaternion.RotateTowards(
                hinge.localRotation, target, speed * Time.deltaTime);
            yield return null;
        }
        hinge.localRotation = target;
        moving = null;
    }
}
