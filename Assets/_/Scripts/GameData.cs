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
    [field: SerializeField] public float CanonBallInitSpeed { get; private set; } = 9.5f;
}