using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class Shop : MonoBehaviour
{
    [Header("Shop Data")]
    [SerializeField] private ShopSO shopData;

    [Header("UI References")]
    [SerializeField] private ShopGeneralUI shopGeneralUI;
    [SerializeField] private ShopUpgradeUI shopUpgradeUI;
    [SerializeField] private ShopMainButtonsUI shopMainButtonsUI;
    [SerializeField] private ShopUpgradeBoxUI shopUpgradeBoxUI;

    [Header("Colours")]
    [SerializeField] private Color defaultUpgradeColor;
    [SerializeField] private List<StatButtonColors> statButtonColors;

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

    private void OnEnable()
    {
        shopMainButtonsUI.OnBuyButtonClicked += OpenShop;
        shopMainButtonsUI.OnBackButtonClicked += Quit;

        shopUpgradeUI.OnBackButtonClicked += CloseShop;
        shopUpgradeUI.OnStatsButtonClicked += SelectStat;

        shopUpgradeBoxUI.OnBuyClicked += ConfirmPurchase;
    }

    private void OnDisable()
    {
        shopMainButtonsUI.OnBuyButtonClicked -= OpenShop;
        shopMainButtonsUI.OnBackButtonClicked -= Quit;

        shopUpgradeUI.OnBackButtonClicked -= CloseShop;
        shopUpgradeUI.OnStatsButtonClicked -= SelectStat;

        shopUpgradeBoxUI.OnBuyClicked -= ConfirmPurchase;
    }

    private void Awake()
    {
        InitializeDictionaries();
        ClearSelection();
    }

    private void Start()
    {
        shopUpgradeUI.Hide(true);
        shopUpgradeBoxUI.Hide();
        shopMainButtonsUI.Show(true);
        shopGeneralUI.SetShopData(shopData);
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
            return;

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
        shopMainButtonsUI.Hide();
        shopUpgradeUI.Show();
        open = true;
    }

    private void CloseShop()
    {
        shopMainButtonsUI.Show();
        shopUpgradeUI.Hide();
        shopUpgradeBoxUI.Hide();
        ClearSelection();
        open = false;
    }

    private void Quit()
    {
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }

    private void InitializeDictionaries()
    {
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
}
