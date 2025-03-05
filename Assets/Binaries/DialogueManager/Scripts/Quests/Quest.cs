using System.Collections;
using System.Collections.Generic;
using CrewManagement;
using InventoryManagement;
using Managers;
using StoryManager;
using UnityEngine;
using UnityEngine.Events;

namespace Quests
{
    [CreateAssetMenu(fileName = "Quest", menuName = "Quests/Quest", order = 1)]
    public class Quest : ScriptableObject
    {
        #region Champs
        // INSPECTOR
        [SerializeField] int _id;
        [SerializeField] bool _isHidden;
        [SerializeField] string _title;
        [SerializeField] string _description;
        [SerializeField] public List<Objective> _objectives = new List<Objective>();
        [Header("Rewards")]
        [SerializeField] int _rewardMoney;
        [SerializeField] SerializableDictionary<ItemData, int> _rewardItems;
        [SerializeField] List<int> _rewardQuestIds;
        [SerializeField] List<Story> _rewardStories;
        [SerializeField] List<ELocationId> _RewardLocation = new List<ELocationId>();
        [SerializeField] string _rewardEvent;
        // PRIVATE
        private bool _isDone = false;
        [SerializeField] private bool _isUnlocked = false;
        // PUBLIC
        public IntEvent _questFinishedEvent = new IntEvent();
        public string Title { get => _title; set => _title = value; }
        public string Description { get => _description; set => _description = value; }
        public bool IsUnlocked { get => _isUnlocked; set => _isUnlocked = value; }
        public bool IsDone { get => _isDone; set => _isDone = value; }
        public int Id { get => _id; set => _id = value; }
        public int RewardMoney { get => _rewardMoney; set => _rewardMoney = value; }
        public SerializableDictionary<ItemData, int> RewardItems { get => _rewardItems; set => _rewardItems = value; }
        public List<int> RewardQuestIds { get => _rewardQuestIds; set => _rewardQuestIds = value; }
        public bool IsHidden { get => _isHidden; set => _isHidden = value; }
        public List<Story> RewardStories { get => _rewardStories; set => _rewardStories = value; }
        public string RewardEvent { get => _rewardEvent; set => _rewardEvent = value; }
        public List<ELocationId> RewardLocation { get => _RewardLocation; set => _RewardLocation = value; }
        #endregion

        public void UnlockQuest(Crew crew)
        {
            _isUnlocked = true;
            foreach(Objective obj in _objectives)
            {
                obj.Reset();
                obj.OnObjectiveFinished.AddListener(OnObjectiveComplete);
                obj.UnlockObjective(crew);
            }
            OnObjectiveComplete();
        }

        #region Objectives
        public void OnObjectiveComplete()
        {
            int objCompleted = 0;
            foreach(Objective obj in _objectives)
            {
                if (obj.IsDone)
                    objCompleted++;
            }
            if (objCompleted >= _objectives.Count)
            {
                Debug.Log("Quest done");
                _isDone = true;
                foreach(Objective obj in _objectives)
                {
                    Debug.Log("Remove listener from "+obj.Description);
                    obj.OnObjectiveFinished.RemoveAllListeners();
                }
                _questFinishedEvent.Invoke(_id);
            }
        }
        public void Reset()
        {
            _isDone = false;
            _isUnlocked = false;
        } 
        #endregion
    }
}
