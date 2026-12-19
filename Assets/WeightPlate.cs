using UnityEngine;

// The pressure plate of the Room 4 scale puzzle. Press E on it to put every heavy object you carry onto it.
// When all of "required" are on the plate, the drawer is released.
public class WeightPlate : MonoBehaviour, IEscapeUsable
{
    public string[] required = { "Statue", "Toolbox", "Heavy Book" };
    public GameObject[] visuals;      // shown on the plate once the matching item is placed
    public WeightDrawer drawer;

    bool[] placed;
    int itemsPlaced;

    void Start()
    {
        placed = new bool[required.Length];
        foreach (GameObject v in visuals) v.SetActive(false);
    }

    public void Use()
    {
        EscapeGame game = EscapeGame.Instance;

        if (itemsPlaced >= required.Length)
        {
            game.Say("The scale reads full weight.");
            return;
        }

        int before = itemsPlaced;
        for (int i = 0; i < required.Length; i++)
        {
            if (placed[i] || !game.Has(required[i])) continue;
            game.Remove(required[i]);
            placed[i] = true;
            visuals[i].SetActive(true);
            itemsPlaced++;
        }

        if (itemsPlaced == before)
        {
            game.Say("A pressure plate. It needs heavy objects (" + itemsPlaced + "/" + required.Length + ").");
            return;
        }

        game.Say("Weight on the scale: " + itemsPlaced + "/" + required.Length);
        if (itemsPlaced >= required.Length && drawer != null)
        {
            game.Say("Click. The scale is balanced and the drawer unlocks.");
            drawer.Open();
        }
    }
}
