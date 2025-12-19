using System.Collections;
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

    [Header("Runtime State")]
    private Dictionary<BoatStatType, int> statLevels;
    private bool open = false;

    public bool IsOpen => open;
    public Dictionary<BoatStatType, int> StatLevels => statLevels;

    private void Awake()
    {
        shopMainButtonsUI.OnBuyButtonClicked += OpenShop;
        shopMainButtonsUI.OnBackButtonClicked += Quit;

        shopUpgradeUI.OnBackButtonClicked += CloseShop;
        shopUpgradeUI.OnStatsButtonClicked += (BoatStatType statType) =>
        {
            Debug.Log(
                statLevels.ContainsKey(statType)
                ? $"Stat button clicked: {statType} | Max upgrade: {statLevels[statType]}"
                : $"Stat button clicked: {statType} | Stat can't be upgraded in this shop"
            );
        };

        InitializeDictionary();
    }

    private void Start()
    {
        shopUpgradeUI.Hide(true);
        shopMainButtonsUI.Show(true);
        shopUpgradeUI.SetAvailableButtons(StatLevels);
        shopGeneralUI.SetShopData(shopData);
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

    private void InitializeDictionary()
    {
        statLevels = new Dictionary<BoatStatType, int>();

        foreach (var item in shopData.shopItems)
        {
            if (!statLevels.ContainsKey(item.statType))
            {
                statLevels.Add(item.statType, item.level);
            }
            else if (item.level > statLevels[item.statType])
            {
                statLevels[item.statType] = item.level;
            }
        }
    }
}
