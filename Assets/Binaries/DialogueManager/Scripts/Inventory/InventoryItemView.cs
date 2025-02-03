using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Inventory
{
    public class InventoryItemView : MonoBehaviour
    {
        #region Champs
        [SerializeField] private TMP_Text _itemName;
        [SerializeField] private Image _itemImage;
        [SerializeField] private TMP_Text _itemQuantity;
        private ItemData _itemData;
        #endregion

        #region Accessors
        public ItemData GetItemData() { return _itemData;}
        public void SetItemData(ItemData itemData) {_itemData = itemData;}
        public Image GetItemButton() {return _itemImage;}
        #endregion

        #region Methods
        public void SetItemView()
        {
            _itemName.text = _itemData._itemName;
            _itemImage.sprite = _itemData._itemSprite;
        }

        public void UpdateQuantity(int quantity)
        {
            _itemQuantity.text = quantity.ToString();
        }
        #endregion

    }
}