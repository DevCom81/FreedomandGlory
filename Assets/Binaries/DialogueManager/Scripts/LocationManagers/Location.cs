using System.Collections;
using System.Collections.Generic;
using CrewManagement;
using Menu;
using Quests;
using StoryManager;
using UnityEngine;
using UnityEngine.UI;

namespace StoryManager
{
    public class Location : MonoBehaviour
    {
        #region Champs
        [SerializeField] protected StoriesData _storyData;
        [SerializeField] protected DialogueViewer _dialogueViewer;
        [SerializeField] protected SerializableDictionary<Button, Story> _availableStories = new SerializableDictionary<Button, Story>();
        [SerializeField] protected SerializableDictionary<Button, Location> _availableLocation = new SerializableDictionary<Button, Location>();
        [SerializeField] private List<Story> _attachedStory = new List<Story>();
        [SerializeField] protected Crew _crew;
        [SerializeField] private string _title;
        [SerializeField] private bool _isUnlocked = false;
        [SerializeField] private Journal _journal;
        [SerializeField] private InGameMenuSystem _menu;
        private System.Random random = new System.Random();
        // PUBLIC
        public string Title { get => _title; set => _title = value; }
        public bool IsUnlocked { get => _isUnlocked; set => _isUnlocked = value; }
        #endregion

        private void Start() {
            _journal.OnCloseJournal.AddListener(() => {UpdateButtons();});
            _menu.CloseMenu.AddListener(() => {UpdateButtons();});
            UpdateButtons();
        }
        public Canvas GetCanvas()
        {
            return gameObject.GetComponent<Canvas>();
        }
        public virtual void OpenLocation()
        {
            _crew.SetLocation(Title);
            if (_attachedStory.Count > 0)
            {
                List<Story> possibleStories = new List<Story>();
                foreach (Story story in _attachedStory)
                {
                    if (story.IsUnlocked())
                    {
                        if (story.IsMainStory)
                        {
                            possibleStories.Clear();
                            possibleStories.Add(story);
                            break;
                        }
                        possibleStories.Add(story);
                    }
                }
                if (possibleStories.Count > 0)
                {
                    GoToStory(possibleStories[random.Next(possibleStories.Count)].GetTitle());
                    return;
                }
            }
            GetCanvas().gameObject.SetActive(true);
            UpdateButtons();
            //QuestObserver.Instance.OnLocationChanged.Invoke(Title);
        }
        public void CloseLocation()
        {
            GetCanvas().gameObject.SetActive(false);
            //TODO Save the game
        }
        public void ChangeLocation(Location newLocation)
        {
            GetCanvas().gameObject.SetActive(false);
            newLocation.OpenLocation();
        }
        public void GoToStory(string storyTitle)
        {
            _storyData.GoToStory(storyTitle);
            CloseLocation();
            _dialogueViewer.StartStory();
        }
        public void UpdateButtons()
        {
            foreach(KeyValuePair<Button, Story> buttonStory in _availableStories)
            {
                if (!buttonStory.Value.IsUnlocked())
                {
                    buttonStory.Key.gameObject.SetActive(false);
                }
                else
                {
                    buttonStory.Key.gameObject.SetActive(true);
                    buttonStory.Key.onClick.RemoveAllListeners();
                    buttonStory.Key.onClick.AddListener(() => {GoToStory(buttonStory.Value.GetTitle());});
                }
            }
            foreach(KeyValuePair<Button, Location> buttonLocation in _availableLocation)
            {
                if (_storyData._unlockedLocations.Contains(buttonLocation.Value.Title))
                {
                    buttonLocation.Key.gameObject.SetActive(true);
                    buttonLocation.Key.onClick.RemoveAllListeners();
                    buttonLocation.Key.onClick.AddListener(() => {ChangeLocation(buttonLocation.Value);});
                }
                else
                {
                    buttonLocation.Key.gameObject.SetActive(false);
                }
            }
        }
        // TODO Move this somewhere else
        public void Quit()
        {
            Application.Quit();
        }
    }
}
