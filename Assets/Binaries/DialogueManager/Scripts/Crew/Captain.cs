using System.Collections;
using System.Collections.Generic;
using Quests;
using UnityEngine;

namespace CrewManagement
{
    [CreateAssetMenu(fileName = "Captain", menuName = "Crew & Ship/Captain", order = 1)]
    public class Captain : Sailor
    {
        #region Champs
        public SerializableDictionary<string, int> _reputations = new SerializableDictionary<string, int>();
        #endregion

        #region Accessor
        //Health
        public override void SetHealth(int health)
        {
            base.SetHealth(health);
            QuestObserver.Instance.OnCaptainStatChanged.Invoke(ECaptainStat.HEALTH, base.health);
        }
        public override void AddHealth(int health)
        {
            base.AddHealth(health);
            QuestObserver.Instance.OnCaptainStatChanged.Invoke(ECaptainStat.HEALTH, base.health);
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
