using System;
using System.Collections;
using System.Collections.Generic;
using CrewManagement;
using InventoryManagement;
using StoryManager;
using UnityEngine;
using UnityEngine.Events;
using Managers;

namespace Quests
{
    [Serializable]
    public class QuestManagerData
    {
        public List<int> completedQuestId;
        [SerializeField] public List<Quest> currentQuests;

    }
    public class QuestManager : MonoBehaviour
    {
        [SerializeField] List<Quest> quests;
        [SerializeField] Crew crew;
        [SerializeField] public QuestManagerData data;
        public static QuestManager Instance;
        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        private void Start() 
        {
        }
        public void UnlockQuest(int _id)
        {
            foreach (Quest quest in quests)
            {
                if (quest.Id == _id)
                {
                    if (data.currentQuests.Contains(quest))
                    {
                        return;
                    }
                    quest.Reset();
                    quest.questFinishedEvent.AddListener(OnQuestCompleted);
                    data.currentQuests.Add(quest);
                    quest.UnlockQuest(crew);
                    return;
                }
            }
            throw new Exception("Given Quest ID doesn't exist");
        }
        private void OnQuestCompleted(int _finishedQuestId)
        {
            int id = -1;
            string rewardEvent = "";
            List<int> questIds = new List<int>();
            for (int i = 0; i < data.currentQuests.Count; i++) 
            {
                if (data.currentQuests[i].Id == _finishedQuestId)
                {
                    data.currentQuests[i].questFinishedEvent.RemoveAllListeners();
                    data.completedQuestId.Add(_finishedQuestId);
                    id = i;
                }
            }
            if (id != -1)
            {
                // Get Rewards
                Quest completedQuest = data.currentQuests[id];
                crew.AddMoney(completedQuest.RewardMoney);
                foreach (KeyValuePair<ItemData, int> itemAmountPair in completedQuest.RewardItems)
                {
                    crew.data.inventory.AddItemToInventory(itemAmountPair.Key, itemAmountPair.Value);
                }
                foreach (int questId in completedQuest.RewardQuestIds)
                {
                    questIds.Add(questId);
                }
                foreach (Story s in completedQuest.RewardStories)
                {
                    s.SetUnlocked(true);
                }
                if (!completedQuest.RewardEvent.Equals(""))
                {
                    rewardEvent = completedQuest.RewardEvent;
                }
                foreach (ELocationId _eLocId in completedQuest.RewardLocation)
                {
                    LocationManager.Instance.SetLocationLockState(_eLocId, true);
                }
                data.currentQuests.Remove(data.currentQuests[id]);
            }
            if (!rewardEvent.Equals(""))
                DialogueManager.Instance.Happens(rewardEvent);

            if (questIds.Count > 0) 
            {
                foreach(int questId in questIds)
                {
                    UnlockQuest(questId);
                }
            }
            //SaveManager.Instance.SaveGame();
        }
    }
}