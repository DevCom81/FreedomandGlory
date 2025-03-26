using Managers;
using StoryManager;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

namespace Dialogue
{
    [Serializable]
    public class DialogueManagerData
    {
        [SerializeField, ReadOnly(true)] public StoryData currentStoryData;
        [SerializeField, ReadOnly(true)] public StoryData bookmarkStoryData;
        public bool hasSeenIntro = false;
        public bool returnToText = false;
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

        }
    }
}
