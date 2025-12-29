using System;

[Serializable]
public class CombatResult
{
    public string EnemyName;
    public bool Victory;
    public int DamageDealt;
    public int DamageTaken;
    public int CrewLost;
    public int LootGained;
    public DateTime Timestamp;
}
