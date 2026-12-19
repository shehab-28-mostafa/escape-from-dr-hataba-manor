using UnityEngine;

// Anything with this script (and a collider) can be picked up by pressing E.
// The item goes into your inventory under "itemName".
public class PickupItem : MonoBehaviour, IEscapeUsable
{
    public string itemName = "Key 1";

    public void Use()
    {
        EscapeGame.Instance.Add(itemName);
        EscapeGame.Instance.Say("Picked up: " + itemName);
        Destroy(gameObject);
    }

    // Builds a small gold key out of cubes. Works in the editor and in play mode.
    public static GameObject MakeKey(int number, Transform parent, Vector3 localPosition)
    {
        GameObject key = new GameObject("Key_" + number);
        key.transform.SetParent(parent, false);
        key.transform.localPosition = localPosition;
        key.transform.localRotation = Quaternion.Euler(0f, 30f, 0f);

        Material gold = null;
        gold = AddPart(key.transform, "Shaft", new Vector3(0f, 0f, 0f), new Vector3(0.30f, 0.04f, 0.05f), gold);
        gold = AddPart(key.transform, "Head", new Vector3(-0.19f, 0f, 0f), new Vector3(0.12f, 0.04f, 0.12f), gold);
        gold = AddPart(key.transform, "Tooth1", new Vector3(0.10f, 0f, -0.05f), new Vector3(0.04f, 0.04f, 0.06f), gold);
        AddPart(key.transform, "Tooth2", new Vector3(0.05f, 0f, -0.05f), new Vector3(0.04f, 0.04f, 0.06f), gold);

        // One bigger trigger box so the key is easy to aim at and does not block you
        BoxCollider hit = key.AddComponent<BoxCollider>();
        hit.isTrigger = true;
        hit.size = new Vector3(0.5f, 0.2f, 0.3f);

        key.AddComponent<PickupItem>().itemName = "Key " + number;
        return key;
    }

    static Material AddPart(Transform parent, string partName, Vector3 pos, Vector3 size, Material gold)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = partName;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = pos;
        part.transform.localScale = size;

        Collider c = part.GetComponent<Collider>();
        if (Application.isPlaying) Destroy(c); else DestroyImmediate(c);

        Renderer r = part.GetComponent<Renderer>();
        if (gold == null)
        {
            gold = new Material(r.sharedMaterial);
            gold.color = new Color(1f, 0.78f, 0.1f);
        }
        r.sharedMaterial = gold;
        return gold;
    }
}
