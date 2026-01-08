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

    [SerializeField] private Image selectionHighlight;

    public event Action<ShopSellItemUI> OnItemSelected;

    private void Awake()
    {
        button.onClick.AddListener(() =>
        {
            OnItemSelected?.Invoke(this);
        });

        Unselect();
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

    public void Select()
    {
        selectionHighlight.gameObject.SetActive(true);
    }

    public void Unselect()
    {
        selectionHighlight.gameObject.SetActive(false);
    }
}
