using Quests;
using System;
using System.Collections.Generic;
using Tasks;
using Unity.Android.Gradle.Manifest;
using Unity.Mathematics;
using UnityEngine;

namespace CrewManagement
{
    public enum ESecondStat
    {
        HEALTH,
        MORAL,
        TRUST,
        MUTINY,
        DESIRED_PAY,
        PAY,
    }

    [Serializable]
    public class SecondData
    {
        public int id;
        public int moral = 50;
        public int trust = 50;
        public int pay = 5;
        public int baseDesiredPay = 2;
        public int desiredPay = 2;
        public int mutinyLevel = 0;
        public bool selected = false;

        public SailorData sailorData;

    }

    [CreateAssetMenu(fileName = "CrewCharacter", menuName = "Crew & Ship/CrewCharacter", order = 1)]
    public class Second : Sailor
    {
        #region Champs

        public SecondData secondData;

        //PRIVATES
        //Stats

        [SerializeField] GameObject prefabCharacter;


        //Stats Base Values
        private int baseDesiredPay = 2;

        public List<Task> tasksToDo = new List<Task>();

        public GameObject PrefabCharacter { get => prefabCharacter; set => prefabCharacter = value; }
        public int Id { get => secondData.id; set => secondData.id = value; }
        #endregion

        #region Event
        public void OnLoad()
        {
            sailorData = secondData.sailorData;
        }
        #endregion
        

        #region Character Stats
        //Hapiness
        public int GetMoral() { return secondData.moral; }
        public void SetMoral(int _moral)
        {
            secondData.moral = _moral;
            QuestObserver.Instance.OnSecondStatChanged.Invoke(ESecondStat.MORAL, sailorData.sailorName, secondData.moral);
        }
        public void AddMoral(int _moral)
        {
            secondData.moral += _moral;
            QuestObserver.Instance.OnSecondStatChanged.Invoke(ESecondStat.MORAL, sailorData.sailorName, secondData.moral);
        }
        //Trust
        public int GetTrust() { return secondData.trust; }
        public void SetTrust(int _trust)
        {
            secondData.trust = _trust;
            QuestObserver.Instance.OnSecondStatChanged.Invoke(ESecondStat.TRUST, sailorData.sailorName, secondData.trust);
        }
        public void AddTrust(int _trust)
        {
            secondData.trust += _trust;
            QuestObserver.Instance.OnSecondStatChanged.Invoke(ESecondStat.TRUST, sailorData.sailorName, secondData.trust);
        }
        //Pay
        public int GetPay() { return secondData.pay; }
        public void SetPay(int _pay)
        {
            secondData.pay = _pay;
            QuestObserver.Instance.OnSecondStatChanged.Invoke(ESecondStat.PAY, sailorData.sailorName, secondData.pay);
        }
        public void AddPay(int _pay)
        {
            secondData.pay += _pay;
            QuestObserver.Instance.OnSecondStatChanged.Invoke(ESecondStat.PAY, sailorData.sailorName, secondData.pay);
        }

        //Desired Pay
        public int GetDesiredPay()
        {
            secondData.desiredPay = baseDesiredPay;
            foreach (var skill in sailorData.skillsLevel)
            {
                secondData.desiredPay += skill.Value;
            }
            secondData.desiredPay = math.max(secondData.desiredPay - ((secondData.trust / 10) - 5), baseDesiredPay);

            return secondData.desiredPay;
        }
        //Mutiny
        public int GetMutiny()
        {
            secondData.mutinyLevel = 0
                + math.max(60 - secondData.moral, 0)
                + math.max(60 - secondData.trust, 0)
                + ((secondData.desiredPay - secondData.pay) * 2);
            secondData.mutinyLevel = math.clamp(secondData.mutinyLevel, 0, 100);
            return secondData.mutinyLevel;
        }
        //Selected For Battle
        public void SetSelected(bool _b)
        {
            secondData.selected = _b;
        }
        public bool IsSelected()
        {
            return secondData.selected;
        }

        #endregion
        #region Battle Management

        public void NewTasksToDo(List<Task> _newTasks)
        {
            tasksToDo = _newTasks;
        }

        public bool CheckTask(Task _task)
        {
            return tasksToDo.Contains(_task);

        }
        #endregion
    }
}
