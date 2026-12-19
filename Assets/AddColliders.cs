using UnityEngine;

// Put this on the EscapeHouse object. When the game starts it gives every part of the imported
// house model a collider, so you cannot walk through walls or fall through the floor.
// Cubes and cylinders built by DoorBuilder / Room1Builder / PickupItem look after their own
// colliders, so they are skipped.
public class AddColliders : MonoBehaviour
{
    void Awake()
    {
        foreach (MeshFilter part in GetComponentsInChildren<MeshFilter>())
        {
            Mesh mesh = part.sharedMesh;
            if (mesh == null) continue;

            string n = mesh.name;
            if (n == "Cube" || n == "Cylinder" || n == "Sphere" || n == "Capsule" || n == "Quad" || n == "Plane")
                continue;

            if (part.GetComponent<Collider>() == null)
                part.gameObject.AddComponent<MeshCollider>();
        }
    }
}
