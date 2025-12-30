using UnityEngine;

/// <summary>
/// Affiche les informations d'un officier spécifique dans une page du journal
/// Utilisé pour les pages d'officiers créées dynamiquement
/// </summary>
public class OfficerPageUI : MonoBehaviour
{
    [Header("UI Components")]
    [SerializeField] private StatsCharacterUI characterUI;
    [SerializeField] private StatsRadarChartUI radarChartUI;
    [SerializeField] private SkillLevelUI[] skillLevelUI;

    [Header("Character")]
    [SerializeField] private Character characterToDisplay = Character.None;

    private void OnEnable()
    {
        if (characterToDisplay != Character.None)
        {
            ShowCharacter(characterToDisplay);
        }
    }

    /// <summary>
    /// Configure la page pour afficher un personnage spécifique
    /// </summary>
    public void SetCharacter(Character character)
    {
        characterToDisplay = character;
        ShowCharacter(character);
    }

    /// <summary>
    /// Affiche les informations du personnage
    /// </summary>
    private void ShowCharacter(Character character)
    {
        if (character == Character.None)
            return;

        StatsSO stats = StatsUtils.GetStats(character);
        if (stats == null)
        {
            Debug.LogWarning($"[OfficerPageUI] StatsSO non trouvé pour {character}");
            return;
        }

        Levels levels = StatsManager.GetLevels(character);

        // Configurer l'UI du personnage
        if (characterUI != null)
        {
            characterUI.Setup(stats.portrait, character.ToString(), stats.specialAbilityDescription, stats.moral);
        }

        // Configurer le graphique radar
        if (radarChartUI != null)
        {
            radarChartUI.SetStats(levels);
        }

        // Configurer les niveaux de compétences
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
}

