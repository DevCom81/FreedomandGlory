using System.Collections.Generic;
using UnityEngine;
[System.Serializable]
public class Inventory
{
    public List<InventoryItem> items = new List<InventoryItem>();

    /// <summary>
    /// Une fois true, un inventaire sans stocks bateau signifie que le joueur les a épuisés (pas une vieille save sans migration).
    /// </summary>
    public bool shipResourcesInitialized;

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

    public void SetQuantity(string id, int amount)
    {
        amount = Mathf.Max(0, amount);
        InventoryItem item = items.Find(i => i.id == id);

        if (amount == 0)
        {
            if (item != null)
                items.Remove(item);
            return;
        }

        if (item != null)
            item.quantity = amount;
        else
            items.Add(new InventoryItem(id, amount));
    }
}