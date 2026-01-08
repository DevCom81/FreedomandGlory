using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Loot/Treasure Database", fileName = "SO_TreasureDatabase")]
public class SO_TreasureDatabase : ScriptableObject
{
    public List<SO_Treasure> treasures;

    public SO_Treasure GetRandomTreasure(ItemType type)
    {
        if (treasures == null || treasures.Count == 0)
            return null;

        List<SO_Treasure> filtered = new List<SO_Treasure>();

        for (int i = 0; i < treasures.Count; i++)
        {
            if (treasures[i].type == type)
                filtered.Add(treasures[i]);
        }

        if (filtered.Count == 0)
            return null;

        return filtered[Random.Range(0, filtered.Count)];
    }

    public SO_Treasure GetTreasure(string id)
    {
        for (int i = 0; i < treasures.Count; i++)
        {
            if (treasures[i].id == id)
                return treasures[i];
        }
        return null;
    }
}
