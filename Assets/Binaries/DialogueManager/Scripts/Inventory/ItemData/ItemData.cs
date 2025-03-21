using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace InventoryManagement
{
    public enum EItemType
    {
        ALL,
        RESOURCE,
        USABLE,
        SPECIAL
    }
    [CreateAssetMenu(fileName = "ItemData", menuName = "Inventory/ItemData", order = 0)]
    public class ItemData : ScriptableObject
    {
        #region Champs
        public string itemName;
        public string itemId;
        public int price;
        public Sprite sprite;
        public EItemType type;
        public bool isKey = false;
        public bool isUnlockedInMarket = false;
        #endregion
    }
}