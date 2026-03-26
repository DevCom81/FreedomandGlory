using UnityEngine;

[CreateAssetMenu(fileName = "BattleEncounterConfig", menuName = "Pillow/Battle/Encounter Config", order = 1)]
public class SO_BattleEncounterConfig : ScriptableObject
{
    [field: SerializeField] public BattleTag Tag { get; private set; } = BattleTag.Default;
    [field: SerializeField] public GameObject EnemyShipPrefab { get; private set; }

    [Header("Enemy Scaling (optional, overrides scene/prefab defaults)")]
    [Tooltip("Number of active enemy crew slots (matelots). -1 means keep prefab/scene setup.")]
    [SerializeField] public int EnemyCrewCount = -1;

    [Tooltip("Number of active enemy cannons. -1 means keep prefab/scene setup.")]
    [SerializeField] public int EnemyCannonCount = -1;

    [Tooltip("Enemy max HP. -1 means keep prefab/scene setup.")]
    [SerializeField] public int EnemyMaxHP = -1;

    [Tooltip("Additional dodge chance for the enemy boat (additive to the base).")]
    [SerializeField] public float EnemyDodgeChanceBonus = 0f;
}

