using System.IO;
using UnityEngine;
using System;

public class InventoryManager : MonoBehaviour
{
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
        if (save)
        {
            Save();
            OnInventoryChanged?.Invoke();
        }
    }

    public void Save()
    {
        string json = JsonUtility.ToJson(PlayerInventory, true);
        File.WriteAllText(SavePath, json);
    }

    public void Load()
    {
        if (!File.Exists(SavePath))
        {
            return;
        }

        string json = File.ReadAllText(SavePath);
        PlayerInventory = JsonUtility.FromJson<Inventory>(json);
    }

    public void ClearSave()
    {
        PlayerInventory = new Inventory();

        if (File.Exists(SavePath)) File.Delete(SavePath);

        OnInventoryChanged?.Invoke();
    }

}