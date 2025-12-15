using System.Collections.Generic;
using UnityEngine;

public class TestingStats : MonoBehaviour
{
    [SerializeField] private List<Character> charactersToUnlock = new();
    [SerializeField] private List<EXPGiver> expGivers = new();

    private void Start()
    {
        UnlockedCharacters.Reset();
        UnlockCharacters();
        ApplyEXP();
    }

    private void UnlockCharacters()
    {
        foreach (Character character in charactersToUnlock)
        {
            UnlockedCharacters.UnlockCharacter(character);
        }
    }

    private void ApplyEXP()
    {
        foreach (EXPGiver giver in expGivers)
        {
            Levels levels = StatsManager.GetLevels(giver.character);

            foreach (StatsAmount statsAmount in giver.statsToGive)
            {
                levels.AddExperience(statsAmount.stat, statsAmount.amount, true);
            }
        }
    }
}

[System.Serializable]
public class EXPGiver
{
    public Character character;
    public List<StatsAmount> statsToGive = new();
}

[System.Serializable]
public class StatsAmount
{
    public Stats stat;
    public int amount;
}
