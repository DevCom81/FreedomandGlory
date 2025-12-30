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

    private bool isInitialized = false;
    private bool autoInitialize = true; // Par défaut, s'initialise automatiquement

    private void Start()
    {
        if (!autoInitialize)
        {
            return;
        }

        Initialize();
    }

    /// <summary>
    /// Initialise StatsUI manuellement (pour les pages d'officiers créées dynamiquement)
    /// </summary>
    public void Initialize()
    {
        if (isInitialized)
            return;

        if (generalUI != null)
        {
            generalUI.OnLeftButtonClicked += ShowPreviousCharacter;
            generalUI.OnRightButtonClicked += ShowNextCharacter;
        }

        characters = UnlockedCharacters.unlockedCharacters;

        if (characters.Count > 0)
            ShowCharacter(characters[currentCharacterIndex]);

        isInitialized = true;
    }

    /// <summary>
    /// Désactive l'auto-initialisation (pour les pages d'officiers créées dynamiquement)
    /// </summary>
    public void DisableAutoInitialize()
    {
        autoInitialize = false;
    }

    public void ShowCharacter(Character character)
    {
        if (characterUI == null)
        {
            Debug.LogWarning($"[StatsUI] characterUI est null ! Impossible d'afficher {character}");
            return;
        }
        
        if (radarChartUI == null)
        {
            Debug.LogWarning($"[StatsUI] radarChartUI est null ! Impossible d'afficher {character}");
            return;
        }

        StatsSO stats = StatsUtils.GetStats(character);
        Levels levels = StatsManager.GetLevels(character);
        characterUI.Setup(stats.portrait, character.ToString(), stats.specialAbilityDescription, stats.moral);
        radarChartUI.SetStats(levels);

        if (skillLevelUI != null)
        {
            foreach (var skillUI in skillLevelUI)
            {
                if (skillUI != null)
                {
                    skillUI.SetCharacter(character);
                }
            }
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