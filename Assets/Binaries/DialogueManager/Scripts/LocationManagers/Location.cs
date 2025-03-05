using System;
using System.Collections;
using System.Collections.Generic;
using CrewManagement;
using Managers;
using Menu;
using Quests;
using StoryManager;
using UnityEngine;
using UnityEngine.UI;

namespace Locations
{

    public class Location : MonoBehaviour
    {
        #region Fields
        [Header("Data")]
        [SerializeField] protected StoriesData storyData;
        [SerializeField] protected DialogueViewer_V0 dialogueViewer;
        [SerializeField] protected Crew crew;
        [Header("Location Info")]
        [SerializeField] public string locationName;
        [SerializeField] public ELocationId locationId;
        [Header("Navigation")]
        [SerializeField] public List<Story> attachedStory = new List<Story>();
        [SerializeField] public SerializableDictionary<Button, Story> accessibleStories = new SerializableDictionary<Button, Story>();
        [SerializeField] public SerializableDictionary<Button, Location> accessibleLocation = new SerializableDictionary<Button, Location>();
        private System.Random random = new System.Random();
        // PUBLIC
        #endregion

        #region Methods
        public virtual void OpenLocation()
        {
            crew.SetLocation(locationId);
            LocationManager.Instance.currentLocation = this;

            // Look for stories that trigger when entering a the location
            if (attachedStory.Count > 0)
            {
                List<Story> possibleStories = new List<Story>();
                foreach (Story story in attachedStory)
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
    
            gameObject.SetActive(true);
            SetupButtons();
        }
        protected void SetupButtons()
        {
            // Button for accessible stories and location appear if this story/location is unlocked
            foreach(KeyValuePair<Button, Story> buttonStory in accessibleStories)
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
            foreach(KeyValuePair<Button, Location> buttonLocation in accessibleLocation)
            {
                if (LocationManager.Instance.IsLocationLocked(buttonLocation.Value.locationId))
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
        public void CloseLocation()
        {
            gameObject.SetActive(false);
            //TODO Save the game
        }
        protected void ChangeLocation(Location newLocation)
        {
            CloseLocation();
            newLocation.OpenLocation();
        }
        protected void GoToStory(string storyTitle)
        {
            storyData.GoToStory(storyTitle);
            LocationManager.Instance.currentLocation = null;
            CloseLocation();
            dialogueViewer.StartStory();
        }
        #endregion
    }
}
