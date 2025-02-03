using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Inventory
{
    public class MarketItemView : MonoBehaviour
    {
        #region Champs
        [SerializeField] private TMP_Text _itemName;
        [SerializeField] private TMP_Text _itemPrice;
        [SerializeField] private Button _itemButton;
        [SerializeField] private TMP_Text _itemQuantity;
        private ItemData _itemData;
        #endregion

        #region Accessors
        public ItemData GetItemData() { return _itemData;}
        public void SetItemData(ItemData itemData) {_itemData = itemData;}
        public Button GetItemButton() {return _itemButton;}
        #endregion

        #region Methods
        public void SetItemView()
        {
            _itemName.text = _itemData._itemName;
            _itemPrice.text = _itemData._itemPrice.ToString() + "$";
            _itemButton.image.sprite = _itemData._itemSprite;
        }

        public void UpdateQuantity(int quantity)
        {
            _itemQuantity.text = quantity.ToString();
        }
        #endregion

    }
}