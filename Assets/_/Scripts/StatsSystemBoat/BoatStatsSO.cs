using System.Collections.Generic;
using UnityEngine;

public enum BoatStatType
{
    MaxHealth,
    MaxWater,
    Damage,
    Speed,
    Aim,
    BarrelSize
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
    public int value;
    public int cost;
}
