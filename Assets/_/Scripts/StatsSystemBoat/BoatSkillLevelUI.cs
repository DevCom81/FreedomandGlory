using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Affiche le niveau d'une stat de bateau avec des icônes
/// Similaire à SkillLevelUI mais pour les stats de bateau
/// </summary>
public class BoatSkillLevelUI : MonoBehaviour
{
    [Header("Stat affichée")]
    [SerializeField] private BoatStatType statType;

    [Header("Icons")]
    [SerializeField] private Image[] icons;

    [Header("Sprites")]
    [SerializeField] private Sprite coloredIcon;
    [SerializeField] private Sprite greyedIcon;

    // Called when the object becomes enabled and active
    private void OnEnable()
    {
        Refresh();
    }

    // Refreshes the UI to reflect the current skill level
    public void Refresh()
    {
        int level = BoatStatsManager.GetLevel(statType);
        int maxLevel = BoatStatsUtils.GetMaxLevel(statType);
        
        // Ne pas afficher si la stat n'existe pas dans le SO
        if (maxLevel == 0)
        {
            SetIcons(0);
            return;
        }

        SetIcons(level);
    }

    // Updates the icons based on the skill level
    private void SetIcons(int level)
    {
        if (icons == null || icons.Length == 0) return;

        int maxLevel = BoatStatsUtils.GetMaxLevel(statType);
        if (maxLevel == 0) maxLevel = 5; // Valeur par défaut si la stat n'existe pas
        
        level = Mathf.Clamp(level, 0, maxLevel);

        for (int i = 0; i < icons.Length; i++)
        {
            if (icons[i] != null)
            {
                icons[i].sprite = i < level ? coloredIcon : greyedIcon;
            }
        }
    }

    /// <summary>
    /// Définit le type de stat à afficher
    /// </summary>
    public void SetStatType(BoatStatType type)
    {
        statType = type;
        Refresh();
    }
}

