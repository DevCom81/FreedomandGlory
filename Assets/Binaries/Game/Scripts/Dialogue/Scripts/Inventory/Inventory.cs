using System;
using System.Collections;
using System.Collections.Generic;
using InventoryManagement;
using Quests;
using UnityEngine;
using UnityEngine.Rendering;

namespace InventoryManagement
{
    [Serializable]
    public class InventoryData
    {
        public SerializableDictionary<string, int> inventoryItemsId = new SerializableDictionary<string, int>();
    }
    [CreateAssetMenu(fileName = "Inventory", menuName = "Inventory/Inventory", order = 2)]
    public class Inventory : ScriptableObject
    {
        #region Fields
        [SerializeField] public InventoryData data;
        public SerializableDictionary<ItemData, int> inventoryItems = new SerializableDictionary<ItemData, int>();
        public AvailableItemList availableItemList;
        #endregion

        #region Events
        private void OnValidate()
        {
            SetData();
        }
        private void SetData()
        {
            data.inventoryItemsId.Clear();
            foreach(KeyValuePair<ItemData, int> itemIdPair in inventoryItems)
            {
                data.inventoryItemsId.Add(itemIdPair.Key.itemId, itemIdPair.Value);
            }
        }
        public void OnLoad()
        {
            inventoryItems.Clear();
            foreach(KeyValuePair<string, int> itemIdPair in data.inventoryItemsId)
            {
                inventoryItems.Add(availableItemList.GetItemDataFromId(itemIdPair.Key), itemIdPair.Value);
            }
        }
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
                SetData();
                QuestObserver.Instance.OnInventoryChanged.Invoke();
            }
            public void AddItemToInventory(string _itemId, int _amount = 1) 
            { 
                ItemData itemData = availableItemList.GetItemDataFromId(_itemId);
                AddItemToInventory(itemData, _amount);
                SetData();
                QuestObserver.Instance.OnInventoryChanged.Invoke();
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
                    SetData();
                QuestObserver.Instance.OnInventoryChanged.Invoke();

            }
            public void ClearInventory()
            {
                inventoryItems.Clear();
                SetData();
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
