using System;
using System.Collections;
using System.Collections.Generic;
using Quests;
using Unity.Android.Gradle.Manifest;
using UnityEngine;

namespace CrewManagement
{
    [Serializable]
    public class CaptainData
    {
        public SerializableDictionary<string, int> reputations = new SerializableDictionary<string, int>();

        public SailorData sailorData;
    }

    [CreateAssetMenu(fileName = "Captain", menuName = "Crew & Ship/Captain", order = 1)]
    public class Captain : Sailor
    {
        #region Champs

        public CaptainData captainData;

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
            if (!captainData.reputations.ContainsKey(reputationSubject))
            {
                captainData.reputations.Add(reputationSubject, 0);
            }
            return captainData.reputations[reputationSubject];
        }
        public void SetReputation(string reputationSubject, int reputation)
        {
            if (!captainData.reputations.ContainsKey(reputationSubject))
            {
                captainData.reputations.Add(reputationSubject,reputation);
            }
            else
            {
                captainData.reputations[reputationSubject] = reputation;
            }
            QuestObserver.Instance.OnReputationChanged.Invoke(ECaptainStat.REPUTATION, reputationSubject, reputation);
        }
        public void AddReputation(string reputationSubject, int reputation)
        {
            if (!captainData.reputations.ContainsKey(reputationSubject))
            {
                captainData.reputations.Add(reputationSubject,reputation);
            }
            else
            {
                captainData.reputations[reputationSubject] += reputation;
            }
            QuestObserver.Instance.OnReputationChanged.Invoke(ECaptainStat.REPUTATION, reputationSubject, reputation);
        }
        #endregion
    }
}
