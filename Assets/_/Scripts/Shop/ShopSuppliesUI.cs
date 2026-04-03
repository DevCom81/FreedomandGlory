using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopSuppliesUI : MonoBehaviour
{
    [Header("Canvas")]
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private DirectionalTransition suppliesTransition;

    [Header("Navigation")]
    [SerializeField] private Button backButton;

    [Header("Achats")]
    [SerializeField] private Button cannonballButton;
    [SerializeField] private Button plankButton;
    [SerializeField] private Button waterButton;
    [SerializeField] private Button TravelResourcesButton;

    [Header("Libellés (optionnel)")]
    [SerializeField] private TMP_Text cannonballLabel;
    [SerializeField] private TMP_Text plankLabel;
    [SerializeField] private TMP_Text waterLabel;
    [SerializeField] private TMP_Text TravelResourcesLabel;

    public event Action OnBackButtonClicked;
    public event Action<ResourceType> OnResourcePurchaseClicked;

    private void Awake()
    {
        if (backButton != null)
            backButton.onClick.AddListener(() => OnBackButtonClicked?.Invoke());

        if (cannonballButton != null)
            cannonballButton.onClick.AddListener(() => OnResourcePurchaseClicked?.Invoke(ResourceType.Cannonball));
        if (plankButton != null)
            plankButton.onClick.AddListener(() => OnResourcePurchaseClicked?.Invoke(ResourceType.Plank));
        if (waterButton != null)
            waterButton.onClick.AddListener(() => OnResourcePurchaseClicked?.Invoke(ResourceType.WaterBucket));
        if (TravelResourcesButton != null)
            TravelResourcesButton.onClick.AddListener(() => OnResourcePurchaseClicked?.Invoke(ResourceType.TravelResources));

        if (suppliesTransition != null)
            suppliesTransition.OnExitComplete += OnTransitionExitComplete;
    }

    private void OnDestroy()
    {
        if (suppliesTransition != null)
            suppliesTransition.OnExitComplete -= OnTransitionExitComplete;
    }

    public void Show(bool showImmediately = false)
    {
        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;

        if (!showImmediately && suppliesTransition != null)
            suppliesTransition.PlayEnter();
    }

    public void Hide(bool hideImmediately = false)
    {
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        if (suppliesTransition != null && !hideImmediately)
            suppliesTransition.PlayExit();
        else
            canvasGroup.alpha = 0f;
    }

    public void RefreshFromShop(ShopSO shopData)
    {
        if (shopData == null)
            return;

        ApplyRow(shopData, ResourceType.Cannonball, cannonballButton, cannonballLabel);
        ApplyRow(shopData, ResourceType.Plank, plankButton, plankLabel);
        ApplyRow(shopData, ResourceType.WaterBucket, waterButton, waterLabel);
        ApplyRow(shopData, ResourceType.TravelResources, TravelResourcesButton, TravelResourcesLabel);
    }

    private static void ApplyRow(ShopSO shopData, ResourceType type, Button button, TMP_Text label)
    {
        ShopSO.ShopResourceOffer offer = shopData.GetOfferOrDefault(type);
        bool ok = offer.priceGold > 0 && offer.amountPerPurchase > 0 && type != ResourceType.None;

        if (button != null)
            button.interactable = ok;

        if (label != null)
            label.text = $"{GetDisplayName(type)} +{offer.amountPerPurchase} — {offer.priceGold} or";
    }

    private static string GetDisplayName(ResourceType type)
    {
        switch (type)
        {
            case ResourceType.Cannonball: return "Boulets";
            case ResourceType.Plank: return "Planches";
            case ResourceType.WaterBucket: return "Seaux d'eau";
            case ResourceType.TravelResources: return "Vivres";
            default: return type.ToString();
        }
    }

    private void OnTransitionExitComplete()
    {
        canvasGroup.alpha = 0f;
    }
}
