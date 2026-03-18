using UnityEngine;

[CreateAssetMenu(fileName = "BattleEncounterConfig", menuName = "Pillow/Battle/Encounter Config", order = 1)]
public class SO_BattleEncounterConfig : ScriptableObject
{
    [field: SerializeField] public BattleTag Tag { get; private set; } = BattleTag.Default;
    [field: SerializeField] public GameObject EnemyShipPrefab { get; private set; }
}

