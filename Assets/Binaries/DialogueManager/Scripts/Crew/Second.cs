using Quests;
using Stat;
using System.Collections.Generic;
using Tasks;
using Unity.Mathematics;
using UnityEngine;

namespace CrewManagement
{
    public enum ESecondStat
    {
        HEALTH,
        HAPPINESS,
        TRUST,
        MUTINY,
        DESIRED_PAY,
        PAY,
    }

    [CreateAssetMenu(fileName = "CrewCharacter", menuName = "Crew & Ship/CrewCharacter", order = 1)]
    public class Second : Sailor
    {
        #region Champs

        //PRIVATES
        //Stats
        [SerializeField] private int id;
        [SerializeField] private int happiness = 50;
        [SerializeField] private int trust = 50;
        [SerializeField] private int pay = 5;
        [SerializeField] GameObject prefabCharacter;
        private int desiredPay = 2;
        private int mutinyLevel = 0;
        private TagTask task = TagTask.IDLE;
        [SerializeField] bool bulletInArms;



        //Stats Base Values
        private int baseDesiredPay = 2;

        public List<Task> tasksToDo = new List<Task>();

        public GameObject PrefabCharacter { get => prefabCharacter; set => prefabCharacter = value; }
        public bool BulletInArms { get => bulletInArms; set => bulletInArms = value; }
        public TagTask Task { get => task; set => task = value; }
        public int Id { get => id; set => id = value; }
        #endregion

        #region Character Stats
        //Hapiness
        public int GetHappiness() { return happiness; }
        public void SetHappiness(int _happiness)
        {
            happiness = _happiness;
            QuestObserver.Instance.OnSecondStatChanged.Invoke(ESecondStat.HAPPINESS, sailorName, happiness);
        }
        public void AddHappiness(int _happiness)
        {
            happiness += _happiness;
            QuestObserver.Instance.OnSecondStatChanged.Invoke(ESecondStat.HAPPINESS, sailorName, happiness);
        }
        //Trust
        public int GetTrust() { return trust; }
        public void SetTrust(int _trust)
        {
            trust = _trust;
            QuestObserver.Instance.OnSecondStatChanged.Invoke(ESecondStat.TRUST, sailorName, trust);
        }
        public void AddTrust(int _trust)
        {
            trust += _trust;
            QuestObserver.Instance.OnSecondStatChanged.Invoke(ESecondStat.TRUST, sailorName, trust);
        }
        //Pay
        public int GetPay() { return pay; }
        public void SetPay(int _pay)
        {
            pay = _pay;
            QuestObserver.Instance.OnSecondStatChanged.Invoke(ESecondStat.PAY, sailorName, pay);
        }
        public void AddPay(int _pay)
        {
            pay += _pay;
            QuestObserver.Instance.OnSecondStatChanged.Invoke(ESecondStat.PAY, sailorName, pay);
        }

        //Desired Pay
        public int GetDesiredPay()
        {
            desiredPay = baseDesiredPay;
            foreach (var skill in skillsLevel)
            {
                desiredPay += skill.Value;
            }
            desiredPay = math.max(desiredPay - ((trust / 10) - 5), baseDesiredPay);

            return desiredPay;
        }
        //Mutiny
        public int GetMutiny()
        {
            mutinyLevel = 0
                + math.max(60 - happiness, 0)
                + math.max(60 - trust, 0)
                + ((desiredPay - pay) * 2);
            mutinyLevel = math.clamp(mutinyLevel, 0, 100);
            return mutinyLevel;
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
