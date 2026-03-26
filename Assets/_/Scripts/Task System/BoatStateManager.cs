using UnityEngine;
using System;
using System.Collections.Generic;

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
    private float _playerAdditionalDodgeBonus = 0f;
    private float _enemyAdditionalDodgeBonus = 0f;
    private float _playerArtilleryDamageMultiplier = 1f;
    private float _playerIncidentRateMultiplier = 1f;

    private List<SkillStruct> characterSkills = new();

    private void Awake()
    {
        if (Instance && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        GetSkills();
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

        amount = ApplyDamageSkills(side, amount);
        int applied = Mathf.Max(0, amount);

        int minHp = IsTutorialRunning() ? 1 : 0;

        boat.currentHP = Mathf.Max(minHp, boat.currentHP - applied);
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
        if (side == BoatSide.Player)
            chance += _playerAdditionalDodgeBonus;
        else if (side == BoatSide.Enemy)
            chance += _enemyAdditionalDodgeBonus;

        // Only safety clamp to valid probability range
        return Mathf.Clamp01(chance);
    }

    public bool RollDodge(BoatSide side)
    {
        return UnityEngine.Random.value < GetDodgeChance(side);
    }

    private void GetSkills()
    {
        foreach(var crew in CrewManagerSelection.Instance.selectedCrew)
        {
            if (crew != null && crew.skill != null)
                characterSkills.Add(crew.skill);
        }
    }

    private int ApplyDamageSkills(BoatSide side, int amount)
    {
        if (side == BoatSide.Enemy)
        {
            SkillStruct northernPowerSkill = characterSkills
                .Find(s => s != null && s.skill == ESkill.NorthernPower);

            if (northernPowerSkill != null)
            {
                amount = Mathf.RoundToInt(amount * northernPowerSkill.value);
            }
        }

        return amount;
    }

    public float ApplyIncidentRateSkills(BoatSide side, float amount)
    {
        if (side == BoatSide.Player)
        {
            SkillStruct luckySkill = characterSkills
                .Find(s => s != null && s.skill == ESkill.Lucky);

            if (luckySkill != null)
            {
                amount = amount * luckySkill.value;
            }

            amount *= _playerIncidentRateMultiplier;
        }

        return amount;
    }

    public float ApplyCannonDamageStats(BoatSide attackerSide, float baseDamage)
    {
        if (attackerSide == BoatSide.Player)
            return baseDamage * _playerArtilleryDamageMultiplier;

        return baseDamage;
    }

    public float GetSpeedMultiplier(BoatSide side)
    {
        if (side == BoatSide.Player)
        {
            SkillStruct excited = characterSkills
                .Find(s => s != null && s.skill == ESkill.Excited);

            if (excited != null)
            {
                return excited.value;
            }
        }

        return 1f;
    }

    public void ConfigurePlayerBoatStats(int maxHP, float maxWater, float additionalDodgeBonus = 0f, bool refillToMax = true)
    {
        playerBoat.maxHP = Mathf.Max(1, maxHP);
        playerBoat.maxWater = Mathf.Max(1f, maxWater);

        if (refillToMax)
        {
            playerBoat.currentHP = playerBoat.maxHP;
            playerBoat.waterAmount = Mathf.Min(playerBoat.waterAmount, playerBoat.maxWater);
            OnHPChanged?.Invoke(BoatSide.Player, playerBoat.currentHP);
            OnWaterChanged?.Invoke(BoatSide.Player, playerBoat.waterAmount);
        }
        else
        {
            playerBoat.currentHP = Mathf.Clamp(playerBoat.currentHP, 0, playerBoat.maxHP);
            playerBoat.waterAmount = Mathf.Clamp(playerBoat.waterAmount, 0f, playerBoat.maxWater);
            OnHPChanged?.Invoke(BoatSide.Player, playerBoat.currentHP);
            OnWaterChanged?.Invoke(BoatSide.Player, playerBoat.waterAmount);
        }

        _playerAdditionalDodgeBonus = Mathf.Clamp(additionalDodgeBonus, 0f, 1f);
    }

    public void ConfigurePlayerCombatStats(float artilleryDamageMultiplier, float incidentRateMultiplier)
    {
        _playerArtilleryDamageMultiplier = Mathf.Max(0.1f, artilleryDamageMultiplier);
        _playerIncidentRateMultiplier = Mathf.Max(0f, incidentRateMultiplier);
    }

    /// <summary>
    /// Configures enemy boat HP + dodge bonus for the current battle.
    /// </summary>
    public void ConfigureEnemyBoatStats(int maxHP, float additionalDodgeBonus = 0f)
    {
        if (maxHP > 0)
        {
            enemyBoat.maxHP = Mathf.Max(1, maxHP);
            enemyBoat.currentHP = enemyBoat.maxHP;
            OnHPChanged?.Invoke(BoatSide.Enemy, enemyBoat.currentHP);
        }

        _enemyAdditionalDodgeBonus = Mathf.Clamp(additionalDodgeBonus, 0f, 1f);
    }

    private bool IsTutorialRunning()
    {
        var tm = FindAnyObjectByType<TutorialManager>();
        return tm != null && tm.TutorialActive;
    }
}