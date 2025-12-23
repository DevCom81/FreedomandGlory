using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopUpgradeBoxUI : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;

    [SerializeField] private Button buyButton;

    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private TMP_Text costText;
    [SerializeField] private Image background;

    public event Action OnBuyClicked;

    private void Awake()
    {
        buyButton.onClick.AddListener(() => OnBuyClicked?.Invoke());
    }

    public void Setup(string name, string description, int cost, Color color)
    {
        nameText.text = name;
        descriptionText.text = description;
        costText.text = cost.ToString("N0");
        background.color = color;
    }

    public void Show()
    {
        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
    }

    public void Hide()
    {
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }
}
