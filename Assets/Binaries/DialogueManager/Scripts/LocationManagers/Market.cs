using System.Collections;
using System.Collections.Generic;
using CrewManagement;
using InventoryManagement;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Managers;

namespace StoryManager
{
    public class MarketManager : Location
    {
        #region Field
        [SerializeField] private TMP_Text moneyText;
        [SerializeField] private Transform scrollViewContentTransform;
        [SerializeField] private GameObject marketItemPrefab;
        [SerializeField] private Button buyButton;
        [SerializeField] private Button sellButton;
        [SerializeField] public MarketInventory inventory;
        private List<MarketItemView> itemViews = new List<MarketItemView>();
        #endregion

        #region Methods
        public override void OpenLocation()
        {
            base.OpenLocation();
            UpdateUI();
            buyButton.onClick.AddListener(SetMarketItems);
            sellButton.onClick.AddListener(SetSellItems);
            SetMarketItems();
            if (_storyData._fullyOpenShop)
            {
                UnlockSellButton();
            }
        }
        public void UpdateUI()
        {
            moneyText.text = "Trésor : " + _crew.GetMoney().ToString();
        }
        public void SetMarketItems()
        {
            foreach(MarketItemView item in itemViews)
            {
                Destroy(item.gameObject);
            }
            itemViews.Clear();
            foreach (KeyValuePair<ItemData, int> itemQuantity in inventory.marketItems)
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
            foreach (KeyValuePair<ItemData, int> itemQuantity in _crew.inventory.inventoryItems)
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
            if (_itemData.itemPrice <= _crew.GetMoney())
            {
                _crew.inventory.AddItemToInventory(_itemData);
                _crew.AddMoney(-_itemData.itemPrice);
                inventory.marketItems[_itemData]--;
                UpdateUI();
                UpdateItemViews();
            }
        }
        private void SellItem(ItemData _itemData)
        {
            _crew.inventory.UseItem(_itemData.itemId);
            _crew.AddMoney(_itemData.itemPrice);
            if (inventory.marketItems.ContainsKey(_itemData))
            {
                inventory.marketItems[_itemData]++;
            }
            else
            {
                inventory.marketItems.Add(_itemData,1);
            }
            UpdateUI();
            UpdateSellItemViews();
        }
        public void UpdateItemViews()
        {
            List<MarketItemView> itemsToRemove = new List<MarketItemView>();
            foreach(MarketItemView item in itemViews)
            {
                if(inventory.marketItems[item.GetItemData()] <= 0)
                {
                    itemsToRemove.Add(item);
                }
                else
                {
                    item.UpdateQuantity(inventory.marketItems[item.GetItemData()]);
                }
            }
            foreach(MarketItemView item in itemsToRemove)
            {
                    itemViews.Remove(item);
                    inventory.marketItems.Remove(item.GetItemData());
                    Destroy(item.gameObject);
            }
        }
        public void UpdateSellItemViews()
        {
            List<MarketItemView> itemsToRemove = new List<MarketItemView>();
            foreach(MarketItemView item in itemViews)
            {
                if(_crew.inventory.GetItemAmount(item.GetItemData().itemId) <= 0)
                {
                    itemsToRemove.Add(item);
                }
                else
                {
                    item.UpdateQuantity(_crew.inventory.GetItemAmount(item.GetItemData().itemId));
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
