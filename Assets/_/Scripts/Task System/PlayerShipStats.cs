using UnityEngine;

/// <summary>
/// Attach this on PlayerShip.
/// Reads boat stat levels from BoatStatsManager and applies runtime gameplay bonuses
/// to BoatStateManager (HP, flood capacity, dodge).
/// </summary>
public class PlayerShipStats : MonoBehaviour
{
    [Header("Apply")]
    [SerializeField] private bool applyOnStart = true;
    [SerializeField] private bool refillToMaxOnApply = true;

    [Header("Base Values")]
    [SerializeField] private int baseMaxHP = 100;
    [SerializeField] private float baseMaxWater = 100f;

    [Header("Hull -> Max HP Bonus")]
    [SerializeField] private AnimationCurve hullHpBonusByLevel = new AnimationCurve(
        new Keyframe(0, 0),
        new Keyframe(1, 12),
        new Keyframe(2, 28),
        new Keyframe(3, 48),
        new Keyframe(4, 75),
        new Keyframe(5, 105)
    );

    [Header("FloodControl -> Max Water Bonus")]
    [SerializeField] private AnimationCurve floodWaterBonusByLevel = new AnimationCurve(
        new Keyframe(0, 0),
        new Keyframe(1, 10),
        new Keyframe(2, 22),
        new Keyframe(3, 38),
        new Keyframe(4, 58),
        new Keyframe(5, 82)
    );

    [Header("Maneuvering -> Additional Dodge Bonus (0..1)")]
    [SerializeField] private AnimationCurve maneuveringDodgeBonusByLevel = new AnimationCurve(
        new Keyframe(0, 0f),
        new Keyframe(1, 0.015f),
        new Keyframe(2, 0.03f),
        new Keyframe(3, 0.045f),
        new Keyframe(4, 0.065f),
        new Keyframe(5, 0.09f)
    );

    [Header("Future Hooks (Not Applied Yet)")]
    [SerializeField] private AnimationCurve artilleryDamageMultiplierByLevel = new AnimationCurve(
        new Keyframe(0, 1f),
        new Keyframe(1, 1.06f),
        new Keyframe(2, 1.12f),
        new Keyframe(3, 1.22f),
        new Keyframe(4, 1.34f),
        new Keyframe(5, 1.48f)
    );
    [SerializeField] private AnimationCurve fireControlIncidentMultiplierByLevel = new AnimationCurve(
        new Keyframe(0, 1f),
        new Keyframe(1, 0.95f),
        new Keyframe(2, 0.89f),
        new Keyframe(3, 0.82f),
        new Keyframe(4, 0.75f),
        new Keyframe(5, 0.68f)
    );
    [SerializeField] private AnimationCurve cargoCapacityBonusByLevel = new AnimationCurve(
        new Keyframe(0, 0),
        new Keyframe(1, 25),
        new Keyframe(2, 55),
        new Keyframe(3, 90),
        new Keyframe(4, 130),
        new Keyframe(5, 180)
    );
    [SerializeField] private AnimationCurve cargoBarrelMultiplierByLevel = new AnimationCurve(
        new Keyframe(0, 1f),
        new Keyframe(1, 1.06f),
        new Keyframe(2, 1.12f),
        new Keyframe(3, 1.20f),
        new Keyframe(4, 1.30f),
        new Keyframe(5, 1.40f)
    );

    private void Start()
    {
        if (applyOnStart)
            Apply();
    }

    [ContextMenu("Apply Boat Stats")]
    public void Apply()
    {
        if (BoatStateManager.Instance == null)
            return;

        int hullLevel = BoatStatsManager.GetLevel(BoatStatType.Hull);
        int floodLevel = BoatStatsManager.GetLevel(BoatStatType.FloodControl);
        int maneuveringLevel = BoatStatsManager.GetLevel(BoatStatType.Maneuvering);
        int artilleryLevel = BoatStatsManager.GetLevel(BoatStatType.Artillery);
        int fireControlLevel = BoatStatsManager.GetLevel(BoatStatType.FireControl);
        int cargoLevel = BoatStatsManager.GetLevel(BoatStatType.Cargo);

        int maxHP = baseMaxHP + Mathf.RoundToInt(EvaluateSafe(hullHpBonusByLevel, hullLevel));
        float maxWater = baseMaxWater + EvaluateSafe(floodWaterBonusByLevel, floodLevel);
        float dodgeBonus = EvaluateSafe(maneuveringDodgeBonusByLevel, maneuveringLevel);
        float artilleryDamageMultiplier = EvaluateSafe(artilleryDamageMultiplierByLevel, artilleryLevel);
        float incidentRateMultiplier = EvaluateSafe(fireControlIncidentMultiplierByLevel, fireControlLevel);
        int cargoCapacityBonus = Mathf.RoundToInt(EvaluateSafe(cargoCapacityBonusByLevel, cargoLevel));
        float cargoBarrelMultiplier = EvaluateSafe(cargoBarrelMultiplierByLevel, cargoLevel);

        BoatStateManager.Instance.ConfigurePlayerBoatStats(maxHP, maxWater, dodgeBonus, refillToMaxOnApply);
        BoatStateManager.Instance.ConfigurePlayerCombatStats(artilleryDamageMultiplier, incidentRateMultiplier);

        ResourceManager.EnsureExists();
        if (ResourceManager.Instance != null)
        {
            ResourceManager.Instance.ConfigurePlayerCargoStats(cargoCapacityBonus, cargoBarrelMultiplier, true);
        }
    }

    private float EvaluateSafe(AnimationCurve curve, int level)
    {
        if (curve == null || curve.length == 0)
            return 0f;

        int clamped = Mathf.Clamp(level, 0, 999);
        return curve.Evaluate(clamped);
    }
}

