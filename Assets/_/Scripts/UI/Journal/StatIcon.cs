using UnityEngine;
using UnityEngine.UI;

public enum StatType
{
    Force,
    Defense,
    Intelligence,
    Speed
}

public class StatIcon : MonoBehaviour
{
    public Image iconImage;

    [Header("Assign Sprites for each Stat")]
    public Sprite forceSprite;
    public Sprite defenseSprite;
    public Sprite intelligenceSprite;
    public Sprite speedSprite;

    // Méthode pour définir l’icône selon le type
    public void SetStatType(StatType statType)
    {
        if (iconImage == null) return;

        switch (statType)
        {
            case StatType.Force:
                iconImage.sprite = forceSprite;
                break;
            case StatType.Defense:
                iconImage.sprite = defenseSprite;
                break;
            case StatType.Intelligence:
                iconImage.sprite = intelligenceSprite;
                break;
            case StatType.Speed:
                iconImage.sprite = speedSprite;
                break;
        }
    }
}
