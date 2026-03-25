using UnityEngine;

/// <summary>
/// Attach this on the Battletest scene and assign:
/// - a battle encounter database
/// - a parent transform where the enemy ship prefab should be instantiated
/// It consumes the pending BattleTag set before scene load.
/// </summary>
public class BattleEncounterApplier : MonoBehaviour
{
    [SerializeField] private SO_BattleEncounterDatabase database;
    [SerializeField] private Transform enemyShipSpawnRoot;
    [SerializeField] private bool applyOnStart = true;

    private void Start()
    {
        if (!applyOnStart)
            return;

        ApplyPendingTag();
    }

    [ContextMenu("Apply Pending Battle Tag")]
    public void ApplyPendingTag()
    {
        BattleTag tag = BattleRuntimeContext.ConsumePendingBattleTag();
        Apply(tag);
    }

    public void Apply(BattleTag tag)
    {
        if (database == null || enemyShipSpawnRoot == null)
            return;

        SO_BattleEncounterConfig config = database.Get(tag);
        if (config == null || config.EnemyShipPrefab == null)
            return;

        ClearChildren();
        GameObject spawned = Instantiate(
            config.EnemyShipPrefab,
            enemyShipSpawnRoot.position,
            enemyShipSpawnRoot.rotation,
            enemyShipSpawnRoot);

        ApplyEnemyScaling(config, spawned);
    }

    private void ApplyEnemyScaling(SO_BattleEncounterConfig config, GameObject spawned)
    {
        if (config == null)
            return;

        if (spawned != null)
        {
            // Scale crew slots and cannons inside the enemy prefab.
            var crewsManager = spawned.GetComponentInChildren<EnemyCrewsManager>(true);
            if (crewsManager != null)
            {
                crewsManager.ApplyEncounterScaling(config.EnemyCrewCount, config.EnemyCannonCount);
            }
        }

        // Scale enemy boat HP + dodge on the shared BoatStateManager.
        var boatStateManager = FindAnyObjectByType<BoatStateManager>();
        boatStateManager?.ConfigureEnemyBoatStats(config.EnemyMaxHP, config.EnemyDodgeChanceBonus);
    }

    private void ClearChildren()
    {
        for (int i = enemyShipSpawnRoot.childCount - 1; i >= 0; i--)
        {
            Transform child = enemyShipSpawnRoot.GetChild(i);
            Destroy(child.gameObject);
        }
    }
}

