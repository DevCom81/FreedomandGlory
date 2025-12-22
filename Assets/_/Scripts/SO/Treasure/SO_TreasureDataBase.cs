using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Loot/Treasure Database", fileName = "SO_TreasureDatabase")]
public class SO_TreasureDatabase : ScriptableObject
{
    public List<SO_Treasure> treasures;

    public SO_Treasure GetRandomTreasure()
    {
        if (treasures == null || treasures.Count == 0)
            return null;

        return treasures[Random.Range(0, treasures.Count)];
    }
}