using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Inventory
{
    [CreateAssetMenu(fileName = "ItemData", menuName = "Inventory/ItemData", order = 0)]
    public class ItemData : ScriptableObject
    {
        #region Champs
        public string _itemName;
        public string _itemId;
        public int _itemPrice;
        public Sprite _itemSprite;
        public bool _isKey = false;
        #endregion
    }
}