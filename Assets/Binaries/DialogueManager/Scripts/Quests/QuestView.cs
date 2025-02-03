using System.Collections;
using System.Collections.Generic;
using CrewManagement;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Quests
{
    public class QuestView : MonoBehaviour
    {
        [SerializeField] Button _button;
        Chapter_Quest chapter_Quest;
        Quest _quest;

        public Button Button { get => _button; set => _button = value; }
        public Quest Quest { get => _quest; set => _quest = value; }
        public Chapter_Quest Chapter_Quest { get => chapter_Quest; set => chapter_Quest = value; }

        public void SetText(string text)
        {
            _button.GetComponentInChildren<TMP_Text>().text = text;
        }
        public void SetButton(string text, Quest quest)
        {
            _button.GetComponentInChildren<TMP_Text>().text = text;
            _quest = quest;
            _button.onClick.AddListener(() => Chapter_Quest.OnQuestClicked(quest));
        }
    }
}
