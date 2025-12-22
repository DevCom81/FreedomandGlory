using System.IO;
using UnityEngine;
using System;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }

    [Header("Data")]
    public Inventory PlayerInventory = new Inventory();

    public event Action OnInventoryChanged;

    private string SavePath =>
        Path.Combine(Application.persistentDataPath, "inventory.json");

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

    public void Save()
    {
        string json = JsonUtility.ToJson(PlayerInventory, true);
        File.WriteAllText(SavePath, json);
        Debug.Log($"[InventoryManager] Saved : {SavePath}");
    }

    public void Load()
    {
        if (!File.Exists(SavePath))
        {
            Debug.Log("[InventoryManager] No save found, empty inventory");
            return;
        }

        string json = File.ReadAllText(SavePath);
        PlayerInventory = JsonUtility.FromJson<Inventory>(json);
        Debug.Log("[InventoryManager] Inventory loaded");
    }

    public void ClearSave()
    {
        PlayerInventory = new Inventory();

        if (File.Exists(SavePath)) File.Delete(SavePath);

        OnInventoryChanged?.Invoke();
    }

}