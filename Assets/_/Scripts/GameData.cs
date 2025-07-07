using Fight;
using UnityEngine;

[CreateAssetMenu(fileName = "GameData", menuName = "Pillow/GameData", order = 0)]
public class GameData : ScriptableObject
{
    [field: SerializeField, Tooltip("Use to define the seed for all random values")]
    public int RandomnessSeed { get; private set; } = 100;
    [field: SerializeField] public int MaxHitPoints { get; private set; } = 100;
    [field: SerializeField] public int MaxFloodPoints { get; private set; } = 100;
    [field: SerializeField] public int DammageCanonTask { get; private set; } = 10;
    [field: SerializeField] public DataSecond[] DataSeconds { get; private set; }
    [field: SerializeField] public DataTask[] DataTasks { get; private set; }
    [field: SerializeField] public DataIncident[] DataIncidents { get; private set; }

    [field: SerializeField] public DataBoat DataBoatPlayer { get; private set; }
    [field: SerializeField] public DataBoat DataBoatEnnemy { get; private set; }
}