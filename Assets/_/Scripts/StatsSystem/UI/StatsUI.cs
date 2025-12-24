using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StatsUI : MonoBehaviour
{
    [SerializeField] private StatsCharacterUI characterUI;
    [SerializeField] private StatsRadarChartUI radarChartUI;
    [SerializeField] private StatsGeneralUI generalUI;
    [SerializeField] private SkillLevelUI[] skillLevelUI;

    private List<Character> characters = new();
    private int currentCharacterIndex = 0;

    private void Start()
    {
        generalUI.OnLeftButtonClicked += ShowPreviousCharacter;
        generalUI.OnRightButtonClicked += ShowNextCharacter;

        characters = UnlockedCharacters.unlockedCharacters;

        if (characters.Count > 0)
            ShowCharacter(characters[currentCharacterIndex]);
    }

    public void ShowCharacter(Character character)
    {
        StatsSO stats = StatsUtils.GetStats(character);
        Levels levels = StatsManager.GetLevels(character);
        characterUI.Setup(stats.portrait, character.ToString(), stats.specialAbilityDescription);
        radarChartUI.SetStats(levels);

        foreach (var skillUI in skillLevelUI)
        {
            skillUI.SetCharacter(character);
        }
    }

    public void ShowNextCharacter()
    {
        if (characters.Count == 0)
            return;
        currentCharacterIndex = (currentCharacterIndex + 1) % characters.Count;
        ShowCharacter(characters[currentCharacterIndex]);
    }

    public void ShowPreviousCharacter()
    {
        if (characters.Count == 0)
            return;
        currentCharacterIndex = (currentCharacterIndex - 1 + characters.Count) % characters.Count;
        ShowCharacter(characters[currentCharacterIndex]);
    }
}