using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Tracks per-crew task performance during a battle (repairs, fire extinguishes).
/// Reset at battle start; queried at battle end for point distribution.
/// </summary>
public static class BattleTaskPerformanceTracker
{
    private static readonly Dictionary<AIController, int> _repairs = new();
    private static readonly Dictionary<AIController, int> _extinguishes = new();

    public static void Reset()
    {
        _repairs.Clear();
        _extinguishes.Clear();
    }

    public static void RegisterCompletedTask(AIController crew, ObjectAction action)
    {
        if (crew == null) return;

        switch (action)
        {
            case ObjectAction.RepairShip:
                _repairs[crew] = GetCount(_repairs, crew) + 1;
                break;
            case ObjectAction.ExtinguishFire:
                _extinguishes[crew] = GetCount(_extinguishes, crew) + 1;
                break;
        }
    }

    public static IReadOnlyDictionary<AIController, int> Repairs => _repairs;
    public static IReadOnlyDictionary<AIController, int> Extinguishes => _extinguishes;

    public static List<AIController> GetTopRepairers()
    {
        return GetTop(_repairs);
    }

    public static List<AIController> GetTopFirefighters()
    {
        return GetTop(_extinguishes);
    }

    private static int GetCount(Dictionary<AIController, int> dict, AIController crew)
    {
        return dict.TryGetValue(crew, out var v) ? v : 0;
    }

    private static List<AIController> GetTop(Dictionary<AIController, int> dict)
    {
        if (dict.Count == 0) return new List<AIController>();

        int max = dict.Values.Max();
        if (max <= 0) return new List<AIController>();

        // Reward ALL ties.
        return dict.Where(kvp => kvp.Key != null && kvp.Value == max).Select(kvp => kvp.Key).ToList();
    }
}

