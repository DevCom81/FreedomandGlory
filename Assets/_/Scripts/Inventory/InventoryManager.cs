using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    private const int DefaultStartingShipResource = 40;

    public static InventoryManager Instance { get; private set; }

    public static string InventorySavePath =>
        Path.Combine(Application.persistentDataPath, "Save\\inventory.json");

    [Header("Data")]
    public Inventory PlayerInventory = new Inventory();

    public event Action OnInventoryChanged;

    private string SavePath => InventorySavePath;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null) return;

        var existing = FindFirstObjectByType<InventoryManager>();
        if (existing != null)
        {
            Instance = existing;
            DontDestroyOnLoad(existing.gameObject);
            return;
        }

        var go = new GameObject("InventoryManager");
        Instance = go.AddComponent<InventoryManager>();
        DontDestroyOnLoad(go);
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        Load();
    }

    private bool HasAnyShipResourceWithQuantity()
    {
        if (PlayerInventory?.items == null)
            return false;

        foreach (InventoryItem item in PlayerInventory.items)
        {
            if (item != null && ShipResourceIds.IsShipResourceId(item.id) && item.quantity > 0)
                return true;
        }

        return false;
    }

    public void AddItem(string treasureId, int amount = 1)
    {
        PlayerInventory.Add(treasureId, amount);
        Save();
        OnInventoryChanged?.Invoke();
    }

    public Inventory GetInventory()
    {
        return PlayerInventory;
    }

    public void RemoveTreasure(string treasureId, int amount)
    {
        if (PlayerInventory.RemoveQuantity(treasureId, amount))
        {
            Save();
            OnInventoryChanged?.Invoke();
        }
    }

    public int GetShipResourceQuantity(ResourceType type)
    {
        string id = ShipResourceIds.GetId(type);
        if (string.IsNullOrEmpty(id))
            return 0;

        InventoryItem item = PlayerInventory.items.Find(i => i.id == id);
        return item != null ? item.quantity : 0;
    }

    public void SetShipResourceQuantity(ResourceType type, int amount, bool save = true)
    {
        string id = ShipResourceIds.GetId(type);
        if (string.IsNullOrEmpty(id))
            return;

        PlayerInventory.SetQuantity(id, amount);
        if (amount > 0)
            PlayerInventory.shipResourcesInitialized = true;

        if (save)
        {
            Save();
            OnInventoryChanged?.Invoke();
        }
    }

    public void Save()
    {
        string dir = Path.GetDirectoryName(SavePath);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);

        string json = JsonUtility.ToJson(PlayerInventory, true);
        File.WriteAllText(SavePath, json);
    }

    public void Load()
    {
        if (!File.Exists(SavePath))
        {
            PlayerInventory = new Inventory();
            ApplyDefaultShipResourcesForNewSave();
            PlayerInventory.shipResourcesInitialized = true;
            Save();
            OnInventoryChanged?.Invoke();
            return;
        }

        string json = File.ReadAllText(SavePath);
        PlayerInventory = JsonUtility.FromJson<Inventory>(json) ?? new Inventory();
        if (PlayerInventory.items == null)
            PlayerInventory.items = new List<InventoryItem>();

        if (HasAnyShipResourceWithQuantity())
        {
            if (!PlayerInventory.shipResourcesInitialized)
            {
                PlayerInventory.shipResourcesInitialized = true;
                Save();
            }

            return;
        }

        // Sauvegardes d'avant les stocks bateau, ou tests : pas encore initialisé → appliquer les défauts une fois.
        if (!PlayerInventory.shipResourcesInitialized)
        {
            ApplyDefaultShipResourcesForNewSave();
            PlayerInventory.shipResourcesInitialized = true;
            Save();
            OnInventoryChanged?.Invoke();
        }
    }

    private void ApplyDefaultShipResourcesForNewSave()
    {
        SetShipResourceQuantity(ResourceType.Cannonball, DefaultStartingShipResource, save: false);
        SetShipResourceQuantity(ResourceType.Plank, DefaultStartingShipResource, save: false);
        SetShipResourceQuantity(ResourceType.WaterBucket, DefaultStartingShipResource, save: false);
    }

    public void ClearSave()
    {
        PlayerInventory = new Inventory();

        if (File.Exists(SavePath)) File.Delete(SavePath);

        OnInventoryChanged?.Invoke();
    }

}