using System.Collections;
using System.Collections.Generic;
using InventoryManagement;
using Quests;
using UnityEngine;

namespace InventoryManagement
{
    [CreateAssetMenu(fileName = "Inventory", menuName = "Inventory/Inventory", order = 2)]
    public class Inventory : ScriptableObject
    {
        #region Fields
        public SerializableDictionary<ItemData, int> inventoryItems = new SerializableDictionary<ItemData, int>();
        public AvailableItemList availableItemList;
        #endregion
        #region Methods
         public SerializableDictionary<ItemData, int> GetInventoryItems() {return inventoryItems;}
            public void AddItemToInventory(ItemData _item, int _amount = 1) 
            { 
                if (inventoryItems.ContainsKey(_item))
                {
                    inventoryItems[_item]+=_amount;
                }
                else
                {
                    inventoryItems.Add(_item,_amount);
                }
                QuestObserver.Instance.OnInventoryChanged.Invoke();
            }
            public void AddItemToInventory(string _itemId, int _amount = 1) 
            { 
                ItemData itemData = availableItemList.GetItemDataFromId(_itemId);
                AddItemToInventory(itemData, _amount);

            }
            public bool HasInventoryItem(string _itemId)
            {
                foreach(ItemData item in inventoryItems.Keys)
                {
                    if (_itemId.Equals(item.itemId))
                        return true;
                }
                return false;
            }
            public void UseItem(string _itemId, int _amount = 1)
            {
                if (!HasInventoryItem(_itemId))
                    return;
                
                ItemData itemData = GetItemDataById(_itemId);
                if(inventoryItems[itemData] > _amount)
                    inventoryItems[itemData] -= _amount;
                else
                    inventoryItems.Remove(itemData);
                QuestObserver.Instance.OnInventoryChanged.Invoke();

            }
            public void ClearInventory()
            {
                inventoryItems.Clear();
                QuestObserver.Instance.OnInventoryChanged.Invoke();
            }
            public ItemData GetItemDataById(string _itemId)
            {
                foreach(ItemData item in inventoryItems.Keys)
                {
                    if (_itemId.Equals(item.itemId))
                        return item;
                }
                return null;
            }
            public int GetItemAmount(string _itemId)
            {
                foreach(ItemData item in inventoryItems.Keys)
                {
                    if (_itemId.Equals(item.itemId))
                        return inventoryItems[item];
                }
                return 0;
            }
        #endregion
    }
}
