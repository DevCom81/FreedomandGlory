using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace InventoryManagement
{
    [CreateAssetMenu(fileName = "AvailableItemList", menuName = "Inventory/AvailableItemList", order = 1)]
    public class AvailableItemList : ScriptableObject
    {
        public List<ItemData> _itemList;

        public ItemData GetItemDataFromId(string itemId)
        {
            foreach(ItemData i in _itemList)
            {
                if (i.itemId == itemId)
                    return i;
            }
            return null;
        }
    }
}
