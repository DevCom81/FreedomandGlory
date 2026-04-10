using System;
using System.Collections.Generic;
using UnityEngine;

public enum MoralChangeReason
{
    None = 0,
    FoodShortage = 1,
    FoodEnough = 2,
    BattleWon = 3,
    BattleLost = 4,
    Narration = 5
}

public static class MoraleManager
{
    private const int MIN_MORAL = 0;
    private const int MAX_MORAL = 100;
    private const int DEFAULT_MORAL = 100;
    private const int DEFAULT_CREW_MORAL = 100;

    private static readonly Dictionary<Character, int> characterMorals = new();
    private static bool isInitialized;
    private static int crewMoral = DEFAULT_CREW_MORAL;

    public static event Action<Character, int, int, MoralChangeReason> OnCharacterMoralChanged;
    public static event Action<int, int, MoralChangeReason> OnCrewMoralChanged;

    public static void InitializeIfNeeded()
    {
        if (isInitialized)
            return;

        crewMoral = DEFAULT_CREW_MORAL;
        isInitialized = true;
    }

    public static void EnsureCharacterInitialized(Character character)
    {
        InitializeIfNeeded();

        Character key = NormalizeCharacter(character);
        if (key == Character.None || characterMorals.ContainsKey(key))
            return;

        int initialMoral = GetInitialMoralFromStats(key);
        characterMorals[key] = Mathf.Clamp(initialMoral, MIN_MORAL, MAX_MORAL);
    }

    public static int GetCharacterMoral(Character character)
    {
        InitializeIfNeeded();

        Character key = NormalizeCharacter(character);
        if (key == Character.None)
            return DEFAULT_MORAL;

        if (characterMorals.TryGetValue(key, out int value))
            return value;

        return DEFAULT_MORAL;
    }

    public static void SetCharacterMoral(Character character, int value, MoralChangeReason reason = MoralChangeReason.None)
    {
        InitializeIfNeeded();

        Character key = NormalizeCharacter(character);
        if (key == Character.None)
            return;

        int oldValue = GetCharacterMoral(key);
        int newValue = Mathf.Clamp(value, MIN_MORAL, MAX_MORAL);
        characterMorals[key] = newValue;

        if (oldValue != newValue)
            OnCharacterMoralChanged?.Invoke(key, oldValue, newValue, reason);
    }

    public static void AddCharacterMoral(Character character, int delta, MoralChangeReason reason = MoralChangeReason.None)
    {
        int current = GetCharacterMoral(character);
        SetCharacterMoral(character, current + delta, reason);
    }

    public static int GetCrewMoral()
    {
        InitializeIfNeeded();
        return crewMoral;
    }

    public static void SetCrewMoral(int value, MoralChangeReason reason = MoralChangeReason.None)
    {
        InitializeIfNeeded();

        int oldValue = crewMoral;
        crewMoral = Mathf.Clamp(value, MIN_MORAL, MAX_MORAL);

        if (oldValue != crewMoral)
            OnCrewMoralChanged?.Invoke(oldValue, crewMoral, reason);
    }

    public static void AddCrewMoral(int delta, MoralChangeReason reason = MoralChangeReason.None)
    {
        SetCrewMoral(crewMoral + delta, reason);
    }

    public static int GetGlobalMoralSum()
    {
        InitializeIfNeeded();

        int sum = GetCrewMoral();
        for (int i = 0; i < UnlockedCharacters.unlockedCharacters.Count; i++)
        {
            Character character = UnlockedCharacters.unlockedCharacters[i];
            if (character == Character.None)
                continue;

            sum += GetCharacterMoral(character);
        }

        return sum;
    }

    public static void AddMoralToCrewAndUnlockedOfficers(int delta, MoralChangeReason reason = MoralChangeReason.None)
    {
        InitializeIfNeeded();

        AddCrewMoral(delta, reason);
        for (int i = 0; i < UnlockedCharacters.unlockedCharacters.Count; i++)
        {
            Character character = UnlockedCharacters.unlockedCharacters[i];
            if (character == Character.None)
                continue;

            AddCharacterMoral(character, delta, reason);
        }
    }

    public static void Reset()
    {
        characterMorals.Clear();
        crewMoral = DEFAULT_CREW_MORAL;
        isInitialized = false;
    }

    private static int GetInitialMoralFromStats(Character character)
    {
        StatsSO stats = StatsUtils.GetStats(character);
        if (stats == null)
            return DEFAULT_MORAL;

        return stats.moral;
    }

    private static Character NormalizeCharacter(Character character)
    {
        if (character == Character.None)
            return Character.None;

        // Tous les accès des twins partagent la même entrée runtime.
        if (character == Character.Twin)
            return Character.Twin;

        return character;
    }
}
