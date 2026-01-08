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

    [Header("Content")]
    [SerializeField] private ShopSellItemUI prefab;
    [SerializeField] private RectTransform contentParent;

    [Header("Data")]
    [SerializeField] private SO_TreasureDatabase treasureDatabase;

    private Inventory currentInventory;

    public event Action OnBackButtonClicked;

    private void Awake()
    {
        if (buttonsTransition != null)
            buttonsTransition.OnExitComplete += OnTransitionExitComplete;

        backButton.onClick.AddListener(() => OnBackButtonClicked());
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
            itemUI.SetID(inventoryItem.id);
            itemUI.SetupUI(treasure.icon, inventoryItem.quantity, treasure.sellValue);
            itemUI.OnItemSelected += OnItemSelected;
        }
    }

    private void OnItemSelected(string itemId)
    {
        Debug.Log(itemId);
    }

    private void Clear()
    {
        for (int i = contentParent.childCount - 1; i >= 0; i--)
            Destroy(contentParent.GetChild(i).gameObject);
    }
}
