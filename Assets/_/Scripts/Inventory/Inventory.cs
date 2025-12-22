using System.Collections.Generic;
using System.IO;
using UnityEngine;

[System.Serializable]
public class Inventory
{
    public List<InventoryItem> items = new List<InventoryItem>();

    public void Add(string id, int amount = 1)
    {
        InventoryItem item = items.Find(i => i.id == id);

        if (item != null)
            item.quantity += amount;
        else
            items.Add(new InventoryItem(id, amount));
    }
}