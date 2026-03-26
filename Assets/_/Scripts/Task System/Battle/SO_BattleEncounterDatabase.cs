using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BattleEncounterDatabase", menuName = "Pillow/Battle/Encounter Database", order = 2)]
public class SO_BattleEncounterDatabase : ScriptableObject
{
    [SerializeField] private List<SO_BattleEncounterConfig> entries = new List<SO_BattleEncounterConfig>();

    public SO_BattleEncounterConfig Get(BattleTag tag)
    {
        for (int i = 0; i < entries.Count; i++)
        {
            SO_BattleEncounterConfig entry = entries[i];
            if (entry != null && entry.Tag == tag)
                return entry;
        }

        return null;
    }
}

