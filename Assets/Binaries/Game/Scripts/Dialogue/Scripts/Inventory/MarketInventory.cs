using System;
using System.Collections;
using System.Collections.Generic;
using InventoryManagement;
using Quests;
using UnityEngine;

namespace InventoryManagement
{
    [Serializable]
    public class MarketInventoryData
    {
        public SerializableDictionary<string, int> marketItemsId = new SerializableDictionary<string, int>();
    }
    [CreateAssetMenu(fileName = "MarketInventory", menuName = "Inventory/MarketInventory", order = 2)]
    public class MarketInventory : ScriptableObject
    {
        #region Field
        [SerializeField] public MarketInventoryData data;
        public SerializableDictionary<ItemData, int> marketItems = new SerializableDictionary<ItemData, int>();
        [SerializeField] public AvailableItemList availableItemList;
        #endregion
        #region Events
        private void OnValidate()
        {
            data.marketItemsId.Clear();
            foreach(KeyValuePair<ItemData, int> itemIdPair in marketItems)
            {
                data.marketItemsId.Add(itemIdPair.Key.itemId, itemIdPair.Value);
            }
        }
        public void OnLoad()
        {
            marketItems.Clear();
            foreach(KeyValuePair<string, int> itemIdPair in data.marketItemsId)
            {
                marketItems.Add(availableItemList.GetItemDataFromId(itemIdPair.Key), itemIdPair.Value);
            }
        }
        #endregion
        #region Methods
        public void UnlockMarketItem(string itemName)
        {
            foreach(KeyValuePair<ItemData, int> MarketItem in marketItems)
            {
                if (MarketItem.Key.itemName.Equals(itemName))
                {
                    MarketItem.Key.isUnlockedInMarket = true;
                }
            }
        }
        #endregion
    }
}