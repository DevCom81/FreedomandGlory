using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class BarrelPlacementUtils
{
    private const string barrelPrefabPath = "BarrelPrefabs";
    private static Dictionary<BarrelType, GameObject> barrelCache = new();

    private static void InitializeCache()
    {
        BarrelPrefabs barrelPrefab = Resources.Load<BarrelPrefabs>(barrelPrefabPath);
        if (barrelPrefab != null)
        {
            foreach (var entry in barrelPrefab.barrels)
            {
                if (!barrelCache.ContainsKey(entry.type))
                {
                    barrelCache[entry.type] = entry.prefab;
                }
            }
        }
    }

    public static GameObject GetBarrelOfType(BarrelType type)
    {
        if (barrelCache.Count == 0)
        {
            InitializeCache();
        }
        if (barrelCache.TryGetValue(type, out GameObject prefab))
        {
            return GameObject.Instantiate(prefab);
        }
        return null;
    }
}
