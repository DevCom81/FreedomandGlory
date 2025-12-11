using System.Collections.Generic;

public enum Character
{
    Javier,
    Valka
}

public static class StatsManager
{
    static Dictionary<Character, Levels> characterLevels = new();

    public static Levels GetLevels(Character character)
    {
        if (!characterLevels.ContainsKey(character))
        {
            characterLevels[character] = new Levels();
        }
        return characterLevels[character];
    }

    public static void Reset()
    {
        characterLevels.Clear();
    }
}
