using System.Collections.Generic;
using UnityEngine;

public enum Stats
{
    Gunner,
    Firefighter,
    Carpenter
}

[CreateAssetMenu(fileName = "New Stats", menuName = "Skill System/Stats")]
public class StatsSO : ScriptableObject
{
    public Character character;

    [System.Serializable]
    public class StatEntry
    {
        public Stats type;
        public int multiplier;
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
