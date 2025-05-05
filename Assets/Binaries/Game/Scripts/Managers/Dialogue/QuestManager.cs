using System;
using System.Collections;
using System.Collections.Generic;
using CrewManagement;
using InventoryManagement;
using Dialogue;
using UnityEngine;
using UnityEngine.Events;
using Managers;

namespace Quests
{
    [Serializable]
    public class QuestManagerData
    {
        public List<int> completedQuestId;
        public List<int> currentQuestsId;

    }
    public class QuestManager : MonoBehaviour
    {
        [SerializeField] public List<Quest> currentQuests;
        [SerializeField] List<Quest> quests;
        [SerializeField] Crew crew;
        [SerializeField] public QuestManagerData data;
        public static QuestManager Instance;

        #region Events
        public void OnLoad()
        {
            currentQuests.Clear();
            foreach(int _id in data.currentQuestsId)
            {
                UnlockQuest(_id);
            }
            
        }
        #endregion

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
                    if (currentQuests.Contains(quest))
                    {
                        return;
                    }
                    quest.Reset();
                    quest.questFinishedEvent.AddListener(OnQuestCompleted);
                    currentQuests.Add(quest);
                    if (!data.currentQuestsId.Contains(quest.Id))
                        data.currentQuestsId.Add(quest.Id);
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
            for (int i = 0; i < currentQuests.Count; i++) 
            {
                if (currentQuests[i].Id == _finishedQuestId)
                {
                    currentQuests[i].questFinishedEvent.RemoveAllListeners();
                    data.completedQuestId.Add(_finishedQuestId);
                    id = i;
                }
            }
            if (id != -1)
            {
                // Get Rewards
                Quest completedQuest = currentQuests[id];
                crew.AddMoney(completedQuest.RewardMoney);
                foreach (KeyValuePair<ItemData, int> itemAmountPair in completedQuest.RewardItems)
                {
                    crew.inventory.AddItemToInventory(itemAmountPair.Key, itemAmountPair.Value);
                }
                foreach (int questId in completedQuest.RewardQuestIds)
                {
                    questIds.Add(questId);
                }
                foreach (DialogueScene s in completedQuest.RewardStories)
                {
                    DialogueManager.Instance.UnlockScene(s.data.title);
                }
                if (!completedQuest.RewardEvent.Equals(""))
                {
                    rewardEvent = completedQuest.RewardEvent;
                }
                foreach (ELocationId _eLocId in completedQuest.RewardLocation)
                {
                    LocationManager.Instance.SetLocationLockState(_eLocId, true);
                }
                currentQuests.Remove(currentQuests[id]);
                data.currentQuestsId.RemoveAll(i => i == _finishedQuestId);
            }
            if (!rewardEvent.Equals(""))
            {
                if (rewardEvent.Contains(","))
                {
                    string[] events = rewardEvent.Split(',');
                    foreach (string e in events)
                    {
                        DialogueManager.Instance.Happens(e);
                    }
                }
                else
                {
                    DialogueManager.Instance.Happens(rewardEvent);
                }
            }

            if (questIds.Count > 0) 
            {
                foreach(int questId in questIds)
                {
                    UnlockQuest(questId);
                }
            }
            SaveManager.Instance.SaveGame();
        }
        public Quest GetQuestById(int id)
        {
            foreach(Quest q in quests)
            {
                if (q.Id == id)
                    return q;
            }
            return null;
        }
    }
}