using UnityEngine;
using ResourcePlacement;
using Fight;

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

    [Header("Stock bateau Player")]
    public int boatCannonballs = 10;
    public int boatPlanks = 10;
    public int boatWaterBuckets = 10;

    [Header("Stock bateau Enemy")]
    [SerializeField] private int enemyBoatCannonballs = 10;
    [SerializeField] private int enemyBoatPlanks = 10;
    [SerializeField] private int enemyBoatWaterBuckets = 10;

    [Header("Limits")]
    public int maxWaterBuckets = 10;
    [SerializeField] private int enemyMaxWaterBuckets = 10;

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
    public bool TryTake(ResourceType type, TeamAffiliation team = TeamAffiliation.Player)
    {
        switch (type)
        {
            case ResourceType.Cannonball:
                if (team == TeamAffiliation.Player)
                {
                    if (boatCannonballs <= 0) return false;
                    boatCannonballs--;
                }
                else
                {
                    if (enemyBoatCannonballs <= 0) return false;
                    enemyBoatCannonballs--;
                }
                return true;
            case ResourceType.Plank:
                if (team == TeamAffiliation.Player)
                {
                    if (boatPlanks <= 0) return false;
                    boatPlanks--;
                }
                else
                {
                    if (enemyBoatPlanks <= 0) return false;
                    enemyBoatPlanks--;
                }
                return true;
            case ResourceType.WaterBucket:
                if (team == TeamAffiliation.Player)
                {
                    if (boatWaterBuckets <= 0) return false;
                    boatWaterBuckets--;
                }
                else
                {
                    if (enemyBoatWaterBuckets <= 0) return false;
                    enemyBoatWaterBuckets--;
                }
                return true;
        }
        return false;
    }

    // Returns a resource of the specified type back to the boat's stock
    public void Return(ResourceType type, TeamAffiliation team = TeamAffiliation.Player)
    {
        switch (type)
        {
            case ResourceType.Cannonball:
                if (team == TeamAffiliation.Player)
                    boatCannonballs++;
                else
                    enemyBoatCannonballs++;
                break;
            case ResourceType.Plank:
                if (team == TeamAffiliation.Player)
                    boatPlanks++;
                else
                    enemyBoatPlanks++;
                break;
            case ResourceType.WaterBucket:
                if (team == TeamAffiliation.Player)
                    AddWaterBuckets(1);
                else
                    AddEnemyWaterBuckets(1);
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
        
        // Initialiser les ressources ennemies avec les mêmes valeurs par défaut
        enemyBoatPlanks = boatPlanks;
        enemyBoatCannonballs = boatCannonballs;
        enemyBoatWaterBuckets = boatWaterBuckets;
        enemyMaxWaterBuckets = maxWaterBuckets;
    }

    // Add water ressource to the water stock for the pump (Player)
    public void AddWaterBuckets(int amount, TeamAffiliation team = TeamAffiliation.Player)
    {
        if (amount <= 0) return;

        if (team == TeamAffiliation.Player)
        {
            boatWaterBuckets = Mathf.Min(maxWaterBuckets, boatWaterBuckets + amount);
        }
        else
        {
            AddEnemyWaterBuckets(amount);
        }
    }

    // Add water ressource to the water stock for the pump (Enemy)
    private void AddEnemyWaterBuckets(int amount)
    {
        if (amount <= 0) return;
        enemyBoatWaterBuckets = Mathf.Min(enemyMaxWaterBuckets, enemyBoatWaterBuckets + amount);
    }
}