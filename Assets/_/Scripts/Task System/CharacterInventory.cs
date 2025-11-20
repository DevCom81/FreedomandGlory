using UnityEngine;

public class CharacterInventory : MonoBehaviour
{
    public ResourceType heldType = ResourceType.None;
    public ResourceType HeldType => heldType;
    public bool IsHolding => heldType != ResourceType.None;
    public bool Has(ResourceType type) => heldType == type;

    // Attempts to acquire the specified resource type
    public bool Acquire(ResourceType type)
    {
        if (type == ResourceType.None) return false;
        if (heldType == type) return true;

        if (heldType != ResourceType.None)
        {
            ResourceManager.Instance.Return(heldType);
            heldType = ResourceType.None;
        }

        if (ResourceManager.Instance.TryTake(type))
        {
            heldType = type;
            return true;
        }
        return false;
    }

    // Attempts to use the held resource of the specified type
    public bool Use(ResourceType type)
    {
        if (heldType != type) return false;
        heldType = ResourceType.None;
        return true;
    }

    // Drops the held resource back to the resource manager
    public void DropToBoat()
    {
        if (heldType == ResourceType.None) return;
        ResourceManager.Instance.Return(heldType);
        heldType = ResourceType.None;
    }
}