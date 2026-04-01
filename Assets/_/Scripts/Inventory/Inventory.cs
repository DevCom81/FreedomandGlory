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

    public bool RemoveQuantity(string id, int amount)
    {
        if (amount <= 0)
            return false;

        InventoryItem item = items.Find(i => i.id == id);
        if (item == null || item.quantity < amount)
            return false;

        item.quantity -= amount;
        if (item.quantity <= 0)
            items.Remove(item);

        return true;
    }
}