using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Serialization;

public enum Stats
{
    Gunner,
    Firefighter,
    Carpenter,
    Helmsman,
    Plumber
}

[CreateAssetMenu(fileName = "New Stats", menuName = "Skill System/Stats")]
public class StatsSO : ScriptableObject
{
    [Header("Identification")]
    public string characterID;
    public Character character;

    [Header("Présentation")]
    public Sprite portrait;
    public Sprite characterImage;
    public string displayName;
    [TextArea(3, 10)]
    public string specialAbilityDescription;
    public int moral;

    [Header("Prefab")]
    public GameObject prefab;
    [Tooltip("optionnel, a remplir seulement si l'objet est Twin")] public GameObject secondTwinPrefab;


    public List<StatEntry> statEntries;
    public SkillStruct skill;

    [System.Serializable]
    public class StatEntry
    {
        public Stats type;
        [Range(1, StatEntry.MAX_LEVEL)]
        public int multiplier;
        public const int MAX_LEVEL = 3;
    }
}

[System.Serializable]
public class SkillStruct
{
    public ESkill skill;
    public string skillName;
    [TextArea(3, 10)]
    public string skillPassiveDescription;
    [TextArea(3, 10)]
    public string skillActiveDescription;
    public Sprite skillIcon;
    public float value = 1f;
}

public static class StatsUtils
{
    private static Dictionary<Character, StatsSO> statsDictionary;

    public static StatsSO GetStats(Character type)
    {
        if (statsDictionary == null)
        {
            LoadStats();
        }
        statsDictionary.TryGetValue(type, out StatsSO stats);
        return stats;
    }

    private static void LoadStats()
    {
        statsDictionary = new Dictionary<Character, StatsSO>();
        StatsSO[] list = Resources.LoadAll<StatsSO>("StatsSO");

        foreach (var entry in list)
        {
            if (!statsDictionary.ContainsKey(entry.character))
            {
                statsDictionary.Add(entry.character, entry);
            }
        }
    }
}