using System.Collections.Generic;
using UnityEngine;

public enum Stats
{

}

[CreateAssetMenu(fileName = "New Stats", menuName = "Skill System/Stats")]
public class StatsSO : ScriptableObject
{
    public struct StatEntry
    {
        public Stats type;
        public int muliplier;
    }

    public List<StatEntry> statEntries = new();
}
