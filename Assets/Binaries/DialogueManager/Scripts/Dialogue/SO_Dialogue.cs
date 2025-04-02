using StoryManager;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Dialogue
{
    public enum EBattleStatus
    {
        NOT_IN_BATTLE,
        VICTORY,
        DEFEAT
    }
    [Serializable]
    public class DialogueManagerData
    {
        [SerializeField, ReadOnly(true)] public StoryData currentStoryData;
        [SerializeField, ReadOnly(true)] public StoryData bookmarkStoryData;
        public bool hasSeenIntro = false;
        public bool returnToText = false;
        public EBattleStatus battleStatus = EBattleStatus.NOT_IN_BATTLE;
        [SerializeField, HideInInspector] public List<string> happenedEvents = new List<string>();
    }

    [CreateAssetMenu(fileName = "Dialogue", menuName = "Dialogue/DialogueInfo", order = 2)]
    public class SO_Dialogue : ScriptableObject
    {
        [SerializeField] public DialogueManagerData data;

        public void NewGame()
        {
            data.currentStoryData = null;
            data.bookmarkStoryData = null;
            data.hasSeenIntro = false;
            data.returnToText = false;
        }

        public void Victory()
        {
            data.battleStatus = EBattleStatus.VICTORY;
            SceneManager.LoadScene("DialogueScene");
        }
        public void Defeat()
        {
            data.battleStatus = EBattleStatus.DEFEAT;
            SceneManager.LoadScene("DialogueScene");
        }
    }
}
