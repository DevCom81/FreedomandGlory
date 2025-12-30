using UnityEngine;
using System;

public enum BoatSide
{
    Player,
    Enemy,
    None
}

[Serializable]
/// Represents the state of a boat
public class BoatState
{
    [Header("Points de Vie")]
    public int maxHP = 100;
    public int currentHP = 100;

    [Header("Eau")]
    public float maxWater = 100f;
    public float waterAmount = 0f;
}

/// Manages the states of player and enemy boats
public class BoatStateManager : MonoBehaviour
{
    public static BoatStateManager Instance { get; private set; }

    [Header("États des bateaux")]
    [SerializeField] private BoatState playerBoat = new BoatState();
    [SerializeField] private BoatState enemyBoat = new BoatState();

    public event Action<BoatSide, int> OnHPChanged;
    public event Action<BoatSide, float> OnWaterChanged;

    [Header("Dodge Settings")]
    [Range(0f, 1f)][SerializeField] private float baseDodgeChancePlayer = 0.05f;
    [Range(0f, 1f)][SerializeField] private float baseDodgeChanceEnemy = 0.05f;
    [Range(0f, 1f)][SerializeField] private float rudderDodgeBonus = 0.15f;

    [Header("Tutorial Water Cap")]
    [SerializeField] private float tutorialMaxWater = 60f;

    private bool _playerRudderManned = false;
    private bool _enemyRudderManned = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    // Adds water to the specified boat side
    public void AddWater(BoatSide side, float amount)
    {
        if (amount <= 0f) return;

        var boat = GetBoat(side);
        float before = boat.waterAmount;

        float cap = boat.maxWater;

        if (FindAnyObjectByType<TutorialManager>() != null)
            cap = Mathf.Min(cap, tutorialMaxWater);

        boat.waterAmount = Mathf.Min(cap, boat.waterAmount + amount);

        if (boat.waterAmount != before)
            OnWaterChanged?.Invoke(side, boat.waterAmount);
    }

    // Pumps water out of the specified boat side
    public float PumpWater(BoatSide side, float amount)
    {
        var boat = GetBoat(side);
        float removed = Mathf.Min(amount, boat.waterAmount);
        if (removed <= 0f) return 0f;
        boat.waterAmount -= removed;
        boat.waterAmount = Mathf.Max(0, boat.waterAmount);
        OnWaterChanged?.Invoke(side, boat.waterAmount);
        return removed;
    }

    // Damages the specified boat side
    public void Damage(BoatSide side, int amount)
    {
        var boat = GetBoat(side);
        int before = boat.currentHP;
        boat.currentHP = Mathf.Max(0, boat.currentHP - Mathf.Max(0, amount));
        if (boat.currentHP != before)
            OnHPChanged?.Invoke(side, boat.currentHP);
    }

    public BoatState GetBoat(BoatSide side) => side == BoatSide.Player ? playerBoat : enemyBoat;

    public void SetRudderManned(BoatSide side, bool manned)
    {
        if (side == BoatSide.Player) _playerRudderManned = manned;
        else if (side == BoatSide.Enemy) _enemyRudderManned = manned;
    }

    public float GetDodgeChance(BoatSide side)
    {
        float baseChance = (side == BoatSide.Player)
            ? baseDodgeChancePlayer
            : baseDodgeChanceEnemy;

        bool rudderManned = (side == BoatSide.Player)
            ? _playerRudderManned
            : _enemyRudderManned;

        float chance = baseChance + (rudderManned ? rudderDodgeBonus : 0f);

        // Only safety clamp to valid probability range
        return Mathf.Clamp01(chance);
    }

    public bool RollDodge(BoatSide side)
    {
        return UnityEngine.Random.value < GetDodgeChance(side);
    }
}
