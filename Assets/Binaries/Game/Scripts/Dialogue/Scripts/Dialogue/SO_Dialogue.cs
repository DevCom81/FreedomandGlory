using Dialogue;
using MainMenu;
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
        public bool hasSeenIntro = false;
        public bool returnToText = false;
        public EBattleStatus battleStatus = EBattleStatus.NOT_IN_BATTLE;
        [SerializeField, HideInInspector] public List<string> happenedEvents = new List<string>();
    }

    [CreateAssetMenu(fileName = "DialogueInfo", menuName = "Dialogue/DialogueInfo", order = 3)]
    public class SO_Dialogue : ScriptableObject
    {
        public List<Adventure> adventures;
        public DialogueManagerData data;

        public Adventure CurrentAdventure { get => adventures[ProfileManager.Instance.CurrentProfile.data.currentAdventureId]; }
        public DialogueChapter CurrentChapter { get => CurrentAdventure.chapters[ProfileManager.Instance.CurrentProfile.data.currentChapterId]; }

        public void NewGame()
        {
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
