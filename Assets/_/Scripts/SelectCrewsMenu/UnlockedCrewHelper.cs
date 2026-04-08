using SaveSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class CrewHelper
{
    public static List<Character> GetUnlockedCharacters()
    {
        HashSet<Character> result = new HashSet<Character>();
        
        //Runtime
        foreach (var c in UnlockedCharacters.unlockedCharacters)
        {
            result.Add(c);
        }

        //Save
        var save = SaveSystem.SaveManager.Instance?.GetCurrentSaveData();
        if (save != null && save.crew != null)
        {
            foreach (var officer in save.crew.officers)
            {
                if (System.Enum.TryParse(officer.officerID, out Character c))
                {
                    result.Add(c);
                }
            }
        }

        //Empty
        if (result.Count == 0)
        {
            Debug.Log("No unlocked characters");
        }

        return new List<Character>(result);
    }

    public static bool IsUnlocked(Character character)
    {
        return GetUnlockedCharacters().Contains(character);
    }

    public static int GetUnlockedCount()
    {
        return GetUnlockedCharacters().Count;
    }
}
