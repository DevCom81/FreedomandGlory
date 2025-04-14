using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using InventoryManagement;
using UnityEngine.UI;

namespace CrewManagement
{
    public class Chapter_Inventory : JournalChapter
    {
        [SerializeField] Crew crew;
        [Header("Inventory")]
        [SerializeField] Canvas inventoryCanvas;
        [SerializeField] private Transform scrollViewContentTransform;
        [SerializeField] private GameObject inventoryItemPrefab;
        [SerializeField] private GameObject inventoryUsableItemPrefab;
        [SerializeField] private InventoryCharacterSelection inventoryCharacterSelection;
        [SerializeField] private SerializableDictionary<Button, EItemType> filterOptions = new SerializableDictionary<Button, EItemType>();
        private List<InventoryItemView> itemViews = new List<InventoryItemView>();
        public EItemType filter;

        public override void EndChapter()
        {
            inventoryCanvas.gameObject.SetActive(false);
            foreach (KeyValuePair<Button, EItemType> filterOption in filterOptions)
            {
                filterOption.Key.onClick.RemoveAllListeners();
            }
        }

        public override void StartChapter(bool _readFromStart = true)
        {
            inventoryCanvas.gameObject.SetActive(true);
            foreach (KeyValuePair<Button, EItemType> filterOption in filterOptions)
            {
                filterOption.Key.onClick.AddListener(() => {ChangeFilter(filterOption.Value);});
            }
            inventoryCharacterSelection.onCharacterSelectionClosed.AddListener(PopulateInventory);
            PopulateInventory();
        }
        public void PopulateInventory()
        {
            foreach (InventoryItemView itemView in itemViews)
            {
                Destroy(itemView.gameObject);
            }
            itemViews.Clear();

            foreach (KeyValuePair<ItemData, int> itemQuantity in crew.inventory.GetInventoryItems())
            {
                if (filter != EItemType.ALL && filter != itemQuantity.Key.type)
                    continue;
                
                if (itemQuantity.Key.type == EItemType.USABLE)
                {
                    GameObject newUsableInventoryItem = Instantiate(inventoryUsableItemPrefab, scrollViewContentTransform);
                    UsableInventoryItemView newUsableInventoryItemView = newUsableInventoryItem.GetComponentInChildren<UsableInventoryItemView>();
                    newUsableInventoryItemView.inventoryCharacterSelection = inventoryCharacterSelection;
                    newUsableInventoryItemView.SetItemData(itemQuantity.Key);
                    newUsableInventoryItemView.UpdateQuantity(itemQuantity.Value);
                    newUsableInventoryItemView.Init();
                    itemViews.Add(newUsableInventoryItemView);
                }
                else
                {
                    GameObject newInventoryItem = Instantiate(inventoryItemPrefab, scrollViewContentTransform);
                    InventoryItemView newInventoryItemView = newInventoryItem.GetComponentInChildren<InventoryItemView>();
                    itemViews.Add(newInventoryItemView);
                    newInventoryItemView.SetItemData(itemQuantity.Key);
                    newInventoryItemView.UpdateQuantity(itemQuantity.Value);
                    newInventoryItemView.Init();
                }
            }
        }
        private void ChangeFilter(EItemType newFilter)
        {
            filter = newFilter;
            PopulateInventory();
        }
    }
}
