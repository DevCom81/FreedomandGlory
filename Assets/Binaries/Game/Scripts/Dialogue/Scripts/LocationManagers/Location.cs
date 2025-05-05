using System;
using System.Collections;
using System.Collections.Generic;
using CrewManagement;
using Managers;
using Menu;
using Quests;
using Dialogue;
using UnityEngine;
using UnityEngine.UI;

namespace Locations
{

    public class Location : MonoBehaviour
    {
        #region Fields
        [Header("Data")]
        [SerializeField] protected Crew crew;
        [Header("Location Info")]
        [SerializeField] public GameObject locationCamera;
        [SerializeField] public string locationName;
        [SerializeField] public ELocationId locationId;
        [SerializeField] public Sprite background;
        [Header("Navigation")]
        [SerializeField] public List<DialogueScene> attachedStory = new List<DialogueScene>();
        [SerializeField] public SerializableDictionary<Button, DialogueScene> accessibleStories = new SerializableDictionary<Button, DialogueScene>();
        [SerializeField] public SerializableDictionary<Button, Location> accessibleLocation = new SerializableDictionary<Button, Location>();
        private System.Random random = new System.Random();
        // PUBLIC
        #endregion

        #region Methods
        public void MoveToLocation()
        {
            gameObject.SetActive(true);
            StartCoroutine("MovingToLocationAnim");
        }
        public virtual void OpenLocation()
        {
            crew.SetLocation(locationId);
            LocationManager.Instance.currentLocation = this;
            locationCamera.gameObject.SetActive(true);

            // Look for stories that trigger when entering a the location
            if (attachedStory.Count > 0)
            {
                List<DialogueScene> possibleStories = new List<DialogueScene>();
                foreach (DialogueScene story in attachedStory)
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
    
            GetComponent<CanvasGroup>().alpha = 1;
            gameObject.SetActive(true);
            SetupButtons();
        }
        protected void SetupButtons()
        {
            // Button for accessible stories and location appear if this story/location is unlocked
            foreach(KeyValuePair<Button, DialogueScene> buttonStory in accessibleStories)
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
            GetComponent<CanvasGroup>().alpha = 0;
            gameObject.SetActive(false);
            locationCamera.SetActive(false);
            //TODO Save the game
        }
        protected void ChangeLocation(Location newLocation)
        {
            CloseLocation();
            newLocation.locationCamera.SetActive(true);
            newLocation.MoveToLocation();
        }

        protected void GoToStory(string storyTitle)
        {
            DialogueManager.Instance.GoToScene(storyTitle);
            DialogueManager.Instance.StartStory();
            LocationManager.Instance.currentLocation = null;
            CloseLocation();
        }

        private IEnumerator MovingToLocationAnim()
        {
            yield return new WaitForSeconds(2f);
            OpenLocation();
        }
        #endregion
    }
}
