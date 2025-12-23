using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Town
{
    Palos,
    Canaries
}

[CreateAssetMenu(fileName = "New Shop", menuName = "Shop/Shop Data")]
public class ShopSO : ScriptableObject
{
    public Town town;
    public Sprite background;
    public Sprite salesman;
    [TextArea]
    public string firstTimeMessage;
    [TextArea(3,10)] 
    public List<string> welcomeMessage;
    [TextArea(3,10)]
    public List<string> talkMessage;
    [TextArea(3,10)]
    public List<string> buyMessage;
    [TextArea(3,10)]
    public List<string> sellMessage;
    [TextArea(3,10)]
    public List<string> thankYouMessage;
    [TextArea(3,10)]
    public List<string> noMoneyMessage;
    [TextArea(3,10)]
    public List<string> exitMessage;

    public List<ShopStatLevel> shopItems;

    [System.Serializable]
    public class ShopStatLevel
    {
        public int level;
        public BoatStatType statType;
    }
}

public static class ShopUtils
{
    private static Dictionary<Town, ShopSO> shopDictionary;
    private static bool isLoaded = false;

    public static ShopSO GetShop(Town town)
    {
        if (!isLoaded)
        {
            LoadShops();
        }

        shopDictionary.TryGetValue(town, out ShopSO shop);
        return shop;
    }

    private static void LoadShops()
    {
        shopDictionary = new Dictionary<Town, ShopSO>();
        ShopSO[] list = Resources.LoadAll<ShopSO>("ShopSO");

        foreach (var entry in list)
        {
            if (!shopDictionary.ContainsKey(entry.town))
            {
                shopDictionary.Add(entry.town, entry);
            }
        }

        isLoaded = true;
    }
}
