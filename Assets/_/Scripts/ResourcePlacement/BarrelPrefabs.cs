using System;
using UnityEngine;

[CreateAssetMenu(fileName = "BarrelPrefabs", menuName = "ResourcePlacement/Barrel Prefab")]
public class BarrelPrefabs : ScriptableObject
{
    [Serializable]
    public struct BarrelEntry
    {
        public BarrelType type;
        public GameObject prefab;
    }

    public BarrelEntry[] barrels;
}
