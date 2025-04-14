using Dialogue;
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
        public int currentAdventureId;
        public int currentChapterId;
        [SerializeField, ReadOnly(true)] public DialogueSceneData currentSceneData;
        [SerializeField, ReadOnly(true)] public DialogueSceneData bookmarkSceneData;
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

        public Adventure CurrentAdventure { get => adventures[data.currentAdventureId]; }
        public DialogueChapter CurrentChapter { get => CurrentAdventure.chapters[data.currentChapterId]; }

        public void NewGame()
        {
            data.currentSceneData = null;
            data.bookmarkSceneData = null;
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
