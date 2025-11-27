using System;
using UnityEngine;

public class CharacterInventory
{
    public ResourceType heldType = ResourceType.None;
    public ResourceType HeldType => heldType;
    public bool IsHolding => heldType != ResourceType.None;
    public bool Has(ResourceType type) => heldType == type;

    public event Action<ResourceType> OnResourceChanged;

    // Path to the character resource UI prefab
    private const string RESOURCE_UI_PATH = "UI/CharacterResourceUI";

    // Initializes the character's resource UI
    public void Initialize(Transform transform)
    {
        CharacterResourceUI ui = GameObject.Instantiate(Resources.Load<CharacterResourceUI>(RESOURCE_UI_PATH), transform);
        ui.Initialize(this);
    }

    // Attempts to acquire the specified resource type
    public bool Acquire(ResourceType type)
    {
        if (type == ResourceType.None) return false;
        if (heldType == type) return true;

        if (heldType != ResourceType.None)
        {
            ResourceManager.Instance.Return(heldType);
            heldType = ResourceType.None;
            OnResourceChanged?.Invoke(heldType);
        }

        if (ResourceManager.Instance.TryTake(type))
        {
            heldType = type;
            OnResourceChanged?.Invoke(heldType);
            return true;
        }
        return false;
    }

    // Attempts to use the held resource of the specified type
    public bool Use(ResourceType type)
    {
        if (heldType != type) return false;
        heldType = ResourceType.None;
        OnResourceChanged?.Invoke(heldType);
        return true;
    }

    // Drops the held resource back to the resource manager
    public void DropToBoat()
    {
        if (heldType == ResourceType.None) return;
        ResourceManager.Instance.Return(heldType);
        heldType = ResourceType.None;
        OnResourceChanged?.Invoke(heldType);
    }
}