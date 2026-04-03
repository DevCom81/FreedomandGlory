using UnityEngine;

/// <summary>
/// Identifiants d'inventaire pour les stocks bateau (boulets, planches, eau).
/// Source de vérité persistée dans <see cref="InventoryManager.PlayerInventory"/>.
/// </summary>
public static class ShipResourceIds
{
    public const string Cannonball = "ship_resource_cannonball";
    public const string Plank = "ship_resource_plank";
    public const string Water = "ship_resource_water";

    public static string GetId(ResourceType type)
    {
        switch (type)
        {
            case ResourceType.Cannonball: return Cannonball;
            case ResourceType.Plank: return Plank;
            case ResourceType.WaterBucket: return Water;
            default:
                Debug.LogWarning($"ShipResourceIds: type non supporté {type}");
                return string.Empty;
        }
    }

    public static bool IsShipResourceId(string id)
    {
        return id == Cannonball || id == Plank || id == Water;
    }
}
