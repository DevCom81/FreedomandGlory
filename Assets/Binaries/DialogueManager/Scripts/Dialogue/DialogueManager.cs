using System.Collections;
using System.Collections.Generic;
using StoryManager;
using TwineParser;
using UnityEngine;

namespace Managers
{
    public class DialogueManager : Manager<DialogueManager>
    {
        #region Field
        //SERIALIZED
        [Header("Stories")]
        [SerializeField] public List<Story> stories;
        [SerializeField] public List<Story> sideStories;
        [SerializeField] public List<string> unlockedLocations;
        [SerializeField] private SerializableDictionary<string, DialogueCharacter> _characters;
        [SerializeField] private List<string> happenedEvents = new List<string>();


        //PRIVATE
        private Story currentStory = null;
        [SerializeField] private TweePassage currentPassage = null;
        private Story bookmarkStory = null;
        private string bookmarkPassageName = null;
        private float time = 0f;
        public bool hasSeenIntro = false;


        #endregion
    }
}
