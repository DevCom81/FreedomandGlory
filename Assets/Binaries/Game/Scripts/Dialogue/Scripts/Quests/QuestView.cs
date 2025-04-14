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
        [SerializeField] Button button;
        Chapter_Quest chapter_Quest;
        Quest quest;

        public Button Button { get => button; set => button = value; }
        public Quest Quest { get => quest; set => quest = value; }
        public Chapter_Quest Chapter_Quest { get => chapter_Quest; set => chapter_Quest = value; }

        public void SetText(string _text)
        {
            button.GetComponentInChildren<TMP_Text>().text = _text;
        }
        public void SetButton(string _text, Quest _quest)
        {
            button.GetComponentInChildren<TMP_Text>().text = _text;
            this.quest = _quest;
            button.onClick.AddListener(() => Chapter_Quest.OnQuestClicked(_quest));
        }
    }
}
