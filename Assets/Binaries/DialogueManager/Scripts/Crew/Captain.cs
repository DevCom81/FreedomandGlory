using System;
using System.Collections;
using System.Collections.Generic;
using Quests;
using UnityEngine;

namespace CrewManagement
{
    [Serializable]
    public class CaptainData
    {
        public SerializableDictionary<string, int> _reputations = new SerializableDictionary<string, int>();

        public SailorData sailorData;
    }

    [CreateAssetMenu(fileName = "Captain", menuName = "Crew & Ship/Captain", order = 1)]
    public class Captain : Sailor
    {
        #region Champs

        public CaptainData captainData;

        public SerializableDictionary<string, int> _reputations = new SerializableDictionary<string, int>();
        #endregion

        #region Accessor
        //Health

        private void OnValidate()
        {
            captainData.sailorData = sailorData;
        }

        public override void SetHealth(int health)
        {
            base.SetHealth(health);
            QuestObserver.Instance.OnCaptainStatChanged.Invoke(ECaptainStat.HEALTH, captainData.sailorData.health);
        }
        public override void AddHealth(int health)
        {
            base.AddHealth(health);
            QuestObserver.Instance.OnCaptainStatChanged.Invoke(ECaptainStat.HEALTH, captainData.sailorData.health);
        }
        //Reputation
        public int GetReputation(string reputationSubject) 
        {
            if (!_reputations.ContainsKey(reputationSubject))
            {
                _reputations.Add(reputationSubject, 0);
            }
            return _reputations[reputationSubject];
        }
        public void SetReputation(string reputationSubject, int reputation)
        {
            if (!_reputations.ContainsKey(reputationSubject))
            {
                _reputations.Add(reputationSubject,reputation);
            }
            else
            {
                _reputations[reputationSubject] = reputation;
            }
            QuestObserver.Instance.OnReputationChanged.Invoke(ECaptainStat.REPUTATION, reputationSubject, reputation);
        }
        public void AddReputation(string reputationSubject, int reputation)
        {
            if (!_reputations.ContainsKey(reputationSubject))
            {
                _reputations.Add(reputationSubject,reputation);
            }
            else
            {
                _reputations[reputationSubject] += reputation;
            }
            QuestObserver.Instance.OnReputationChanged.Invoke(ECaptainStat.REPUTATION, reputationSubject, reputation);
        }
        #endregion
    }
}
