using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopSellItemUI : MonoBehaviour
{
    [SerializeField] private Button button;

    [SerializeField] private Image image;
    [SerializeField] private TMP_Text quantityText;
    [SerializeField] private TMP_Text priceText;

    private string itemId;

    public event Action<string> OnItemSelected;

    private void Awake()
    {
        button.onClick.AddListener(() =>
        {
            OnItemSelected?.Invoke(itemId);
        });
    }

    public void SetID(string id)
    {
        itemId = id;
    }

    public void SetupUI(Sprite sprite, int quantity, int price)
    {
        image.sprite = sprite;
        quantityText.text = quantity.ToString();
        priceText.text = price.ToString();
    }
    
    public void ResetUI()
    {
        image.sprite = null;
        quantityText.text = "0";
    }
}
