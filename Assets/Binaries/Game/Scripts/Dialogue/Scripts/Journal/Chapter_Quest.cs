using System.Collections;
using System.Collections.Generic;
using Quests;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CrewManagement
{
    public class Chapter_Quest : JournalChapter
    {
        [SerializeField] Canvas questCanvas;
        [Header("Quests List")]
        [SerializeField] GameObject questPrefab;
        [SerializeField] Transform questContent;
        [Header("Quest Description Page")]
        [SerializeField] GameObject questRightPage;
        [SerializeField] TMP_Text questTitle;
        [SerializeField] TMP_Text questDescription;
        [SerializeField] GameObject objectivePrefab;
        [SerializeField] Transform objectiveContent;
        [SerializeField] Sprite emptyCheckmark;
        [SerializeField] Sprite filledCheckmark;

        private List<GameObject> questViews = new List<GameObject>();
        private List<GameObject> objectivesViews = new List<GameObject>();
        private QuestView currentQuestView = null;
        public override void EndChapter()
        {
            questCanvas.gameObject.SetActive(false);
        }

        public override void StartChapter(bool _readFromStart = true)
        {
            questCanvas.gameObject.SetActive(true);
            PopulateQuestScrollView();
            if (QuestManager.Instance.data.currentQuests.Count == 0)
            {
                questRightPage.SetActive(false);
            }
            else
            {
                questRightPage.SetActive(true);
                OnQuestClicked(QuestManager.Instance.data.currentQuests[0]);
            }
        }
        private void PopulateQuestScrollView()
        {
            foreach (var quest in questViews)
            {
                Destroy(quest);
            }
            questViews.Clear();

            foreach (Quest quest in QuestManager.Instance.data.currentQuests)
            {
                if (!quest.IsHidden)
                {
                    GameObject go = Instantiate(questPrefab, questContent);
                    questViews.Add(go);
                    go.GetComponent<QuestView>().Chapter_Quest = this;
                    go.GetComponent<QuestView>().SetButton(quest.Title, quest);
                }
            }
        }
        public void OnQuestClicked(Quest _quest)
        {
            if (currentQuestView != null && currentQuestView.Quest != _quest)
            {
                currentQuestView.GetComponentInChildren<TMP_Text>().fontStyle = FontStyles.Normal;
            }
            foreach (GameObject questViewGO in questViews)
            {
                if (questViewGO.GetComponent<QuestView>().Quest == _quest)
                {
                    currentQuestView = questViewGO.GetComponent<QuestView>();
                    currentQuestView.GetComponentInChildren<TMP_Text>().fontStyle = FontStyles.Underline;
                }
            }

            questTitle.text = _quest.Title;
            questDescription.text = _quest.Description;

            foreach (var obj in objectivesViews)
            {
                Destroy(obj);
            }
            objectivesViews.Clear();
            foreach (Objective obj in _quest.objectives)
            {
                GameObject go = Instantiate(objectivePrefab, objectiveContent);
                objectivesViews.Add(go);
                go.GetComponent<ObjectiveView>().Text.text = obj.Display();
                if (obj.IsDone)
                    go.GetComponent<ObjectiveView>().Checkmark.sprite = filledCheckmark;
                else
                    go.GetComponent<ObjectiveView>().Checkmark.sprite = emptyCheckmark;
            }
        }
    }
}
