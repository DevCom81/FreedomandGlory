using System;
using System.IO;
using UnityEngine;
using ResourcePlacement;

public enum ResourceType
{
    None,
    Cannonball,
    Plank,
    WaterBucket,
    TravelResources
}

[DefaultExecutionOrder(-100)]
public class ResourceManager : MonoBehaviour
{
    public static ResourceManager Instance;

    [Header("Data")]
    public Resources PlayerResources = new Resources();

    [Header("Stock total bateau Player (miroir inventaire)")]
    [Tooltip("Synchronisés depuis InventoryManager (ShipResourceIds). Ne pas modifier à la main.")]
    public int totalCannonballs;
    public int totalPlanks;
    public int totalWaterBuckets;
    public int totalTravelResources;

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

    [Header("Démarrage (si inventaire sans entrées ressources bateau)")]
    [SerializeField] private int startingCannonballs;
    [SerializeField] private int startingPlanks;
    [SerializeField] private int startingWaterBuckets;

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

    private static string LegacyPlayerResourcesPath =>
        Path.Combine(Application.persistentDataPath, "player_resources.json");

    /// <summary>
    /// Garantit une instance avant tout <see cref="MonoBehaviour.Start"/> (ex. chargement async où
    /// l’ordre par rapport à <see cref="RuntimeInitializeLoadType.AfterSceneLoad"/> peut poser problème).
    /// </summary>
    public static void EnsureExists()
    {
        EnsureInstanceCreated();
    }

