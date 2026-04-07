using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class UnlockedCharacters
{
    public static List<Character> unlockedCharacters { get; private set; } = new List<Character>();

    public static void UnlockCharacter(Character character)
    {
        if (character == Character.None)
            return;

        if (unlockedCharacters.Contains(character))
            return;

        unlockedCharacters.Add(character);
        MoraleManager.EnsureCharacterInitialized(character);
    }

    public static bool IsCharacterUnlocked(Character character)
    {
        return unlockedCharacters.Contains(character);
    }

    public static void Reset()
    {
        unlockedCharacters.Clear();
        MoraleManager.Reset();
    }
}
