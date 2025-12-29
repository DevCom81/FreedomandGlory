using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class SkillLevelUI : MonoBehaviour
{
    [Header("Stat affichée")]
    [SerializeField] private Stats statType;

    [Header("Icons")]
    [SerializeField] private Image[] icons;

    [Header("Sprites")]
    [SerializeField] private Sprite coloredIcon;
    [SerializeField] private Sprite greyedIcon;

    [Header("Initialisation")]
    [SerializeField] private Character initialCharacter = Character.None;

    private Character currentCharacter = Character.None;

    // Called when the object becomes enabled and active
    private void OnEnable()
    {
        if (currentCharacter == Character.None && initialCharacter != Character.None)
        {
            SetCharacter(initialCharacter);
        }
        else
        {
            Refresh();
        }
    }

    // Sets the character whose skill level is to be displayed
    public void SetCharacter(Character character)
    {
        currentCharacter = character;
        Refresh();
    }

    // Refreshes the UI to reflect the current skill level
    private void Refresh()
    {
        var levels = StatsManager.GetLevels(currentCharacter);
        if (levels == null)
        {
            SetIcons(0);
            return;
        }

        int level = levels.GetStatLevel(statType);
        SetIcons(level);
    }

    // Updates the icons based on the skill level
    private void SetIcons(int level)
    {
        if (icons == null || icons.Length == 0) return;

        level = Mathf.Clamp(level, 0, Levels.MAX_LEVEL);

        for (int i = 0; i < icons.Length; i++)
        {
            icons[i].sprite = i < level ? coloredIcon : greyedIcon;
        }
    }
}