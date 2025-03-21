using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace InventoryManagement
{
    public class UsableInventoryItemView : InventoryItemView
    {
        #region Field
        [SerializeField] private Button button;
        public InventoryCharacterSelection inventoryCharacterSelection;
        #endregion

        #region Methods
        public override void Init()
        {
            base.Init();
            button.onClick.AddListener(OpenCharacterSelection);            
        }
        private void OpenCharacterSelection()
        {
            UsableItemData item = (UsableItemData)itemData;
            inventoryCharacterSelection.item = item;
            inventoryCharacterSelection.Init();
        }
        #endregion

    }
}