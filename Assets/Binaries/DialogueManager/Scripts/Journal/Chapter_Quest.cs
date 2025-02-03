using System.Collections;
using System.Collections.Generic;
using Quests;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CrewManagement
{
    public class Chapter_Quest : Chapter
    {
        [SerializeField] Canvas _questCanvas;
        [Header("Quests List")]
        [SerializeField] GameObject _questPrefab;
        [SerializeField] Transform _questContent;
        [Header("Quest Description Page")]
        [SerializeField] GameObject _questRightPage;
        [SerializeField] TMP_Text _questTitle;
        [SerializeField] TMP_Text _questDescription;
        [SerializeField] GameObject _objectivePrefab;
        [SerializeField] Transform _objectiveContent;
        [SerializeField] Sprite _emptyCheckmark;
        [SerializeField] Sprite _filledCheckmark;

        private List<GameObject> _questViews = new List<GameObject>();
        private List<GameObject> _objectivesViews = new List<GameObject>();
        private QuestView _currentQuestView = null;
        public override void EndChapter()
        {
            _questCanvas.gameObject.SetActive(false);
        }

        public override void StartChapter(bool readFromStart = true)
        {
            _questCanvas.gameObject.SetActive(true);
            PopulateQuestScrollView();
            if (QuestManager.Instance._currentQuests.Count == 0)
            {
                _questRightPage.SetActive(false);
            }
            else
            {
                _questRightPage.SetActive(true);
                OnQuestClicked(QuestManager.Instance._currentQuests[0]);
            }
        }
        private void PopulateQuestScrollView()
        {
            foreach (var quest in _questViews)
            {
                Destroy(quest);
            }
            _questViews.Clear();

            foreach (Quest quest in QuestManager.Instance._currentQuests)
            {
                if (!quest.IsHidden)
                {
                    GameObject go = Instantiate(_questPrefab, _questContent);
                    _questViews.Add(go);
                    go.GetComponent<QuestView>().Chapter_Quest = this;
                    go.GetComponent<QuestView>().SetButton(quest.Title, quest);
                }
            }
        }
        public void OnQuestClicked(Quest quest)
        {
            if (_currentQuestView != null && _currentQuestView.Quest != quest)
            {
                _currentQuestView.GetComponentInChildren<TMP_Text>().fontStyle = FontStyles.Normal;
            }
            foreach (GameObject questViewGO in _questViews)
            {
                if (questViewGO.GetComponent<QuestView>().Quest == quest)
                {
                    _currentQuestView = questViewGO.GetComponent<QuestView>();
                    _currentQuestView.GetComponentInChildren<TMP_Text>().fontStyle = FontStyles.Underline;
                }
            }

            _questTitle.text = quest.Title;
            _questDescription.text = quest.Description;

            foreach (var obj in _objectivesViews)
            {
                Destroy(obj);
            }
            _objectivesViews.Clear();
            foreach (Objective obj in quest._objectives)
            {
                GameObject go = Instantiate(_objectivePrefab, _objectiveContent);
                _objectivesViews.Add(go);
                go.GetComponent<ObjectiveView>().Text.text = obj.Display();
                if (obj.IsDone)
                    go.GetComponent<ObjectiveView>().Checkmark.sprite = _filledCheckmark;
                else
                    go.GetComponent<ObjectiveView>().Checkmark.sprite = _emptyCheckmark;
            }
        }
    }
}
