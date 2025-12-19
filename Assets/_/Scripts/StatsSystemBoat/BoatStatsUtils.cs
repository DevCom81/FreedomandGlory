using System.Collections.Generic;
using UnityEngine;

public static class BoatStatsUtils
{
    static BoatStatsSO statsSO;
    static Dictionary<BoatStatType, BoatStat> statMap;
    static bool isLoaded;

    static void EnsureLoaded()
    {
        if (isLoaded)
            return;

        statsSO = Resources.Load<BoatStatsSO>("BoatStats/BasicBoat");

        statMap = new Dictionary<BoatStatType, BoatStat>();

        for (int i = 0; i < statsSO.stats.Count; i++)
            statMap[statsSO.stats[i].type] = statsSO.stats[i];

        isLoaded = true;
    }

    public static int GetValue(BoatStatType type, int level)
    {
        EnsureLoaded();

        if (!statMap.TryGetValue(type, out var stat))
            return 0;

        if (level < 0 || level >= stat.levels.Count)
            return 0;

        return stat.levels[level].level;
    }

    public static int GetCost(BoatStatType type, int level)
    {
        EnsureLoaded();

        if (!statMap.TryGetValue(type, out var stat))
            return 0;

        if (level < 0 || level >= stat.levels.Count)
            return 0;

        return stat.levels[level].cost;
    }

    public static int GetMaxLevel(BoatStatType type)
    {
        EnsureLoaded();

        if (!statMap.TryGetValue(type, out var stat))
            return 0;

        return stat.levels.Count;
    }
}
