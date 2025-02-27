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
        [SerializeField] Crew _crew;
        [Header("Inventory")]
        [SerializeField] Canvas _InventoryCanvas;
        [SerializeField] private Transform _scrollViewContentTransform;
        [SerializeField] private GameObject _InventoryItemPrefab;
        private List<InventoryItemView> _itemViews = new List<InventoryItemView>();

        public override void EndChapter()
        {
            _InventoryCanvas.gameObject.SetActive(false);
        }

        public override void StartChapter(bool readFromStart = true)
        {
            _InventoryCanvas.gameObject.SetActive(true);
            PopulateInventory();
        }
        private void PopulateInventory()
        {
            foreach (InventoryItemView itemView in _itemViews)
            {
                Destroy(itemView.gameObject);
            }
            _itemViews.Clear();

            foreach (KeyValuePair<ItemData, int> itemQuantity in _crew.inventory.GetInventoryItems())
            {
                GameObject newInventoryItem = Instantiate(_InventoryItemPrefab, _scrollViewContentTransform);
                InventoryItemView newInventoryItemView = newInventoryItem.GetComponentInChildren<InventoryItemView>();
                _itemViews.Add(newInventoryItemView);
                newInventoryItemView.SetItemData(itemQuantity.Key);
                newInventoryItemView.UpdateQuantity(itemQuantity.Value);
                newInventoryItemView.Init();
            }
        }
    }
}
