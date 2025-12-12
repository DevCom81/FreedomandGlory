using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ____TestingStats : MonoBehaviour
{
    [SerializeField] private List<Character> charactersToUnlock = new();

    private void Awake()
    {
        UnlockedCharacters.Reset();
        UnlockCharacters();
    }

    private void UnlockCharacters()
    {
        foreach (Character character in charactersToUnlock)
        {
            UnlockedCharacters.UnlockCharacter(character);
        }
    }
}
