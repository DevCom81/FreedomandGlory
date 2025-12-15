using System.Collections.Generic;
using UnityEngine;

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
    public Character character;
    public Sprite characterSprite;
    [TextArea(3, 10)]
    public string description;

    [System.Serializable]
    public class StatEntry
    {
        public Stats type;
        [Range(1, StatEntry.MAX_LEVEL)]
        public int multiplier;
        public const int MAX_LEVEL = 3;
    }

    public List<StatEntry> statEntries;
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
