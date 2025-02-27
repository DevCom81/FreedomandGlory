using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace InventoryManagement
{
    public class MarketItemView : MonoBehaviour
    {
        #region Champs
        [SerializeField] private TMP_Text itemName;
        [SerializeField] private TMP_Text itemPrice;
        [SerializeField] private TMP_Text itemQuantity;
        [SerializeField] private Button itemButton;
        private ItemData itemData;
        #endregion

        #region Accessors
        public ItemData GetItemData() { return itemData;}
        public void SetItemData(ItemData _itemData) { itemData = _itemData;}
        public Button GetItemButton() {return itemButton;}
        #endregion

        #region Methods
        public void Init()
        {
            itemName.text = itemData.itemName;
            itemPrice.text = itemData.itemPrice.ToString() + "$";
            itemButton.image.sprite = itemData.itemSprite;
        }

        public void UpdateQuantity(int _quantity)
        {
            itemQuantity.text = _quantity.ToString();
        }
        #endregion

    }
}