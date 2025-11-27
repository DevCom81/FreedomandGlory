using UnityEngine;
using ResourcePlacement;

// Types of resources available
public enum ResourceType
{
    None,
    Cannonball,
    Plank,
    WaterBucket
}

public class ResourceManager : MonoBehaviour
{
    public static ResourceManager Instance;

    [Header("Stock bateau")]
    public int boatCannonballs = 10;
    public int boatPlanks = 10;
    public int boatWaterBuckets = 10;

    [Header("Limits")]
    public int maxWaterBuckets = 10;

    [Header("Barrel Settings")]
    [SerializeField] private int resourcePerBarrel = 10;

    private void Awake()
    {

        if (Instance == null)
        {
            Instance = this;
            ApplyBarrelBonuses();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Tries to take a resource of the specified type from the boat's stock
    public bool TryTake(ResourceType type)
    {
        switch (type)
        {
            case ResourceType.Cannonball:
                if (boatCannonballs <= 0) return false;
                boatCannonballs--;
                return true;
            case ResourceType.Plank:
                if (boatPlanks <= 0) return false;
                boatPlanks--;
                return true;
            case ResourceType.WaterBucket:
                if (boatWaterBuckets <= 0) return false;
                boatWaterBuckets--;
                return true;
        }
        return false;
    }

    // Returns a resource of the specified type back to the boat's stock
    public void Return(ResourceType type)
    {
        switch (type)
        {
            case ResourceType.Cannonball:
                boatCannonballs++;
                break;
            case ResourceType.Plank:
                boatPlanks++;
                break;
            case ResourceType.WaterBucket:
                AddWaterBuckets(1);
                break;
        }
    }

    // Add ressources to the type of the barrels placed
    private void ApplyBarrelBonuses()
    {
        if (!BarrelPlacementData.saved || BarrelPlacementData.placedBarrels == null)
            return;

        int woodCount = 0;
        int cannonballCount = 0;
        int waterCount = 0;

        foreach (var kvp in BarrelPlacementData.placedBarrels)
        {
            BarrelType type = kvp.Value;
            switch (type)
            {
                case BarrelType.Wood:
                    woodCount++;
                    break;
                case BarrelType.Cannonball:
                    cannonballCount++;
                    break;
                case BarrelType.Water:
                    waterCount++;
                    break;
            }
        }

        boatPlanks += woodCount * resourcePerBarrel;
        boatCannonballs += cannonballCount * resourcePerBarrel;
        boatWaterBuckets += waterCount * resourcePerBarrel;

        maxWaterBuckets = boatWaterBuckets;
    }

    // Add water ressource to the water stock for the pump
    public void AddWaterBuckets(int amount)
    {
        if (amount <= 0) return;

        int before = boatWaterBuckets;
        boatWaterBuckets = Mathf.Min(maxWaterBuckets, boatWaterBuckets + amount);

    }
}