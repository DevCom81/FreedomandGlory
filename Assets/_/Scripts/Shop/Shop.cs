using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shop : MonoBehaviour
{
    [Header("Shop Data")]
    [SerializeField] private ShopSO shopData;
    [Tooltip("Même base que sur Shop Sell UI — utilisée pour calculer l’or à la vente.")]
    [SerializeField] private SO_TreasureDatabase treasureDatabase;

    [Header("UI References")]
    [SerializeField] private ShopUIManager shopUIManager;
    [SerializeField] private ShopGeneralUI shopGeneralUI;
    [SerializeField] private ShopTextUI shopTextUI;
    [SerializeField] private ShopUpgradeUI shopUpgradeUI;
    [SerializeField] private ShopMainButtonsUI shopMainButtonsUI;
    [SerializeField] private ShopUpgradeBoxUI shopUpgradeBoxUI;
    [SerializeField] private ShopSellUI shopSellUI;
    [SerializeField] private ShopSuppliesUI shopSuppliesUI;

    [Header("Colours")]
    [SerializeField] private Color defaultUpgradeColor;
    [SerializeField] private List<StatButtonColors> statButtonColors;

    [Header("SFX")]
    [SerializeField] private AudioClip purchaseSFX;
    [SerializeField] private AudioClip noMoneySFX;

    [System.Serializable]
    struct StatButtonColors
    {
        public int level;
        public Color colour;
    }

    private Dictionary<BoatStatType, int> maxShopLevels;
    private Dictionary<int, Color> levelColors;

    private BoatStatType selectedStat;
    private bool hasSelection;
    private bool open;

    public bool IsOpen => open;

    /// <summary>À brancher sur un bouton / onglet Unity (ex: ouvrir les améliorations bateau).</summary>
    public void PublicOpenUpgrade() => OpenShop();

    /// <summary>À brancher sur un bouton / onglet Unity (ex: ouvrir la vente).</summary>
    public void PublicOpenSell() => OpenSell();

    /// <summary>À brancher sur un bouton / onglet Unity (ex: ouvrir l’achat de fournitures).</summary>
    public void PublicOpenSupplies() => OpenSupplies();

    private void OnEnable()
    {
        shopMainButtonsUI.OnBuyButtonClicked += OpenShop;
        shopMainButtonsUI.OnSuppliesButtonClicked += OpenSupplies;
        shopMainButtonsUI.OnSellButtonClicked += OpenSell;
        shopMainButtonsUI.OnBackButtonClicked += Quit;

        shopUpgradeUI.OnBackButtonClicked += CloseShop;
        shopUpgradeUI.OnStatsButtonClicked += SelectStat;

        shopUpgradeBoxUI.OnBuyClicked += ConfirmPurchase;

        shopSellUI.OnBackButtonClicked += CloseSell;
        shopSellUI.OnSellButtonClicked += HandleSell;

        if (shopSuppliesUI != null)
        {
            shopSuppliesUI.OnBackButtonClicked += CloseSupplies;
            shopSuppliesUI.OnResourcePurchaseClicked += PurchaseResource;
        }
    }

    private void OnDisable()
    {
        shopMainButtonsUI.OnBuyButtonClicked -= OpenShop;
        shopMainButtonsUI.OnSuppliesButtonClicked -= OpenSupplies;
        shopMainButtonsUI.OnSellButtonClicked -= OpenSell;
        shopMainButtonsUI.OnBackButtonClicked -= Quit;

        shopUpgradeUI.OnBackButtonClicked -= CloseShop;
        shopUpgradeUI.OnStatsButtonClicked -= SelectStat;

        shopUpgradeBoxUI.OnBuyClicked -= ConfirmPurchase;

        shopSellUI.OnBackButtonClicked -= CloseSell;
        shopSellUI.OnSellButtonClicked -= HandleSell;

        if (shopSuppliesUI != null)
        {
            shopSuppliesUI.OnBackButtonClicked -= CloseSupplies;
            shopSuppliesUI.OnResourcePurchaseClicked -= PurchaseResource;
        }
    }

    private void HandleSell(InventoryItem item)
    {
        if (item == null || treasureDatabase == null || shopData == null)
            return;

        SO_Treasure treasure = treasureDatabase.GetTreasure(item.id);
        if (treasure == null)
            return;

        int qty = item.quantity;
        int gold = treasure.sellValue * qty;
        Money.AddMoney(gold);
        InventoryManager.Instance.RemoveTreasure(item.id, qty);
        shopSellUI.SetupInventory(InventoryManager.Instance.PlayerInventory);
        shopTextUI.SetText(GetRandomMessage(shopData.thankYouMessage));
    }

    private void Awake()
    {
        ClearSelection();
    }

    private void Start()
    {
        InitializeDictionaries();

        shopUpgradeUI.Hide(true);
        shopUpgradeBoxUI.Hide();
        shopSellUI.Hide(true);
        if (shopSuppliesUI != null)
            shopSuppliesUI.Hide(true);
        shopMainButtonsUI.Show(true);
        shopGeneralUI.SetShopData(shopData.background, shopData.salesman);
        shopTextUI.SetText(GetRandomMessage(shopData.welcomeMessage));
        RefreshButtons();
    }

    private void SelectStat(BoatStatType stat)
    {
        if (!IsStatUpgradeable(stat))
            return;

        selectedStat = stat;
        hasSelection = true;

        RefreshSelectedStat();
    }

    private void RefreshSelectedStat()
    {
        if (!hasSelection)
            return;

        int level = BoatStatsManager.GetLevel(selectedStat);

        string name = BoatStatsUtils.GetName(selectedStat, level);
        string description = BoatStatsUtils.GetDescription(selectedStat, level);
        int cost = BoatStatsUtils.GetCost(selectedStat, level);
        Color colour = GetColorForLevel(level);

        shopUpgradeBoxUI.Setup(name, description, cost, colour);
        shopUpgradeBoxUI.Show();
    }

    private void ConfirmPurchase()
    {
        if (!hasSelection)
            return;

        int level = BoatStatsManager.GetLevel(selectedStat);
        int cost = BoatStatsUtils.GetCost(selectedStat, level);

        if (!Money.TryRemoveMoney(cost))
        {
            shopTextUI.SetText(GetRandomMessage(shopData.noMoneyMessage));
            if (noMoneySFX)
                SFXManager.Instance.PlaySFX(noMoneySFX);
            return;
        }

        if (purchaseSFX)
            SFXManager.Instance.PlaySFX(purchaseSFX);

        shopTextUI.SetText(GetRandomMessage(shopData.thankYouMessage));
        BoatStatsManager.Upgrade(selectedStat);

        if (!IsStatUpgradeable(selectedStat))
        {
            ClearSelection();
            shopUpgradeBoxUI.Hide();
        }
        else
        {
            RefreshSelectedStat();
        }

        RefreshButtons();
    }

    private bool IsStatUpgradeable(BoatStatType stat)
    {
        if (!maxShopLevels.TryGetValue(stat, out var maxLevel))
            return false;

        int level = BoatStatsManager.GetLevel(stat);
        return level < maxLevel;
    }

    private void RefreshButtons()
    {
        shopUpgradeUI.SetAvailableButtons(maxShopLevels, BoatStatsManager.GetAllLevels());
    }

    private void ClearSelection()
    {
        hasSelection = false;
    }

    private void OpenShop()
    {
        if (shopSuppliesUI != null)
            shopSuppliesUI.Hide(true);
        shopMainButtonsUI.Hide();
        shopUpgradeUI.Show();
        open = true;
        shopTextUI.SetText(GetRandomMessage(shopData.buyMessage));
    }

    private void CloseShop()
    {
        shopMainButtonsUI.Show();
        shopUpgradeUI.Hide();
        shopUpgradeBoxUI.Hide();
        ClearSelection();
        open = false;
        shopTextUI.SetText(GetRandomMessage(shopData.welcomeMessage));
    }

    private void OpenSell()
    {
        if (shopSuppliesUI != null)
            shopSuppliesUI.Hide(true);
        shopSellUI.SetupInventory(InventoryManager.Instance.PlayerInventory);
        shopTextUI.SetText(GetRandomMessage(shopData.sellMessage));
        shopSellUI.Show();
        shopMainButtonsUI.Hide();
    }

    private void OpenSupplies()
    {
        if (shopSuppliesUI == null)
        {
            Debug.LogWarning("Shop : assignez Shop Supplies UI dans l’Inspecteur pour l’onglet fournitures.", this);
            return;
        }

        shopUpgradeUI.Hide(true);
        shopUpgradeBoxUI.Hide();
        shopSellUI.Hide(true);
        shopMainButtonsUI.Hide();
        shopSuppliesUI.Show();
        shopSuppliesUI.RefreshFromShop(shopData);
        shopTextUI.SetText(GetBuySuppliesMessage());
    }

    private void CloseSupplies()
    {
        if (shopSuppliesUI == null)
            return;

        shopSuppliesUI.Hide();
        shopMainButtonsUI.Show();
        shopTextUI.SetText(GetRandomMessage(shopData.welcomeMessage));
    }

    private string GetBuySuppliesMessage()
    {
        if (shopData.buySuppliesMessage != null && shopData.buySuppliesMessage.Count > 0)
            return GetRandomMessage(shopData.buySuppliesMessage);
        return GetRandomMessage(shopData.buyMessage);
    }

    private void PurchaseResource(ResourceType type)
    {
        if (shopData == null || type == ResourceType.None || shopSuppliesUI == null)
            return;

        ShopSO.ShopResourceOffer offer = shopData.GetOfferOrDefault(type);
        if (offer.priceGold <= 0 || offer.amountPerPurchase <= 0)
            return;

        if (ResourceManager.Instance == null)
        {
            Debug.LogError("ResourceManager introuvable — achat fournitures impossible.", this);
            return;
        }

        if (!Money.TryRemoveMoney(offer.priceGold))
        {
            shopTextUI.SetText(GetRandomMessage(shopData.noMoneyMessage));
            if (noMoneySFX)
                SFXManager.Instance.PlaySFX(noMoneySFX);
            return;
        }

        if (purchaseSFX)
            SFXManager.Instance.PlaySFX(purchaseSFX);

        if (type == ResourceType.TravelResources)
        {
            ResourceManager.Instance.AddTravelResource(offer.amountPerPurchase);
        }
        else
        {
            ResourceManager.Instance.AddResource(type, offer.amountPerPurchase, BoatSide.Player);
            ResourceManager.Instance.ApplyBarrelBonuses();
        }

        shopTextUI.SetText(GetRandomMessage(shopData.thankYouMessage));
        shopSuppliesUI.RefreshFromShop(shopData);
    }

    private void CloseSell()
    {
        shopSellUI.Hide();
        shopMainButtonsUI.Show();
        shopTextUI.SetText(GetRandomMessage(shopData.welcomeMessage));
    }

    private void Quit()
    {
        shopTextUI.SetText(GetRandomMessage(shopData.exitMessage));

        shopMainButtonsUI.Hide();
        shopSellUI.Hide(true);
        if (shopSuppliesUI != null)
            shopSuppliesUI.Hide(true);
        shopUpgradeBoxUI.Hide();
        shopUpgradeUI.Hide(true);
        open = false;
        ClearSelection();

        StartCoroutine(DelayedAction(2f, ClosePanel));
    }

    private void ClosePanel()
    {
        if (shopUIManager != null)
        {
            shopUIManager.CloseShop();
            SceneLoader.Load(SceneLoader.Scene.Palos);
            return;
        }

        // Fallback: ferme simplement l'objet parent immédiat si aucun manager n'est fourni.
        if (transform.parent != null)
            transform.parent.gameObject.SetActive(false);
        else
            gameObject.SetActive(false);
    }

    private void InitializeDictionaries()
    {
        if (shopData == null)
        {
            shopData = ShopUtils.GetShop(GameState.CurrentTown);
        }

        maxShopLevels = new Dictionary<BoatStatType, int>();
        foreach (var item in shopData.shopItems)
        {
            if (!maxShopLevels.ContainsKey(item.statType))
                maxShopLevels.Add(item.statType, item.level);
        }

        levelColors = new Dictionary<int, Color>();
        foreach (var entry in statButtonColors)
        {
            if (!levelColors.ContainsKey(entry.level))
                levelColors.Add(entry.level, entry.colour);
        }
    }

    private Color GetColorForLevel(int level)
    {
        if (levelColors.TryGetValue(level, out var color))
            return color;

        return defaultUpgradeColor;
    }

    private string GetRandomMessage(List<string> messages)
    {
        if (messages == null || messages.Count == 0)
            return string.Empty;
        int index = Random.Range(0, messages.Count);
        return messages[index];
    }

    private IEnumerator DelayedAction(float delay, System.Action action)
    {
        yield return new WaitForSeconds(delay);
        action?.Invoke();
    }
}
