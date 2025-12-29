using System.Collections.Generic;
using UnityEngine;

public enum BoatStatType
{
    Hull,
    FloodControl,
    Artillery,
    Maneuvering,
    FireControl,
    Cargo
}

[CreateAssetMenu(fileName = "BoatStatsSO", menuName = "Stats System/Boat Stats SO", order = 1)]
public class BoatStatsSO : ScriptableObject
{
    public string boatName;
    public Sprite boatIcon;
    public List<BoatStat> stats;
}

[System.Serializable]
public class BoatStat
{
    public BoatStatType type;
    public List<BoatLevelStat> levels;
}

[System.Serializable]
public class BoatLevelStat
{
    public string name;
    [TextArea(3,10)]
    public string description;
    public int cost;
}

public static class BoatStatsUtils
{
    static BoatStatsSO statsSO;
    static Dictionary<BoatStatType, BoatStat> statMap;
    static bool isLoaded;

    static void EnsureLoaded()
    {
        if (isLoaded)
            return;

        statsSO = Resources.Load<BoatStatsSO>("StatsSO/BoatStats");

        if (statsSO == null)
        {
            Debug.LogError("[BoatStatsUtils] BoatStatsSO non trouvé dans Resources/StatsSO/BoatStats");
            statMap = new Dictionary<BoatStatType, BoatStat>();
            isLoaded = true;
            return;
        }

        statMap = new Dictionary<BoatStatType, BoatStat>();

        for (int i = 0; i < statsSO.stats.Count; i++)
            statMap[statsSO.stats[i].type] = statsSO.stats[i];

        isLoaded = true;
    }

    public static string GetName(BoatStatType type, int level)
    {
        EnsureLoaded();
        if (!statMap.TryGetValue(type, out var stat))
            return string.Empty;
        if (level < 0 || level >= stat.levels.Count)
            return string.Empty;
        return stat.levels[level].name;
    }

    public static string GetDescription(BoatStatType type, int level)
    {
        EnsureLoaded();
        if (!statMap.TryGetValue(type, out var stat))
            return string.Empty;
        if (level < 0 || level >= stat.levels.Count)
            return string.Empty;
        return stat.levels[level].description;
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
