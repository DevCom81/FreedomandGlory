using System;
using System.Collections;
using System.Collections.Generic;
using CrewManagement;
using Managers;
using UnityEngine;
using UnityEngine.Events;

namespace Quests
{
    [System.Serializable]
    public class StringEvent : UnityEvent<string>
    {
    }
    [System.Serializable]
    public class LocationEvent : UnityEvent<ELocationId>
    {
    }
    [System.Serializable]
    public class IntEvent : UnityEvent<int>
    {
    }
    [System.Serializable]
    public class CrewStatEvent : UnityEvent<ECrewStat,int>
    {
    }
    [System.Serializable]
    public class CrewRoleEvent : UnityEvent<ECrewStat>
    {
    }
    [System.Serializable]
    public class CaptainStatEvent : UnityEvent<ECaptainStat,int>
    {
    }
    [System.Serializable]
    public class ReputationEvent : UnityEvent<ECaptainStat,string,int>
    {
    }
    [System.Serializable]
    public class SecondStatEvent : UnityEvent<ESecondStat,string,int>
    {
    }
    public class QuestObserver : MonoBehaviour
    {
        public static QuestObserver Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
            }
            else
            {
                Instance = this;
            }
        }

        public LocationEvent OnLocationChanged = new LocationEvent();
        public StringEvent OnEventHappens = new StringEvent();
        public UnityEvent OnInventoryChanged = new UnityEvent();
        public CrewStatEvent OnCrewStatChanged = new CrewStatEvent();
        public CrewRoleEvent OnCrewRoleChanged = new CrewRoleEvent();
        public SecondStatEvent OnSecondStatChanged = new SecondStatEvent();
        public CaptainStatEvent OnCaptainStatChanged = new CaptainStatEvent();
        public ReputationEvent OnReputationChanged = new ReputationEvent();

        private void Start()
        {

        }
    }
}
