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

    private Character currentCharacter;

    public void SetCharacter(Character character)
    {
        currentCharacter = character;
        Refresh();
    }

    private void Refresh()
    {
        StatsSO statsSO = StatsUtils.GetStats(currentCharacter);

        if (statsSO == null)
        {
            SetIcons(0);
            return;
        }

        var stat = statsSO.statEntries
            .FirstOrDefault(s => s.type == statType);

        int level = stat != null ? stat.multiplier : 0;
        SetIcons(level);
    }

    private void SetIcons(int level)
    {
        level = Mathf.Clamp(level, 0, StatsSO.StatEntry.MAX_LEVEL);

        for (int i = 0; i < icons.Length; i++)
        {
            icons[i].sprite = i < level ? coloredIcon : greyedIcon;
        }
    }
}