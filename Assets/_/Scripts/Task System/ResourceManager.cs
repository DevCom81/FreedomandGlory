using UnityEngine;
using ResourcePlacement;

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

    [Header("Stock total bateau Player")]
    public int totalCannonballs;
    public int totalPlanks;
    public int totalWaterBuckets;

    [Header("Stock total bateau Enemy")]
    public int enemyTotalCannonballs = 10;
    public int enemyTotalPlanks = 10;
    public int enemyTotalWaterBuckets = 10;

    [Header("Stock utilisable en bataille Player")]
    public int usableCannonballs;
    public int usablePlanks;
    public int usableWaterBuckets;

    [Header("Stock utilisable en bataille Enemy")]
    public int enemyUsableCannonballs;
    public int enemyUsablePlanks;
    public int enemyUsableWaterBuckets;

    [Header("Limits")]
    public int maxResourcePerType = 999;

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

    public void ApplyBarrelBonuses()
    {
        if (!BarrelPlacementData.saved || BarrelPlacementData.placedBarrels == null)
            return;

        int woodBarrels = 0;
        int cannonballBarrels = 0;
        int waterBarrels = 0;

        foreach (var kvp in BarrelPlacementData.placedBarrels)
        {
            switch (kvp.Value)
            {
                case BarrelType.Wood: woodBarrels++; break;
                case BarrelType.Cannonball: cannonballBarrels++; break;
                case BarrelType.Water: waterBarrels++; break;
            }
        }

        usablePlanks = Mathf.Min(woodBarrels * resourcePerBarrel, totalPlanks);
        usableCannonballs = Mathf.Min(cannonballBarrels * resourcePerBarrel, totalCannonballs);
        usableWaterBuckets = Mathf.Min(waterBarrels * resourcePerBarrel, totalWaterBuckets);

        enemyUsablePlanks = Mathf.Min(woodBarrels * resourcePerBarrel, enemyTotalPlanks);
        enemyUsableCannonballs = Mathf.Min(cannonballBarrels * resourcePerBarrel, enemyTotalCannonballs);
        enemyUsableWaterBuckets = Mathf.Min(waterBarrels * resourcePerBarrel, enemyTotalWaterBuckets);
    }

    public bool TryTake(ResourceType type, BoatSide team = BoatSide.Player)
    {
        if (team == BoatSide.Player)
        {
            switch (type)
            {
                case ResourceType.Cannonball:
                    if (usableCannonballs <= 0) return false;
                    usableCannonballs--;
                    totalCannonballs--;
                    return true;
                case ResourceType.Plank:
                    if (usablePlanks <= 0) return false;
                    usablePlanks--;
                    totalPlanks--;
                    return true;
                case ResourceType.WaterBucket:
                    if (usableWaterBuckets <= 0) return false;
                    usableWaterBuckets--;
                    totalWaterBuckets--;
                    return true;
            }
        }
        else if (team == BoatSide.Enemy)
        {
            switch (type)
            {
                case ResourceType.Cannonball:
                    if (enemyUsableCannonballs <= 0) return false;
                    enemyUsableCannonballs--;
                    enemyTotalCannonballs--;
                    return true;
                case ResourceType.Plank:
                    if (enemyUsablePlanks <= 0) return false;
                    enemyUsablePlanks--;
                    enemyTotalPlanks--;
                    return true;
                case ResourceType.WaterBucket:
                    if (enemyUsableWaterBuckets <= 0) return false;
                    enemyUsableWaterBuckets--;
                    enemyTotalWaterBuckets--;
                    return true;
            }
        }
        return false;
    }

    public void AddResource(ResourceType type, int amount, BoatSide team = BoatSide.Player)
    {
        // Utilise BoatSide pour déterminer la réserve cible
        if (team == BoatSide.Player)
        {
            switch (type)
            {
                case ResourceType.Cannonball:
                    totalCannonballs = Mathf.Min(maxResourcePerType, totalCannonballs + amount);
                    break;
                case ResourceType.Plank:
                    totalPlanks = Mathf.Min(maxResourcePerType, totalPlanks + amount);
                    break;
                case ResourceType.WaterBucket:
                    totalWaterBuckets = Mathf.Min(maxResourcePerType, totalWaterBuckets + amount);
                    break;
            }
        }
        else if (team == BoatSide.Enemy)
        {
            switch (type)
            {
                case ResourceType.Cannonball:
                    enemyTotalCannonballs = Mathf.Min(maxResourcePerType, enemyTotalCannonballs + amount);
                    break;
                case ResourceType.Plank:
                    enemyTotalPlanks = Mathf.Min(maxResourcePerType, enemyTotalPlanks + amount);
                    break;
                case ResourceType.WaterBucket:
                    enemyTotalWaterBuckets = Mathf.Min(maxResourcePerType, enemyTotalWaterBuckets + amount);
                    break;
            }
        }
    }

    public void ResetUsableResources()
    {
        ApplyBarrelBonuses();
    }
}