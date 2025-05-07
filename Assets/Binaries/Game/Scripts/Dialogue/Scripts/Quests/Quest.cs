using System;
using System.Collections;
using System.Collections.Generic;
using CrewManagement;
using InventoryManagement;
using Managers;
using Dialogue;
using UnityEngine;
using UnityEngine.Events;

namespace Quests
{
    [Serializable]
    public class QuestData
    {
        public List<int> completedObjectivesId;

    }
    [CreateAssetMenu(fileName = "Quest", menuName = "Quests/Quest", order = 1)]
    public class Quest : ScriptableObject
    {
        #region Champs
        [SerializeField] QuestData data;
        // INSPECTOR
        [SerializeField] int id;
        [SerializeField] bool isHidden;
        [SerializeField] string title;
        [SerializeField] string description;
        [SerializeField] public List<Objective> objectives = new List<Objective>();
        [Header("Rewards")]
        [SerializeField] int rewardMoney;
        [SerializeField] SerializableDictionary<ItemData, int> rewardItems;
        [SerializeField] List<int> rewardQuestIds;
        [SerializeField] List<DialogueScene> rewardStories;
        [SerializeField] List<ELocationId> rewardLocation = new List<ELocationId>();
        [SerializeField] string rewardEvent;
        // PRIVATE
        private bool isDone = false;
        [SerializeField] private bool isUnlocked = false;
        // PUBLIC
        public IntEvent questFinishedEvent = new IntEvent();
        public string Title { get => title; set => title = value; }
        public string Description { get => description; set => description = value; }
        public bool IsUnlocked { get => isUnlocked; set => isUnlocked = value; }
        public bool IsDone { get => isDone; set => isDone = value; }
        public int Id { get => id; set => id = value; }
        public int RewardMoney { get => rewardMoney; set => rewardMoney = value; }
        public SerializableDictionary<ItemData, int> RewardItems { get => rewardItems; set => rewardItems = value; }
        public List<int> RewardQuestIds { get => rewardQuestIds; set => rewardQuestIds = value; }
        public bool IsHidden { get => isHidden; set => isHidden = value; }
        public List<DialogueScene> RewardStories { get => rewardStories; set => rewardStories = value; }
        public string RewardEvent { get => rewardEvent; set => rewardEvent = value; }
        public List<ELocationId> RewardLocation { get => rewardLocation; set => rewardLocation = value; }
        #endregion

        public void UnlockQuest(Crew _crew)
        {
            isUnlocked = true;
            data.completedObjectivesId.Clear();
            foreach(Objective obj in objectives)
            {
                obj.Reset();
                obj.OnObjectiveFinished.AddListener(OnObjectiveComplete);
                obj.UnlockObjective(_crew);
            }
            OnObjectiveComplete();
        }

        #region Objectives
        public void OnObjectiveComplete()
        {
            int objCompleted = 0;
            foreach(Objective obj in objectives)
            {
                if (obj.IsDone)
                {
                    data.completedObjectivesId.Add(obj.objectiveId);
                    objCompleted++;
                }
            }
            if (objCompleted >= objectives.Count)
            {
                //Debug.Log("Quest done");
                isDone = true;
                foreach(Objective obj in objectives)
                {
                    //Debug.Log("Remove listener from "+obj.Description);
                    obj.OnObjectiveFinished.RemoveAllListeners();
                }
                questFinishedEvent.Invoke(id);
            }
        }
        public void Reset()
        {
            isDone = false;
            isUnlocked = false;
        } 
        #endregion
    }
}
