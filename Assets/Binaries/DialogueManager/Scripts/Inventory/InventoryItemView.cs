using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace InventoryManagement
{
    public class InventoryItemView : MonoBehaviour
    {
        #region Field
        [SerializeField] private TMP_Text itemName;
        [SerializeField] private Image itemImage;
        [SerializeField] private TMP_Text itemQuantity;
        private ItemData itemData;
        #endregion

        #region Accessors
        public void SetItemData(ItemData _itemData) { itemData = _itemData;}
        #endregion

        #region Methods
        public void Init()
        {
            itemName.text = itemData.itemName;
            itemImage.sprite = itemData.itemSprite;
        }

        public void UpdateQuantity(int _quantity)
        {
            itemQuantity.text = _quantity.ToString();
        }
        #endregion

    }
}