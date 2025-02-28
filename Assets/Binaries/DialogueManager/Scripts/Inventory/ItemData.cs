using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace InventoryManagement
{
    [CreateAssetMenu(fileName = "ItemData", menuName = "Inventory/ItemData", order = 0)]
    public class ItemData : ScriptableObject
    {
        #region Champs
        public string itemName;
        public string itemId;
        public int itemPrice;
        public Sprite itemSprite;
        public bool isKey = false;
        public bool isUnlockedInMarket = false;
        #endregion
    }
}