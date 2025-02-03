using System.Collections;
using System.Collections.Generic;
using Quests;
using Stat;
using Unity.Mathematics;
using UnityEngine;

namespace CrewManagement
{
    [CreateAssetMenu(fileName = "CrewCharacter", menuName = "Crew & Ship/CrewCharacter", order = 1)]
    public class Second : Sailor
    {
        #region Champs

        //PRIVATES
        //Stats
        [SerializeField] bool _bulletInArms;
        [SerializeField] private int _happiness = 50;
        [SerializeField] private int _trust = 50;
        [SerializeField] private int _pay = 5; 
        [SerializeField] private string _interests = "sea stories";
        [SerializeField] GameObject _prefabCharacter;
        [SerializeField] private int _id; 
        private int _desiredPay = 2;
        private int _mutinyLevel = 0;
        private TagTask _task = TagTask.IDLE;

        //Stats Base Values
        private int _baseDesiredPay = 2;

        public GameObject PrefabCharacter { get => _prefabCharacter; set => _prefabCharacter = value; }
        public bool BulletInArms { get => _bulletInArms; set => _bulletInArms = value; }
        public TagTask Task { get => _task; set => _task = value; }
        public int Id { get => _id; set => _id = value; }
        #endregion

        #region Character Stats
        //Hapiness
        public int GetHappiness(){return _happiness;}
            public void SetHappiness(int happiness) 
            {
                _happiness = happiness;
                QuestObserver.Instance.OnSecondStatChanged.Invoke(ESecondStat.HAPPINESS, _name, _happiness);
            }
            public void AddHappiness(int happiness) 
            {
                _happiness += happiness;
                QuestObserver.Instance.OnSecondStatChanged.Invoke(ESecondStat.HAPPINESS, _name, _happiness);
            }
            //Trust
            public int GetTrust(){return _trust;}
            public void SetTrust(int trust) 
            {
                _trust = trust;
                QuestObserver.Instance.OnSecondStatChanged.Invoke(ESecondStat.TRUST, _name, _trust);
            }
            public void AddTrust(int trust) 
            {
                _trust += trust;
                QuestObserver.Instance.OnSecondStatChanged.Invoke(ESecondStat.TRUST, _name, _trust);
            }
            //Pay
            public int GetPay(){return _pay;}
            public void SetPay(int pay) 
            {
                _pay = pay;
                QuestObserver.Instance.OnSecondStatChanged.Invoke(ESecondStat.PAY, _name, _pay);
            }
            public void AddPay(int pay) 
            {
                _pay += pay;
                QuestObserver.Instance.OnSecondStatChanged.Invoke(ESecondStat.PAY, _name, _pay);
            }
            //Interest
            public string GetInterestsString(){return _interests;}
            public string[] GetInterestsArray(){return _interests.Split(',');}
            public void SetInterest(string interest) {_interests = interest;}
            public void AddInterest(string interest)
            {
                if (_interests.Equals(""))
                {
                    _interests = interest;
                }
                else
                {
                    _interests += "," + interest;
                }
            }
            
            //Desired Pay
            public int GetDesiredPay()
            {
                _desiredPay = _baseDesiredPay;
                foreach (var skill in _skillsLevel)
                {
                    _desiredPay += skill.Value;
                }
                _desiredPay = math.max(_desiredPay - ((_trust/10)-5), _baseDesiredPay);

                return _desiredPay;
            }
            //Mutiny
            public int GetMutiny() 
            {
                _mutinyLevel = 0
                    + math.max(60 - _happiness, 0)
                    + math.max(60 - _trust, 0)
                    + (_desiredPay - _pay)*2;
                _mutinyLevel = math.clamp(_mutinyLevel, 0, 100);
                return _mutinyLevel;
            }
            
        #endregion
        #region Battle Management
        #endregion
    }
}
