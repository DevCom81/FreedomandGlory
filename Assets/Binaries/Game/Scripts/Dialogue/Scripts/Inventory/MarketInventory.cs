using System.Collections;
using System.Collections.Generic;
using InventoryManagement;
using Quests;
using UnityEngine;

namespace InventoryManagement
{
    [CreateAssetMenu(fileName = "MarketInventory", menuName = "Inventory/MarketInventory", order = 2)]
    public class MarketInventory : ScriptableObject
    {
        #region Field
        public SerializableDictionary<ItemData, int> marketItems = new SerializableDictionary<ItemData, int>();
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