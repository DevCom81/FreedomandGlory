using System;
using System.IO;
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
    
    [Header("Data")]
    public Resources PlayerResources = new Resources();

    [Header("Stock total bateau Player")]
    public int totalCannonballs;
    public int totalPlanks;
    public int totalWaterBuckets;

    [Header("Stock total bateau Enemy")]
    public int enemyTotalCannonballs = 999;
    public int enemyTotalPlanks = 999;
    public int enemyTotalWaterBuckets = 999;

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
    public int ResourcePerBarrel => Mathf.RoundToInt(resourcePerBarrel * _playerBarrelMultiplier);

    private int _playerCargoCapacityBonus = 0;
    private float _playerBarrelMultiplier = 1f;

    private bool _suppressSaveOnQuit;

    [Serializable]
    private struct PlayerResourceSaveData
    {
        public int totalCannonballs;
        public int totalPlanks;
        public int totalWaterBuckets;
    }

    // RENDU STATIQUE pour permettre la suppression du JSON sans instance
    private static string SavePath => Path.Combine(Application.persistentDataPath, "player_resources.json");

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            LoadPlayerResources();
            ApplyBarrelBonuses();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnApplicationQuit()
    {
        if (!_suppressSaveOnQuit)
            SavePlayerResources();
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

        int playerPerBarrel = Mathf.RoundToInt(resourcePerBarrel * _playerBarrelMultiplier);
        int enemyPerBarrel = resourcePerBarrel;

        usablePlanks = Mathf.Min(woodBarrels * playerPerBarrel, totalPlanks);
        usableCannonballs = Mathf.Min(cannonballBarrels * playerPerBarrel, totalCannonballs);
        usableWaterBuckets = Mathf.Min(waterBarrels * playerPerBarrel, totalWaterBuckets);

        enemyUsablePlanks = Mathf.Min(woodBarrels * enemyPerBarrel, enemyTotalPlanks);
        enemyUsableCannonballs = Mathf.Min(cannonballBarrels * enemyPerBarrel, enemyTotalCannonballs);
        enemyUsableWaterBuckets = Mathf.Min(waterBarrels * enemyPerBarrel, enemyTotalWaterBuckets);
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
                    totalCannonballs = Mathf.Max(0, totalCannonballs - 1);
                    SavePlayerResources();
                    return true;
                case ResourceType.Plank:
                    if (usablePlanks <= 0) return false;
                    usablePlanks--;
                    totalPlanks = Mathf.Max(0, totalPlanks - 1);
                    SavePlayerResources();
                    return true;
                case ResourceType.WaterBucket:
                    if (usableWaterBuckets <= 0) return false;
                    usableWaterBuckets--;
                    totalWaterBuckets = Mathf.Max(0, totalWaterBuckets - 1);
                    SavePlayerResources();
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
                    enemyTotalCannonballs = Mathf.Max(0, enemyTotalCannonballs - 1);
                    return true;
                case ResourceType.Plank:
                    if (enemyUsablePlanks <= 0) return false;
                    enemyUsablePlanks--;
                    enemyTotalPlanks = Mathf.Max(0, enemyTotalPlanks - 1);
                    return true;
                case ResourceType.WaterBucket:
                    if (enemyUsableWaterBuckets <= 0) return false;
                    enemyUsableWaterBuckets--;
                    enemyTotalWaterBuckets = Mathf.Max(0, enemyTotalWaterBuckets - 1);
                    return true;
            }
        }
        return false;
    }

    public void AddResource(ResourceType type, int amount, BoatSide team = BoatSide.Player)
    {
        if (team == BoatSide.Player)
        {
            int playerCap = GetPlayerMaxCapacity();
            switch (type)
            {
                case ResourceType.Cannonball:
                    totalCannonballs = Mathf.Min(playerCap, totalCannonballs + amount);
                    break;
                case ResourceType.Plank:
                    totalPlanks = Mathf.Min(playerCap, totalPlanks + amount);
                    break;
                case ResourceType.WaterBucket:
                    totalWaterBuckets = Mathf.Min(playerCap, totalWaterBuckets + amount);
                    break;
            }
            SavePlayerResources();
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

    private void SavePlayerResources()
    {
        var data = new PlayerResourceSaveData
        {
            totalCannonballs = totalCannonballs,
            totalPlanks = totalPlanks,
            totalWaterBuckets = totalWaterBuckets
        };

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(SavePath, json);
    }

    private void LoadPlayerResources()
    {
        if (!File.Exists(SavePath)) return;

        string json = File.ReadAllText(SavePath);
        var data = JsonUtility.FromJson<PlayerResourceSaveData>(json);

        int playerCap = GetPlayerMaxCapacity();
        totalCannonballs = Mathf.Clamp(data.totalCannonballs, 0, playerCap);
        totalPlanks = Mathf.Clamp(data.totalPlanks, 0, playerCap);
        totalWaterBuckets = Mathf.Clamp(data.totalWaterBuckets, 0, playerCap);
    }

    public static void DeletePlayerSaveFile()
    {
        if (File.Exists(SavePath)) File.Delete(SavePath);
    }

    public void ClearSave()
    {
        totalCannonballs = 0;
        totalPlanks = 0;
        totalWaterBuckets = 0;

        PlayerResources = new Resources();

        DeletePlayerSaveFile();

        _suppressSaveOnQuit = true;
    }

    public void ConfigurePlayerCargoStats(int additionalCapacityPerType, float barrelMultiplier, bool reapplyUsableResources = true)
    {
        _playerCargoCapacityBonus = Mathf.Max(0, additionalCapacityPerType);
        _playerBarrelMultiplier = Mathf.Max(0.1f, barrelMultiplier);

        int playerCap = GetPlayerMaxCapacity();
        totalCannonballs = Mathf.Clamp(totalCannonballs, 0, playerCap);
        totalPlanks = Mathf.Clamp(totalPlanks, 0, playerCap);
        totalWaterBuckets = Mathf.Clamp(totalWaterBuckets, 0, playerCap);

        if (reapplyUsableResources)
            ApplyBarrelBonuses();
    }

    private int GetPlayerMaxCapacity()
    {
        return Mathf.Max(1, maxResourcePerType + _playerCargoCapacityBonus);
    }

}