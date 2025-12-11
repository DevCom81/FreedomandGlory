using System.Collections.Generic;

public class Levels
{
    private Dictionary<Stats, int> statsLevel = new();
    private Dictionary<Stats, int> statsExperience = new();

    public int GetStatLevel(Stats stat)
    {
        return statsLevel.ContainsKey(stat) ? statsLevel[stat] : 0;
    }

    public void AddExperience(Stats stat, int experience)
    {
        if (!statsExperience.ContainsKey(stat))
        {
            statsExperience[stat] = 0;
        }
        statsExperience[stat] += experience;

        while (statsExperience[stat] >= 100)
        {
            statsExperience[stat] -= 100;
            if (!statsLevel.ContainsKey(stat))
            {
                statsLevel[stat] = 0;
            }
            statsLevel[stat]++;
        }
    }
}
