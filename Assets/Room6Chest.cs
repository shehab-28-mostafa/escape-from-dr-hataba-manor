using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Room 6 (Storage): the chest with three locks, plus the logic of the three tasks.
// Created by Room6Builder; nothing to add by hand.
//   Task 1 (lock 1): press the colour buttons in the right order
//   Task 2 (lock 2): find the 3 hidden items and put them on the stand
//   Task 3 (lock 3): set the three switches to UP, DOWN, UP
public class Room6Chest : MonoBehaviour, IEscapeUsable
{
    public Renderer[] locks;                 // the 3 lock blocks on the chest front
    public Transform lidHinge;
    public GameObject reward;                // the Master Key inside
    public GameObject[] standItems;          // models shown on the stand as items are placed
    public string[] itemNames = { "Gold Coin", "Silver Gear", "Green Gem" };
    public int[] buttonCode = { 1, 0, 3, 2 };            // Blue, Red, Yellow, Green
    public bool[] leverCode = { true, false, true };     // up, down, up

    static readonly string[] Colors = { "Red", "Blue", "Green", "Yellow" };

    readonly bool[] done = new bool[3];
    readonly List<int> pressed = new List<int>();
    readonly bool[] levers = new bool[3];
    int placed;
    bool opened;

    EscapeGame Game { get { return EscapeGame.Instance; } }

    int DoneCount()
    {
        int c = 0;
        foreach (bool d in done) if (d) c++;
        return c;
    }

    void Finish(int task, string text)
    {
        done[task] = true;
        locks[task].material.color = new Color(0.2f, 0.8f, 0.3f);
        int c = DoneCount();
        Game.Say(text + " A lock on the chest opens (" + c + "/3)." + (c == 3 ? " The chest is free!" : ""));
    }

    // ---- Task 1 ----
    public void PressButton(int i)
    {
        if (done[0]) { Game.Say("The panel is already solved."); return; }

        pressed.Add(i);
        if (pressed.Count < buttonCode.Length)
        {
            Game.Say(Colors[i] + " (" + pressed.Count + "/" + buttonCode.Length + ")");
            return;
        }

        bool ok = true;
        for (int k = 0; k < buttonCode.Length; k++)
            if (pressed[k] != buttonCode[k]) ok = false;
        pressed.Clear();

        if (ok) Finish(0, "The panel chimes.");
        else Game.Say("The panel buzzes and resets.");
    }

    // ---- Task 2 ----
    public void TryPlace()
    {
        if (done[1]) { Game.Say("The stand is already full."); return; }

        int count = 0;
        for (int i = 0; i < itemNames.Length; i++)
        {
            if (!standItems[i].activeSelf && Game.Has(itemNames[i]))
            {
                Game.Remove(itemNames[i]);
                standItems[i].SetActive(true);
                count++;
            }
        }

        if (count == 0) { Game.Say("The stand has 3 slots. You carry nothing that fits."); return; }

        placed += count;
        if (placed >= itemNames.Length) Finish(1, "All three treasures are in place.");
        else Game.Say("Placed " + placed + "/" + itemNames.Length + " treasures.");
    }

    // ---- Task 3 ---- (returns false if the switch must not move)
    public bool SetLever(int i, bool up)
    {
        if (done[2]) { Game.Say("The switches are locked in place."); return false; }

        levers[i] = up;
        bool ok = true;
        for (int k = 0; k < leverCode.Length; k++)
            if (levers[k] != leverCode[k]) ok = false;

        if (ok) Finish(2, "The switch box hums.");
        else Game.Say("Clunk.");
        return true;
    }

    // ---- The chest itself ----
    public void Use()
    {
        if (opened) return;

        int c = DoneCount();
        if (c < 3)
        {
            Game.Say("The chest has three locks. Unlocked: " + c + "/3.");
            return;
        }

        opened = true;
        reward.SetActive(true);
        Game.Say("The chest opens. A golden key lies inside.");
        StartCoroutine(OpenLid());
    }

    IEnumerator OpenLid()
    {
        Quaternion start = lidHinge.localRotation;
        Quaternion end = Quaternion.Euler(90f, 0f, 0f);
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / 1f;
            lidHinge.localRotation = Quaternion.Slerp(start, end, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }
        lidHinge.localRotation = end;
    }
}
