using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using InventoryManagement;

namespace CrewManagement
{
    public class Chapter_Inventory : Chapter
    {
        [SerializeField] Crew crew;
        [Header("Inventory")]
        [SerializeField] Canvas inventoryCanvas;
        [SerializeField] private Transform scrollViewContentTransform;
        [SerializeField] private GameObject inventoryItemPrefab;
        private List<InventoryItemView> itemViews = new List<InventoryItemView>();

        public override void EndChapter()
        {
            inventoryCanvas.gameObject.SetActive(false);
        }

        public override void StartChapter(bool _readFromStart = true)
        {
            inventoryCanvas.gameObject.SetActive(_readFromStart);
            PopulateInventory();
        }
        private void PopulateInventory()
        {
            foreach (InventoryItemView itemView in itemViews)
            {
                Destroy(itemView.gameObject);
            }
            itemViews.Clear();

            foreach (KeyValuePair<ItemData, int> itemQuantity in crew.data.inventory.GetInventoryItems())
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
}
