using System.Collections.Generic;
using UnityEngine;

public class Levels
{
    public const int MAX_LEVEL = 5;
    private const int BASE_XP_TO_LEVEL = 50;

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

        while (statsLevel[stat] < MAX_LEVEL && statsExperience[stat] >= GetXPToNextLevel(statsLevel[stat]))
        {
            statsExperience[stat] -= GetXPToNextLevel(statsLevel[stat]);
            statsLevel[stat]++;
            Debug.Log("Stat " + stat + " leveled up to " + statsLevel[stat]);
        }
    }

    /// <summary>
    /// Increasing difficulty: each next point requires more XP.
    /// Level 1->2 is easier than 4->5.
    /// </summary>
    private int GetXPToNextLevel(int currentLevel)
    {
        currentLevel = Mathf.Clamp(currentLevel, 1, MAX_LEVEL);
        return BASE_XP_TO_LEVEL * currentLevel; // 50, 100, 150, 200...
    }

    public IReadOnlyDictionary<Stats, int> GetAllLevels() => statsLevel;
    public IReadOnlyDictionary<Stats, int> GetAllExperiences() => statsExperience;

    public void SetStatLevel(Stats stat, int level)
    {
        if (!statsLevel.ContainsKey(stat)) return;
        statsLevel[stat] = Mathf.Clamp(level, 1, MAX_LEVEL);
    }

    public void SetStatExperience(Stats stat, int xp)
    {
        if (!statsExperience.ContainsKey(stat)) return;
        statsExperience[stat] = Mathf.Max(0, xp);
    }

    /// <summary>
    /// Adds a "point" directly to the level of a stat (used for end-of-battle point distribution).
    /// Clamped to [1..MAX_LEVEL].
    /// </summary>
    public void AddStatPoint(Stats stat, int points = 1)
    {
        if (points <= 0) return;
        if (!statsLevel.ContainsKey(stat))
        {
            statsLevel[stat] = 1;
            statsExperience[stat] = 0;
        }

        statsLevel[stat] = Mathf.Clamp(statsLevel[stat] + points, 1, MAX_LEVEL);
    }
}
