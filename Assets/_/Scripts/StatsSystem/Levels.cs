using System.Collections.Generic;
using UnityEngine;

public class Levels
{
    public const int MAX_LEVEL = 10;

    private readonly Dictionary<Stats, int> statsLevel = new ();
    private readonly Dictionary<Stats, int> statsExperience = new ();
    private readonly Dictionary<Stats, int> statMap = new();

    private readonly StatsSO stats;

    public Levels(StatsSO statsSO)
    {
        if (statsSO == null)
            return;

        stats = statsSO;

        for (int i = 0; i < stats.statEntries.Count; i++)
        {
            var entry = stats.statEntries[i];
            statMap[entry.type] = entry.multiplier;
            statsLevel[entry.type] = 1;
            statsExperience[entry.type] = 0;
        }
    }

    public int GetStatLevel(Stats stat)
    {
        return statsLevel[stat];
    }

    public int GetStatExperience(Stats stat)
    {
        return statsExperience[stat];
    }

    public int GetStatMultiplier(Stats stat)
    {
        return statMap.ContainsKey(stat) ? statMap[stat] : 1;
    }

    public void AddExperience(Stats stat, int experience, bool raw = false)
    {
        if (statsLevel[stat] >= MAX_LEVEL)
            return;
        int value = experience;

        if (!raw)
        {
            int multiplier = statMap.ContainsKey(stat) ? statMap[stat] : 1;
            value = (int)(experience * multiplier);
        }

        statsExperience[stat] += value;

        while (statsExperience[stat] >= 100)
        {
            statsExperience[stat] -= 100;
            statsLevel[stat]++;
            Debug.Log("Stat " + stat + " leveled up to " + statsLevel[stat]);
        }
    }
}
