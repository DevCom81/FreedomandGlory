using Unity.Hierarchy;
using UnityEngine;

public enum ERarity
{
    Common,
    Rare,
    Epic,
    Legendary
}

[CreateAssetMenu(menuName = "Loot/Treasure", fileName = "SO_Treasure_")]
public class SO_Treasure : ScriptableObject
{
    [Header("Data")]
    public string id;
    public string displayName;
    public float priceValue;

    [Header("Rarity")]
    [Tooltip("Niveau de rareté de ce trésor")]
    public ERarity rarity = ERarity.Common;

    [Header("Visual")]
    public Sprite icon;
    public Color fallbackColor;
}