    /// <summary>AfterSceneLoad : InventoryManager (BeforeSceneLoad) est déjà initialisé.</summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        EnsureInstanceCreated();
    }

    private static void EnsureInstanceCreated()
    {
        if (Instance != null)
            return;

        ResourceManager existing = FindFirstObjectByType<ResourceManager>();
        if (existing != null)
            return;

        GameObject go = new GameObject("ResourceManager");
        go.AddComponent<ResourceManager>();
        DontDestroyOnLoad(go);
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            // Ne pas Destroy(gameObject) : ResourceManager est souvent sur le même objet que
            // BarrelPlacementManager (PlaceObject) — sinon toute la logique de placement est détruite.
            Destroy(this);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (InventoryManager.Instance != null)
            InitializePlayerResourcesFromInventory();
        else
            Debug.LogWarning("ResourceManager : InventoryManager absent — stocks bateau non initialisés.");
    }

    private void InitializePlayerResourcesFromInventory()
    {
        MigrateLegacyPlayerResourcesJson();
        SeedShipResourcesIfNeeded();
        SyncPlayerTotalsFromInventory();
        ApplyBarrelBonuses();
    }

    private void MigrateLegacyPlayerResourcesJson()
    {
        if (!File.Exists(LegacyPlayerResourcesPath))
            return;

        if (InventoryManager.Instance == null)
            return;

        if (HasAnyShipResourceInventoryEntry())
        {
            try { File.Delete(LegacyPlayerResourcesPath); }
            catch (IOException) { /* ignore */ }
            return;
        }

        try
        {
            string json = File.ReadAllText(LegacyPlayerResourcesPath);
            PlayerResourceSaveData data = JsonUtility.FromJson<PlayerResourceSaveData>(json);
            int cap = GetPlayerMaxCapacity();

            InventoryManager.Instance.SetShipResourceQuantity(ResourceType.Cannonball, Mathf.Clamp(data.totalCannonballs, 0, cap), save: false);
            InventoryManager.Instance.SetShipResourceQuantity(ResourceType.Plank, Mathf.Clamp(data.totalPlanks, 0, cap), save: false);
            InventoryManager.Instance.SetShipResourceQuantity(ResourceType.WaterBucket, Mathf.Clamp(data.totalWaterBuckets, 0, cap), save: true);
        }
        finally
        {
            try { File.Delete(LegacyPlayerResourcesPath); }
            catch (IOException) { /* ignore */ }
        }
    }

    private bool HasAnyShipResourceInventoryEntry()
    {
        foreach (InventoryItem item in InventoryManager.Instance.PlayerInventory.items)
        {
            if (item != null && ShipResourceIds.IsShipResourceId(item.id) && item.quantity > 0)
                return true;
        }

        return false;
    }

    private void SeedShipResourcesIfNeeded()
    {
        if (HasAnyShipResourceInventoryEntry())
            return;

        // Sauvegarde déjà présente mais stocks bateau vides = le joueur a tout utilisé, pas une nouvelle partie.
        if (File.Exists(InventoryManager.InventorySavePath))
            return;

        if (startingCannonballs <= 0 && startingPlanks <= 0 && startingWaterBuckets <= 0)
            return;

        int cap = GetPlayerMaxCapacity();
        InventoryManager.Instance.SetShipResourceQuantity(ResourceType.Cannonball, Mathf.Clamp(startingCannonballs, 0, cap), save: false);
        InventoryManager.Instance.SetShipResourceQuantity(ResourceType.Plank, Mathf.Clamp(startingPlanks, 0, cap), save: false);
        InventoryManager.Instance.SetShipResourceQuantity(ResourceType.WaterBucket, Mathf.Clamp(startingWaterBuckets, 0, cap), save: true);
    }

    public void SyncPlayerTotalsFromInventory()
    {
        if (InventoryManager.Instance == null)
        {
            totalCannonballs = 0;
            totalPlanks = 0;
            totalWaterBuckets = 0;
            return;
        }

        totalCannonballs = InventoryManager.Instance.GetShipResourceQuantity(ResourceType.Cannonball);
        totalPlanks = InventoryManager.Instance.GetShipResourceQuantity(ResourceType.Plank);
        totalWaterBuckets = InventoryManager.Instance.GetShipResourceQuantity(ResourceType.WaterBucket);
    }

    private void OnApplicationQuit()
    {
        if (!_suppressSaveOnQuit)
            InventoryManager.Instance?.Save();
    }

    public void ApplyBarrelBonuses()
    {
        // Pas de placement enregistré (ex. BattleTest direct) : tout le stock inventaire est utilisable.
        if (!BarrelPlacementData.saved)
        {
            usablePlanks = totalPlanks;
            usableCannonballs = totalCannonballs;
            usableWaterBuckets = totalWaterBuckets;
            enemyUsablePlanks = enemyTotalPlanks;
            enemyUsableCannonballs = enemyTotalCannonballs;
            enemyUsableWaterBuckets = enemyTotalWaterBuckets;
            return;
        }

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
            if (InventoryManager.Instance == null)
                return false;

            switch (type)
            {
                case ResourceType.Cannonball:
                    if (usableCannonballs <= 0)
                        return false;
                    if (!InventoryManager.Instance.PlayerInventory.RemoveQuantity(ShipResourceIds.Cannonball, 1))
                        return false;
                    InventoryManager.Instance.Save();
                    SyncPlayerTotalsFromInventory();
                    ApplyBarrelBonuses();
                    return true;
                case ResourceType.Plank:
                    if (usablePlanks <= 0)
                        return false;
                    if (!InventoryManager.Instance.PlayerInventory.RemoveQuantity(ShipResourceIds.Plank, 1))
                        return false;
                    InventoryManager.Instance.Save();
                    SyncPlayerTotalsFromInventory();
                    ApplyBarrelBonuses();
                    return true;
                case ResourceType.WaterBucket:
                    if (usableWaterBuckets <= 0)
                        return false;
                    if (!InventoryManager.Instance.PlayerInventory.RemoveQuantity(ShipResourceIds.Water, 1))
                        return false;
                    InventoryManager.Instance.Save();
                    SyncPlayerTotalsFromInventory();
                    ApplyBarrelBonuses();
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
            if (InventoryManager.Instance == null || amount <= 0)
                return;

            int cap = GetPlayerMaxCapacity();
            int current = InventoryManager.Instance.GetShipResourceQuantity(type);
            int newTotal = Mathf.Min(cap, current + amount);

            InventoryManager.Instance.SetShipResourceQuantity(type, newTotal, save: true);
            SyncPlayerTotalsFromInventory();
            ApplyBarrelBonuses();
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

    public void AddTravelResource(int amount)
    {
        totalTravelResources = Mathf.Min(maxResourcePerType, totalTravelResources + amount);
    }

    public bool ConsumeTravelResource(int amount)
    {
        if (totalTravelResources < amount)
            return false;

        totalTravelResources -= amount;
        return true;
    }

    public static void DeletePlayerSaveFile()
    {
        if (File.Exists(LegacyPlayerResourcesPath))
            File.Delete(LegacyPlayerResourcesPath);
    }

    public void ClearSave()
    {
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.SetShipResourceQuantity(ResourceType.Cannonball, 0, save: false);
            InventoryManager.Instance.SetShipResourceQuantity(ResourceType.Plank, 0, save: false);
            InventoryManager.Instance.SetShipResourceQuantity(ResourceType.WaterBucket, 0, save: true);
        }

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

        if (InventoryManager.Instance != null)
        {
            foreach (ResourceType t in new[] { ResourceType.Cannonball, ResourceType.Plank, ResourceType.WaterBucket })
            {
                int q = InventoryManager.Instance.GetShipResourceQuantity(t);
                if (q > playerCap)
                    InventoryManager.Instance.SetShipResourceQuantity(t, playerCap, save: false);
            }

            InventoryManager.Instance.Save();
        }

        SyncPlayerTotalsFromInventory();

        if (reapplyUsableResources)
            ApplyBarrelBonuses();
    }

    public int GetPlayerMaxCapacity()
    {
        return Mathf.Max(1, maxResourcePerType + _playerCargoCapacityBonus);
    }
}
