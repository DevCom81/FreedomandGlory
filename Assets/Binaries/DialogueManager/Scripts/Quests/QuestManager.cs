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
    [System.Serializable]
    public class LocationEvent : UnityEvent<List<string>>
    {
    }
    public class QuestManager : MonoBehaviour
    {
        [SerializeField] List<Quest> _quests;
        [SerializeField] Crew _crew;
        [SerializeField] StoriesData _storiesData;
        public List<Quest> _currentQuests;
        public UnityEvent<List<string>> OnLocationUpdate = new UnityEvent<List<string>>();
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
        public void UnlockQuest(int id)
        {
            foreach (Quest quest in _quests)
            {
                if (quest.Id == id)
                {
                    if (_currentQuests.Contains(quest))
                    {
                        return;
                    }
                    quest.Reset();
                    quest._questFinishedEvent.AddListener(OnQuestCompleted);
                    _currentQuests.Add(quest);
                    quest.UnlockQuest(_crew);
                    return;
                }
            }
            throw new Exception("Given Quest ID doesn't exist");
        }
        private void OnQuestCompleted(int finishedQuestId)
        {
            int id = -1;
            string rewardEvent = "";
            List<int> questIds = new List<int>();
            for (int i = 0; i < _currentQuests.Count; i++) 
            {
                if (_currentQuests[i].Id == finishedQuestId)
                {
                    _currentQuests[i]._questFinishedEvent.RemoveAllListeners();
                    id = i;
                }
            }
            if (id != -1)
            {
                // Get Rewards
                Quest completedQuest = _currentQuests[id];
                _crew.AddMoney(completedQuest.RewardMoney);
                foreach (KeyValuePair<ItemData, int> itemAmountPair in completedQuest.RewardItems)
                {
                    _crew.inventory.AddItemToInventory(itemAmountPair.Key, itemAmountPair.Value);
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
                OnLocationUpdate.Invoke(completedQuest.RewardLocation);
                _currentQuests.Remove(_currentQuests[id]);
            }
            if (!rewardEvent.Equals(""))
                _storiesData.Happens(rewardEvent);

            if (questIds.Count > 0) 
            {
                foreach(int questId in questIds)
                {
                    UnlockQuest(questId);
                }
            }
            SaveManager.Instance.SaveGame();
        }
    }
}