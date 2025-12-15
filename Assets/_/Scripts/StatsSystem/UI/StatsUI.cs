using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StatsUI : MonoBehaviour
{
    [SerializeField] private StatsCharacterUI characterUI;
    [SerializeField] private StatsRadarChartUI radarChartUI;
    [SerializeField] private StatsGeneralUI generalUI;

    private List<Character> characters = new();
    private int currentCharacterIndex = 0;

    private void Awake()
    {
        if (characterUI == null)
            Debug.LogError("StatsUI: characterUI is not assigned in the inspector.");
        if (radarChartUI == null)
            Debug.LogError("StatsUI: radarChartUI is not assigned in the inspector.");
        if (generalUI == null)
            Debug.LogError("StatsUI: generalUI is not assigned in the inspector.");
    }

    private void Start()
    {
        generalUI.OnLeftButtonClicked += ShowPreviousCharacter;
        generalUI.OnRightButtonClicked += ShowNextCharacter;

        characters = UnlockedCharacters.unlockedCharacters;
        ShowCharacter(characters[currentCharacterIndex]);
    }

    public void ShowCharacter(Character character)
    {
        StatsSO stats = StatsUtils.GetStats(character);
        Levels levels = StatsManager.GetLevels(character);
        characterUI.Setup(stats.characterSprite, character.ToString(), stats.description);
        radarChartUI.SetStats(levels);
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
