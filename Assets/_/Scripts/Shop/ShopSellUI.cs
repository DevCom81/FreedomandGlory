using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopSellUI : MonoBehaviour
{
    [Header("Canvas")]
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private DirectionalTransition buttonsTransition;
    [SerializeField] private Button backButton;
    [SerializeField] private Button sellButton;

    [Header("Content")]
    [SerializeField] private ShopSellItemUI prefab;
    [SerializeField] private RectTransform contentParent;

    [Header("Data")]
    [SerializeField] private SO_TreasureDatabase treasureDatabase;

    private Inventory currentInventory;
    private ShopSellItemUI selectedItemUI;
    private Dictionary<ShopSellItemUI, InventoryItem> itemUIDictionary = new Dictionary<ShopSellItemUI, InventoryItem>();

    public event Action OnBackButtonClicked;
    public event Action<InventoryItem> OnSellButtonClicked;

    private void Awake()
    {
        if (buttonsTransition != null)
            buttonsTransition.OnExitComplete += OnTransitionExitComplete;

        backButton.onClick.AddListener(() => OnBackButtonClicked?.Invoke());
        sellButton.onClick.AddListener(() =>
        {
            if (selectedItemUI == null || !itemUIDictionary.TryGetValue(selectedItemUI, out InventoryItem item))
            {
                sellButton.interactable = false;
                return;
            }

            selectedItemUI.Unselect();
            selectedItemUI = null;
            sellButton.interactable = false;

            OnSellButtonClicked?.Invoke(item);
        });

        sellButton.interactable = false;
    }

    public void Show(bool showImmediatly = false)
    {
        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;

        if (!showImmediatly && buttonsTransition != null)
            buttonsTransition.PlayEnter();
    }

    public void Hide(bool hideImmediatly = false)
    {
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        if (buttonsTransition != null && !hideImmediatly)
        {
            buttonsTransition.PlayExit();
        }
        else
        {
            canvasGroup.alpha = 0f;
        }
    }

    private void OnTransitionExitComplete()
    {
        canvasGroup.alpha = 0f;
    }

    public void SetupInventory(Inventory inventory)
    {
        currentInventory = inventory;
        Clear();

        for (int i = 0; i < currentInventory.items.Count; i++)
        {
            InventoryItem inventoryItem = currentInventory.items[i];
            SO_Treasure treasure = treasureDatabase.GetTreasure(inventoryItem.id);

            if (treasure == null)
                continue;

            ShopSellItemUI itemUI = Instantiate(prefab, contentParent);
            itemUI.SetupUI(treasure.icon, inventoryItem.quantity, treasure.sellValue);
            itemUI.OnItemSelected += OnItemSelected;

            itemUIDictionary.Add(itemUI, inventoryItem);
        }
    }

    private void OnItemSelected(ShopSellItemUI itemUI)
    {
        if (selectedItemUI)
            selectedItemUI.Unselect();

        selectedItemUI = itemUI;
        selectedItemUI.Select();

        sellButton.interactable = true;
    }


    private void Clear()
    {
        for (int i = contentParent.childCount - 1; i >= 0; i--)
        {
            ShopSellItemUI itemUI = contentParent.GetChild(i).GetComponent<ShopSellItemUI>();
            if (itemUI != null)
                itemUI.OnItemSelected -= OnItemSelected;

            Destroy(contentParent.GetChild(i).gameObject);

        }

        selectedItemUI = null;
        itemUIDictionary.Clear();
    }
}
