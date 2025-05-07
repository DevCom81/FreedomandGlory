using Boat.Equipment;
using Quests;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace CrewManagement
{
    [Serializable]
    public class SailorData
    {
        public string sailorName;
        public ERoleId roleId;
        public int health = 100;
        public SerializableDictionary<ERoleId, int> skillsLevel = new SerializableDictionary<ERoleId, int>();
        public SerializableDictionary<ERoleId, int> skillsXp = new SerializableDictionary<ERoleId, int>();
    }

    public class Sailor : ScriptableObject
    {
        #region Fields
        //Scriptable values
        public SailorData sailorData;
        public Sprite sailorSprite;
        public Role role = null;

        //[SerializeField, Range(1, 10)] private int maxNumberObjectsCanHold = 1; Not used atm
        private int currentObjectHeld = 0;
        private Bucket bucket = null;
        private Plank plank = null;
        private CannonBall cannonBall = null;

        public Bucket Bucket { get { return bucket; } }
        public Plank Plank { get { return plank; } }

        public CannonBall CannonBall { get { return cannonBall; } }


        public bool HasSomethingInHands { get { return HasCannonBullInHands || HasPlankInHands || HasBucketInHands; } }

        public bool HasCannonBullInHands { get { return cannonBall != null; } }

        public bool HasPlankInHands { get { return plank != null; } }

        public bool HasBucketInHands { get { return bucket != null; } }

        //PRIVATE
        //Is set to public temporarly for testing purpose
        public List<string> effects = new List<string>();
        #endregion

        #region Unity LifeCycle
        private void OnEnable()
        {
            if (role)
            {
                role.IsSelected = true;
                sailorData.roleId = role.id;
            }
        }
        #endregion

        #region Methods

        #region Stats Accessors
        // Sailor Data
        public string GetName() { return sailorData.sailorName; }
        public Sprite GetSprite() { return sailorSprite; }
        public Role GetRole() { return role; }
        public void SetRole(Role r)
        {
            role = r;
            sailorData.roleId = r.id;
        }
        //Health 
        public int GetHealth() { return sailorData.health; }
        public virtual void SetHealth(int _health)
        {
            this.sailorData.health = _health;
            QuestObserver.Instance.OnSecondStatChanged.Invoke(ESecondStat.HEALTH, sailorData.sailorName, this.sailorData.health);
        }
        public virtual void AddHealth(int _health)
        {
            this.sailorData.health += _health;
            QuestObserver.Instance.OnSecondStatChanged.Invoke(ESecondStat.HEALTH, sailorData.sailorName, this.sailorData.health);
        }
        #endregion

        #region Skills
        public SerializableDictionary<ERoleId, int> GetSkills() { return sailorData.skillsLevel; }
        public float GetSkillAverageLvl()
        {
            float avg = 0f;
            foreach (KeyValuePair<ERoleId, int> Skill in sailorData.skillsLevel)
            {
                avg += Skill.Value;
            }
            return avg / sailorData.skillsLevel.Count;
        }
        public bool SkillListContains(ERoleId _roleId)
        {
            foreach (KeyValuePair<ERoleId, int> skill in sailorData.skillsLevel)
            {
                if (skill.Key == _roleId)
                    return true;
            }
            return false;
        }
        public int GetLevelInSkill(ERoleId _roleId)
        {
            foreach (KeyValuePair<ERoleId, int> skill in sailorData.skillsLevel)
            {
                if (skill.Key == _roleId)
                    return skill.Value;
            }
            return 0;
        }
        public void AddSkillXp(ERoleId _roleId, int _xp = 1)
        {
            if (!SkillListContains(_roleId))
            {
                sailorData.skillsLevel.Add(_roleId, 0);
                sailorData.skillsXp.Add(_roleId, 0);
            }

            if (sailorData.skillsLevel[_roleId] == 5)
                return;

            sailorData.skillsXp[_roleId] += _xp;
            if (sailorData.skillsXp[_roleId] >= GetXpNeededToLevelUp(_roleId))
            {
                sailorData.skillsLevel[_roleId]++;
                sailorData.skillsXp[_roleId] = 0;
            }
        }
        private int GetXpNeededToLevelUp(ERoleId _roleId)
        {
            switch (sailorData.skillsLevel[_roleId])
            {
                case 0: return 10;
                case 1: return 15;
                case 2: return 25;
                case 3: return 50;
                case 4: return 100;
                default: return 0;
            }
        }
        public float GetTaskBonus(ERoleId _taskRoleId)
        {
            float SpeedCoef = 1 + GetLevelInSkill(_taskRoleId) * 0.1f;
            if (GetRole().Id == _taskRoleId && _taskRoleId != ERoleId.CREWMATE)
            {
                SpeedCoef += 0.6f;
            }

            if (effects.Contains("Weak"))
                SpeedCoef -= 0.2f;
            if (effects.Contains("Ill"))
                SpeedCoef -= 0.5f;

            return SpeedCoef;
        }
        #endregion

        #region Effects
        public List<string> GetSailorEffects() { return effects; }
        public void AddEffect(string _effectName) { effects.Add(_effectName); }
        public void RemoveEffect(string _effectName) { effects.Remove(_effectName); }
        //public void ClearEffects(){_effects.Clear();}
        public bool HasEffect(string _effectName) { return effects.Contains(_effectName); }
        #endregion

        public void SetBucket(Bucket _bucket)
        {

            DropToolFromHands();

            bucket = _bucket;
            currentObjectHeld++;
        }

        public void SetPlank(Plank _plank)
        {

            DropToolFromHands();
            plank = _plank;
            currentObjectHeld++;
        }

        public void SetCannonBall(CannonBall _cannonBall)
        {

            DropToolFromHands();

            cannonBall = _cannonBall;
            currentObjectHeld++;
        }

        public void CannonBallInCannon()
        {
            cannonBall = null;
            currentObjectHeld--;
        }

        public void DropToolFromHands()
        {
            //Debug.Log("Sailor_DropToolFromHand");
            if (HasBucketInHands)
            {
                bucket.Drop();
                bucket = null;
            }
            if (HasPlankInHands)
            {
                plank.Drop();
                plank = null;
            }

            if (HasCannonBullInHands)
            {
                cannonBall.Drop();
                cannonBall = null;
            }
            currentObjectHeld = 0;
        }

        public void UseBucket()
        {
            //Debug.Log("Sailor_UseBucket");
            bucket.Use();
            bucket.Drop();
            //bucket = null;
        }

        public void UsePlank()
        {
            Plank.Use();
            plank = null;
        }
        public void UseCannonBall()
        {
            CannonBall.Use();
            cannonBall = null;
        }

        #endregion
    }
}
