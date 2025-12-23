using System.Collections.Generic;

public static class BoatStatsManager
{
    static Dictionary<BoatStatType, int> levels;

    static void EnsureInit()
    {
        if (levels != null)
            return;

        levels = new Dictionary<BoatStatType, int>();

        foreach (BoatStatType type in System.Enum.GetValues(typeof(BoatStatType)))
            levels[type] = 0;
    }

    public static Dictionary<BoatStatType, int> GetAllLevels()
    {
        EnsureInit();
        return new Dictionary<BoatStatType, int>(levels);
    }

    public static int GetLevel(BoatStatType type)
    {
        EnsureInit();
        return levels[type];
    }

    public static void SetLevel(BoatStatType type, int level)
    {
        EnsureInit();
        levels[type] = level;
    }

    public static bool CanUpgrade(BoatStatType type)
    {
        EnsureInit();

        int level = levels[type];
        int max = BoatStatsUtils.GetMaxLevel(type);

        return level + 1 < max;
    }

    public static int GetUpgradeCost(BoatStatType type)
    {
        EnsureInit();

        int level = levels[type];
        return BoatStatsUtils.GetCost(type, level + 1);
    }

    public static void Upgrade(BoatStatType type)
    {
        EnsureInit();

        if (!CanUpgrade(type))
            return;

        levels[type]++;
    }
}
