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
        [SerializeField] protected TMP_Text itemName;
        [SerializeField] protected Image itemImage;
        [SerializeField] protected TMP_Text itemQuantity;
        protected ItemData itemData;
        #endregion

        #region Accessors
        public void SetItemData(ItemData _itemData) { itemData = _itemData;}
        #endregion

        #region Methods
        public virtual void Init()
        {
            itemName.text = itemData.itemName;
            itemImage.sprite = itemData.sprite;
        }

        public virtual void UpdateQuantity(int _quantity)
        {
            itemQuantity.text = _quantity.ToString();
        }
        #endregion

    }
}