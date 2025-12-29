using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CrewXPItemUI : MonoBehaviour
{
    [SerializeField] private Image portrait;
    [SerializeField] private TMP_Text xpText;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private Slider xpSlider;

    public void Init(StatsSO stats, Stats stat, int xpGained)
    {
        Levels levels = StatsManager.GetLevels(stats.character);

        portrait.sprite = stats.portrait;

        xpText.text = $"+{xpGained} XP";
        levelText.text = $"Lv {levels.GetStatLevel(stat)}";

        xpSlider.maxValue = 100;
        xpSlider.value = levels.GetStatExperience(stat);
    }
}
