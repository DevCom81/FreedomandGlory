using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopMainButtonsUI : MonoBehaviour
{
    [Header("Canvas")]
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private DirectionalTransition buttonsTransition;

    [Header("Buttons")]
    [SerializeField] private Button buyButton;
    [SerializeField] private Button suppliesButton;
    [SerializeField] private Button sellButton;
    [SerializeField] private Button backButton;

    public event Action OnBuyButtonClicked;
    public event Action OnSuppliesButtonClicked;
    public event Action OnSellButtonClicked;
    public event Action OnBackButtonClicked;

    private void Awake()
    {
        buyButton.onClick.AddListener(() => OnBuyButtonClicked?.Invoke());
        if (suppliesButton != null)
            suppliesButton.onClick.AddListener(() => OnSuppliesButtonClicked?.Invoke());
        sellButton.onClick.AddListener(() => OnSellButtonClicked?.Invoke());
        backButton.onClick.AddListener(() => OnBackButtonClicked?.Invoke());

        if (buttonsTransition != null)
            buttonsTransition.OnExitComplete += OnTransitionExitComplete;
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
}
