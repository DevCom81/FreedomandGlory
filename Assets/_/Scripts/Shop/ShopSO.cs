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
    public List<string> buySuppliesMessage;
    [TextArea(3,10)]
    public List<string> sellMessage;
    [TextArea(3,10)]
    public List<string> thankYouMessage;
    [TextArea(3,10)]
    public List<string> noMoneyMessage;
    [TextArea(3,10)]
    public List<string> exitMessage;

    public List<ShopStatLevel> shopItems;

    [Header("Fournitures (boulets, planches, eau, vivres)")]
    [Tooltip("Si vide pour un type, Shop utilise des valeurs par défaut (voir GetOfferOrDefault).")]
    public List<ShopResourceOffer> resourceOffers;

    [System.Serializable]
    public class ShopStatLevel
    {
        public int level;
        public BoatStatType statType;
    }

    [System.Serializable]
    public class ShopResourceOffer
    {
        public ResourceType resourceType;
        [Min(1)] public int amountPerPurchase = 10;
        [Min(0)] public int priceGold;
    }

    public ShopResourceOffer GetOfferOrDefault(ResourceType type)
    {
        if (type == ResourceType.None)
            return new ShopResourceOffer { resourceType = type, amountPerPurchase = 0, priceGold = 0 };

        if (resourceOffers != null)
        {
            foreach (var o in resourceOffers)
            {
                if (o != null && o.resourceType == type)
                    return o;
            }
        }

        return new ShopResourceOffer { resourceType = type, amountPerPurchase = 10, priceGold = 100 };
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
