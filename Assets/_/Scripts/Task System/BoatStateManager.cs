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

    [Header("Paramètres dégâts eau")]
    public float waterOverflowDamageInterval = 2f;
    public int overflowDamage = 1;

    private float _overflowTimer;

    // Handles overflow damage over time
    public void TickOverflow(float deltaTime, Action onTakeDamage)
    {
        if (waterAmount <= maxWater) return;
        _overflowTimer += deltaTime;
        if (_overflowTimer >= waterOverflowDamageInterval)
        {
            _overflowTimer = 0f;
            currentHP = Mathf.Max(0, currentHP - overflowDamage);
            onTakeDamage?.Invoke();
        }
    }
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

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Update()
    {
        playerBoat.TickOverflow(Time.deltaTime, () => OnHPChanged?.Invoke(BoatSide.Player, playerBoat.currentHP));
        enemyBoat.TickOverflow(Time.deltaTime, () => OnHPChanged?.Invoke(BoatSide.Enemy, enemyBoat.currentHP));
    }

    // Adds water to the specified boat side
    public void AddWater(BoatSide side, float amount)
    {
        if (amount <= 0f) return;
        var boat = GetBoat(side);
        float before = boat.waterAmount;
        boat.waterAmount = Mathf.Min(boat.maxWater, boat.waterAmount + amount);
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
}
