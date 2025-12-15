using System.Collections.Generic;
using System.IO;
using UnityEngine;

[System.Serializable]
public class Inventory
{
    public List<InventoryItem> items = new List<InventoryItem>();

    private string saveFile => Path.Combine(Application.persistentDataPath, "inventory.json");

    public void AddItem(string id, int quantity = 1)
    {
        InventoryItem existing = items.Find(i => i.id == id);
        if (existing != null)
        {
            existing.quantity += quantity;
        }
        else
        {
            items.Add(new InventoryItem(id, quantity));
        }
    }

    public void Save()
    {
        string json = JsonUtility.ToJson(this, true);
        File.WriteAllText(saveFile, json);
        Debug.Log($"[Inventory] Sauvegarde : {saveFile}");
    }

    public void Load()
    {
        if (File.Exists(saveFile))
        {
            string json = File.ReadAllText(saveFile);
            JsonUtility.FromJsonOverwrite(json, this);
            Debug.Log("[Inventory] Inventaire chargé");
        }
        else
        {
            Debug.Log("[Inventory] Aucun fichier trouvé, inventaire vide");
        }
    }
}
