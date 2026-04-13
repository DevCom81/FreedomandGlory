using UnityEngine;

namespace SaveSystem
{
    /// <summary>
    /// Gère la sauvegarde et le chargement de l'état de l'équipage :
    /// personnages débloqués, niveaux de stats, XP et moral.
    /// </summary>
    public class CrewSaveAdapter : MonoBehaviour, ISaveable
    {
        public void SaveData(SaveData data)
        {
            if (data?.crew == null) return;

            data.crew.officers.Clear();

            foreach (var character in UnlockedCharacters.unlockedCharacters)
            {
                var statsSO = StatsUtils.GetStats(character);
                var officer = new OfficerSaveData(character.ToString(), statsSO?.displayName ?? character.ToString());

                var levels = StatsManager.GetLevels(character);
                foreach (var kvp in levels.GetAllLevels())
                {
                    officer.skillLevels[kvp.Key.ToString()] = kvp.Value;
                }
                foreach (var kvp in levels.GetAllExperiences())
                {
                    officer.skillXP[kvp.Key.ToString()] = kvp.Value;
                }

                officer.morale = MoraleManager.GetCharacterMoral(character);
                data.crew.officers.Add(officer);
            }

            data.crew.crewMoral = MoraleManager.GetCrewMoral();
        }

        public void LoadData(SaveData data)
        {
            if (data?.crew == null) return;

            StatsManager.Reset();
            UnlockedCharacters.Reset(); // also resets MoraleManager

            foreach (var officer in data.crew.officers)
            {
                if (!System.Enum.TryParse<Character>(officer.officerID, out var character))
                {
                    Debug.LogWarning($"[CrewSaveAdapter] Unknown character ID: {officer.officerID}");
                    continue;
                }

                UnlockedCharacters.UnlockCharacter(character);

                var levels = StatsManager.GetLevels(character);
                foreach (var kvp in officer.skillLevels)
                {
                    if (System.Enum.TryParse<Stats>(kvp.Key, out var stat))
                        levels.SetStatLevel(stat, kvp.Value);
                }
                foreach (var kvp in officer.skillXP)
                {
                    if (System.Enum.TryParse<Stats>(kvp.Key, out var stat))
                        levels.SetStatExperience(stat, kvp.Value);
                }

                MoraleManager.SetCharacterMoral(character, officer.morale);
            }

            MoraleManager.SetCrewMoral(data.crew.crewMoral);
        }
    }
}
