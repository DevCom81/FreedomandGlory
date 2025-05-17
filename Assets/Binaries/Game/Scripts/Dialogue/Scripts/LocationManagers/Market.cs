using System.Collections;
using System.Collections.Generic;
using CrewManagement;
using InventoryManagement;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Managers;
using System;

namespace Locations
{
    [Serializable]
    public class MarketData 
    {
        #region Field
        [SerializeField] public MarketInventory inventory;
        
        #endregion

        #region Methods
        public void UnlockMarketItem(string itemName)
        {
            foreach(KeyValuePair<ItemData, int> MarketItem in inventory.marketItems)
            {
                if (MarketItem.Key.itemName.Equals(itemName))
                {
                    MarketItem.Key.isUnlockedInMarket = true;
                }
            }
        }
        #endregion
    }
    public class Market : Location
    {
        #region Field
        [SerializeField] private MarketData marketData;
        [SerializeField] private TMP_Text moneyText;
        [SerializeField] private Transform scrollViewContentTransform;
        [SerializeField] private GameObject marketItemPrefab;
        [SerializeField] private Button buyButton;
        [SerializeField] private Button sellButton;
        private List<MarketItemView> itemViews = new List<MarketItemView>();
        #endregion

        #region Methods
        public override void OpenLocation(bool stay = false)
        {
            base.OpenLocation();
            UpdateUI();
            buyButton.onClick.AddListener(SetMarketItems);
            sellButton.onClick.AddListener(SetSellItems);
            SetMarketItems();
            if (LocationManager.Instance.data.marketFullyOpen)
            {
                UnlockSellButton();
            }
        }
        public void UpdateUI()
        {
            moneyText.text = "Trésor : " + crew.GetMoney().ToString();
        }
        public void SetMarketItems()
        {
            foreach(MarketItemView item in itemViews)
            {
                Destroy(item.gameObject);
            }
            itemViews.Clear();
            foreach (KeyValuePair<ItemData, int> itemQuantity in marketData.inventory.marketItems)
            {
                if (itemQuantity.Key.isUnlockedInMarket)
                {
                    GameObject newMarketItem = Instantiate(marketItemPrefab, scrollViewContentTransform);
                    MarketItemView newMarketItemView = newMarketItem.GetComponentInChildren<MarketItemView>();
                    itemViews.Add(newMarketItemView);
                    newMarketItemView.SetItemData(itemQuantity.Key);
                    newMarketItemView.UpdateQuantity(itemQuantity.Value);
                    newMarketItemView.Init();
                    newMarketItemView.GetItemButton().onClick.AddListener(() => BuyItem(itemQuantity.Key));
                }
            }
        }
        public void SetSellItems()
        {
            foreach(MarketItemView item in itemViews)
            {
                Destroy(item.gameObject);
            }
            itemViews.Clear();
            foreach (KeyValuePair<ItemData, int> itemQuantity in crew.inventory.inventoryItems)
            {
                if (!itemQuantity.Key.isKey)
                {
                    GameObject newMarketItem = Instantiate(marketItemPrefab, scrollViewContentTransform);
                    MarketItemView newMarketItemView = newMarketItem.GetComponentInChildren<MarketItemView>();
                    itemViews.Add(newMarketItemView);
                    newMarketItemView.SetItemData(itemQuantity.Key);
                    newMarketItemView.UpdateQuantity(itemQuantity.Value);
                    newMarketItemView.Init();
                    newMarketItemView.GetItemButton().onClick.AddListener(() => SellItem(itemQuantity.Key));
                }
            }
        }
        public void QuitMarket()
        {
            foreach(MarketItemView item in itemViews)
            {
                Destroy(item.gameObject);
            }
            itemViews.Clear();
        }
        private void BuyItem(ItemData _itemData)
        {
            if (_itemData.price <= crew.GetMoney())
            {
                crew.inventory.AddItemToInventory(_itemData);
                crew.AddMoney(-_itemData.price);
                marketData.inventory.marketItems[_itemData]--;
                marketData.inventory.data.marketItemsId[_itemData.itemId]--;
                UpdateUI();
                UpdateItemViews();
            }
        }
        private void SellItem(ItemData _itemData)
        {
            crew.inventory.UseItem(_itemData.itemId);
            crew.AddMoney(_itemData.price);
            if (marketData.inventory.marketItems.ContainsKey(_itemData))
            {
                marketData.inventory.marketItems[_itemData]++;
                marketData.inventory.data.marketItemsId[_itemData.itemId]++;
            }
            else
            {
                marketData.inventory.marketItems.Add(_itemData,1);
                marketData.inventory.data.marketItemsId.Add(_itemData.itemId, 1);
            }
            UpdateUI();
            UpdateSellItemViews();
        }
        public void UpdateItemViews()
        {
            List<MarketItemView> itemsToRemove = new List<MarketItemView>();
            foreach(MarketItemView item in itemViews)
            {
                if(marketData.inventory.marketItems[item.GetItemData()] <= 0)
                {
                    itemsToRemove.Add(item);
                }
                else
                {
                    item.UpdateQuantity(marketData.inventory.marketItems[item.GetItemData()]);
                }
            }
            foreach(MarketItemView item in itemsToRemove)
            {
                    itemViews.Remove(item);
                    marketData.inventory.marketItems.Remove(item.GetItemData());
                    marketData.inventory.data.marketItemsId.Remove(item.GetItemData().itemId);
                    Destroy(item.gameObject);
            }
        }
        public void UpdateSellItemViews()
        {
            List<MarketItemView> itemsToRemove = new List<MarketItemView>();
            foreach(MarketItemView item in itemViews)
            {
                if(crew.inventory.GetItemAmount(item.GetItemData().itemId) <= 0)
                {
                    itemsToRemove.Add(item);
                }
                else
                {
                    item.UpdateQuantity(crew.inventory.GetItemAmount(item.GetItemData().itemId));
                }
            }
            foreach(MarketItemView item in itemsToRemove)
            {
                    itemViews.Remove(item);
                    Destroy(item.gameObject);
            }
        }
        public void UnlockSellButton()
        {
            sellButton.gameObject.SetActive(true);
            buyButton.gameObject.SetActive(true);
        }
        #endregion
    }
}
