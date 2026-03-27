using System.Collections.Generic;

public enum Character
{
    None,
    Javier,
    Valka,
    Matelot1,
    Matelot2,
    Matelot3,
    Florian,
    Twin,
    Alejandro,
    AroldSmith,
    AshenWolf
}

public static class StatsManager
{
    static Dictionary<Character, Levels> characterLevels = new();

    public static Levels GetLevels(Character character)
    {
        if (!characterLevels.ContainsKey(character))
        {
            characterLevels[character] = new Levels(StatsUtils.GetStats(character));
        }
        return characterLevels[character];
    }

    public static void Reset()
    {
        characterLevels.Clear();
    }
}
