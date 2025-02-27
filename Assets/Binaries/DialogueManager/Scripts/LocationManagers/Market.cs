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
        #region Champs
        [SerializeField] private TMP_Text _treasureAmount;
        [SerializeField] private Transform _scrollViewContentTransform;
        [SerializeField] private GameObject _marketItemPrefab;
        [SerializeField] private Button _buyButton;
        [SerializeField] private Button _sellButton;
        [SerializeField] public SerializableDictionary<ItemData, int> _marketItems = new SerializableDictionary<ItemData, int>();
        private List<MarketItemView> _itemViews = new List<MarketItemView>();
        #endregion

        #region Methods
        public override void OpenLocation()
        {
            base.OpenLocation();
            UpdateTreasureAmount();
            _buyButton.onClick.AddListener(SetMarketItems);
            _sellButton.onClick.AddListener(SetSellItems);
            SaveManager.Instance.LoadMarketItems(this);
            SetMarketItems();
            if (_storyData._fullyOpenShop)
            {
                UnlockSellButton();
            }
        }
        public void UpdateTreasureAmount()
        {
            _treasureAmount.text = "Trésor : " + _crew.GetMoney().ToString();
        }
        public void SetMarketItems()
        {
            foreach(MarketItemView item in _itemViews)
            {
                Destroy(item.gameObject);
            }
            _itemViews.Clear();
            foreach (KeyValuePair<ItemData, int> itemQuantity in _marketItems)
            {
                GameObject newMarketItem = Instantiate(_marketItemPrefab, _scrollViewContentTransform);
                MarketItemView newMarketItemView = newMarketItem.GetComponentInChildren<MarketItemView>();
                _itemViews.Add(newMarketItemView);
                newMarketItemView.SetItemData(itemQuantity.Key);
                newMarketItemView.UpdateQuantity(itemQuantity.Value);
                newMarketItemView.Init();
                newMarketItemView.GetItemButton().onClick.AddListener(() => BuyItem(itemQuantity.Key));
            }
        }
        public void SetSellItems()
        {
            foreach(MarketItemView item in _itemViews)
            {
                Destroy(item.gameObject);
            }
            _itemViews.Clear();
            foreach (KeyValuePair<ItemData, int> itemQuantity in _crew.inventory.inventoryItems)
            {
                if (!itemQuantity.Key.isKey)
                {
                    GameObject newMarketItem = Instantiate(_marketItemPrefab, _scrollViewContentTransform);
                    MarketItemView newMarketItemView = newMarketItem.GetComponentInChildren<MarketItemView>();
                    _itemViews.Add(newMarketItemView);
                    newMarketItemView.SetItemData(itemQuantity.Key);
                    newMarketItemView.UpdateQuantity(itemQuantity.Value);
                    newMarketItemView.Init();
                    newMarketItemView.GetItemButton().onClick.AddListener(() => SellItem(itemQuantity.Key));
                }
            }
        }
        public void QuitMarket()
        {
            SaveManager.Instance.SaveMarketItems(this);
            foreach(MarketItemView item in _itemViews)
            {
                Destroy(item.gameObject);
            }
            _itemViews.Clear();
        }
        private void BuyItem(ItemData itemData)
        {
            if (itemData.itemPrice <= _crew.GetMoney())
            {
                _crew.inventory.AddItemToInventory(itemData);
                _crew.AddMoney(-itemData.itemPrice);
                _marketItems[itemData]--;
                UpdateTreasureAmount();
                UpdateItemViews();
            }
        }
        private void SellItem(ItemData itemData)
        {
            _crew.inventory.UseItem(itemData.itemId);
            _crew.AddMoney(itemData.itemPrice);
            if (_marketItems.ContainsKey(itemData))
            {
                _marketItems[itemData]++;
            }
            else
            {
                _marketItems.Add(itemData,1);
            }
            UpdateTreasureAmount();
            UpdateSellItemViews();
        }
        public void UpdateItemViews()
        {
            List<MarketItemView> itemsToRemove = new List<MarketItemView>();
            foreach(MarketItemView item in _itemViews)
            {
                if(_marketItems[item.GetItemData()] <= 0)
                {
                    itemsToRemove.Add(item);
                }
                else
                {
                    item.UpdateQuantity(_marketItems[item.GetItemData()]);
                }
            }
            foreach(MarketItemView item in itemsToRemove)
            {
                    _itemViews.Remove(item);
                    _marketItems.Remove(item.GetItemData());
                    Destroy(item.gameObject);
            }
        }
        public void UpdateSellItemViews()
        {
            List<MarketItemView> itemsToRemove = new List<MarketItemView>();
            foreach(MarketItemView item in _itemViews)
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
                    _itemViews.Remove(item);
                    Destroy(item.gameObject);
            }
        }
        public void UnlockSellButton()
        {
            _sellButton.gameObject.SetActive(true);
            _buyButton.gameObject.SetActive(true);
        }
        #endregion
    }
}
