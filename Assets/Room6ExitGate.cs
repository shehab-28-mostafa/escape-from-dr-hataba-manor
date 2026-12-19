using UnityEngine;

// Makes the EXIT need the Master Key from the Room 6 chest, in addition to all 6 room doors being unlocked.
// Nothing to add by hand: it creates itself when you press Play.
// It is an invisible trigger box just inside the front door. Press E on the door without the key and you get
// a message. With the key (and all 6 rooms unlocked) the key is used up, the box disappears,
// and the door then opens as normal.
public class Room6ExitGate : MonoBehaviour, IEscapeUsable
{
    public string requiredItem = "Master Key";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        GameObject g = new GameObject("Room6ExitGate");
        g.transform.position = new Vector3(0f, 1.2f, -11.7f);      // hall side of the exit door (house coordinates)
        BoxCollider box = g.AddComponent<BoxCollider>();
        box.isTrigger = true;                                       // never blocks walking
        box.size = new Vector3(1.6f, 2.4f, 0.2f);
        g.AddComponent<Room6ExitGate>();
    }

    public void Use()
    {
        EscapeGame game = EscapeGame.Instance;

        if (game.UnlockedCount < EscapeGame.RoomDoorCount)
        {
            game.Say("The exit is sealed. Unlock every room first (" +
                     game.UnlockedCount + "/" + EscapeGame.RoomDoorCount + ").");
            return;
        }
        if (!game.Has(requiredItem))
        {
            game.Say("The exit is locked. It needs the " + requiredItem + " from the last room.");
            return;
        }

        game.Remove(requiredItem);
        game.Say("The " + requiredItem + " fits! The exit is unlocked.");
        Destroy(gameObject);
    }
}
