using System.Collections.Generic;
using Quests;
using UnityEngine;

namespace CrewManagement
{
    public class Sailor : ScriptableObject
    {
        #region Champs
        //Scriptable values
        public string _name;
        public Sprite _sailorSprite;
        public Role _role = null;
        public int _health = 100;
        public SerializableDictionary<ERoleId, int> _skillsLevel = new SerializableDictionary<ERoleId, int>();
        public SerializableDictionary<ERoleId, int> _skillsXp = new SerializableDictionary<ERoleId, int>();

	    //PRIVATES
        public List<string> _effects = new List<string>();
        //Stats
        #endregion

        #region Unity LifeCycle
        private void OnEnable()
        {
            if (_role)
            {
                _role.IsSelected = true;
            }
        }
        #endregion

        #region Methods

            #region Stats Accessors
                // Sailor Data
                public string GetName() {return _name;}
                public Sprite GetSprite() {return _sailorSprite;}
                public Role GetRole() {return _role;}
                public void SetRole(Role r) 
                {
                    _role.CurrentWithRole--;
                    _role = r;
                    _role.CurrentWithRole++;
                }
                //Health 
                public int GetHealth() {return _health;}
                public virtual void SetHealth(int health) 
                {
                    _health = health;
                    QuestObserver.Instance.OnSecondStatChanged.Invoke(ESecondStat.HEALTH, _name, _health);
                }
                public virtual void AddHealth(int health) 
                {
                    _health += health;
                    QuestObserver.Instance.OnSecondStatChanged.Invoke(ESecondStat.HEALTH, _name, _health);
                }
            #endregion         
            
            #region Skills
                public SerializableDictionary<ERoleId, int> GetSkills() {return _skillsLevel;}
                public float GetSkillAverage()
                {
                    float avg = 0f;
                    foreach(KeyValuePair<ERoleId, int> skill in _skillsLevel)
                    {
                        avg += skill.Value;
                    }
                    return avg/_skillsLevel.Count;
                }
                public bool SkillListContains(ERoleId roleId)
                {
                    foreach(KeyValuePair<ERoleId, int> skill in _skillsLevel)
                    {
                        if (skill.Key == roleId)
                            return true;
                    }
                    return false;
                }
                public int GetSkillLevel(ERoleId roleId)
                {
                    foreach(KeyValuePair<ERoleId, int> skill in _skillsLevel)
                    {
                        if (skill.Key == roleId)
                            return skill.Value;
                    }
                    return 0;
                }
                public void AddSkillXp(ERoleId roleId, int xp = 1)
                {
                    if (!SkillListContains(roleId))
                    {
                        _skillsLevel.Add(roleId, 0);
                        _skillsXp.Add(roleId, 0);
                    }

                    if (_skillsLevel[roleId] == 5)
                        return;

                    _skillsXp[roleId] += xp;
                    if (_skillsXp[roleId] >= GetXpNeededToLevelUp(roleId))
                    {
                        _skillsLevel[roleId]++;
                        _skillsXp[roleId] = 0;
                    }
                }
                private int GetXpNeededToLevelUp(ERoleId roleId)
                {
                    switch (_skillsLevel[roleId])
                    {
                        case 0: return 10;
                        case 1: return 15;
                        case 2: return 25;
                        case 3: return 50;
                        case 4: return 100;
                        default: return 0;
                    }
                }
                public float GetTaskBonus(ERoleId taskRoleId)
                {
                    float speedCoef = 1 +GetSkillLevel(taskRoleId) * 0.1f;
                    if (GetRole().Id == taskRoleId && taskRoleId != ERoleId.CREWMATE)
                    {
                        speedCoef += 0.6f;
                    }

                    if (_effects.Contains("Weak"))
                        speedCoef -= 0.2f;
                    if (_effects.Contains("Ill"))
                        speedCoef -= 0.5f;

                    return speedCoef;
                }
            #endregion
            #region Effects
            public List<string> GetSailorEffects() {return _effects;}
            public void AddEffect(string effectName){_effects.Add(effectName);}
            public void RemoveEffect(string effectName){_effects.Remove(effectName);}
            //public void ClearEffects(){_effects.Clear();}
            public bool HasEffect(string effectName){return _effects.Contains(effectName);}
            #endregion

        #endregion
    }
}
