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
        [Header("Navigation")]
        [SerializeField] public List<DialogueScene> attachedStory = new List<DialogueScene>();
        [SerializeField] public SerializableDictionary<DialogueScene, Button> accessibleStories = new SerializableDictionary<DialogueScene, Button>();
        [SerializeField] public SerializableDictionary<Location, Button> accessibleLocation = new SerializableDictionary<Location, Button>();
        private System.Random random = new System.Random();
        // PUBLIC
        #endregion

        #region Methods
        public void MoveToLocation()
        {
            gameObject.SetActive(true);
            if (locationCamera != null)
            {
                locationCamera.gameObject.SetActive(true);
                StartCoroutine("MovingToLocationAnim");
            }
            else
            {
                OpenLocation();
            }
        }
        public virtual void OpenLocation(bool stay = false)
        {
            crew.SetLocation(locationId);
            LocationManager.Instance.currentLocation = this;

            // Look for stories that trigger when entering a the location
            if (attachedStory.Count > 0)
            {
                List<DialogueScene> possibleStories = new List<DialogueScene>();
                foreach (DialogueScene scene in attachedStory)
                {
                    if (scene.IsUnlocked())
                    {
                        if (scene.IsMainStory)
                        {
                            possibleStories.Clear();
                            possibleStories.Add(scene);
                            break;
                        }
                        possibleStories.Add(scene);
                    }
                }
                if (possibleStories.Count > 0)
                {
                    GoToStory(possibleStories[random.Next(possibleStories.Count)].GetTitle());
                    return;
                }
            }
    
            gameObject.SetActive(true);
            if (!stay)
            {
                StartCoroutine("FadeIn");
            }
            else
            {
                CanvasGroup canvas_group = GetComponent<CanvasGroup>();
                canvas_group.gameObject.SetActive(true);
                canvas_group.alpha = 1;
            }
            SetupButtons();
        }
        protected void SetupButtons()
        {
            // Button for accessible stories and location appear if this story/location is unlocked
            foreach (KeyValuePair<DialogueScene, Button> buttonStory in accessibleStories)
            {
                buttonStory.Value.gameObject.SetActive(false);
            }
            foreach (KeyValuePair<DialogueScene, Button> buttonStory in accessibleStories)
                {
                    if (buttonStory.Key.IsUnlocked())
                    {
                        buttonStory.Value.gameObject.SetActive(true);
                        buttonStory.Value.onClick.RemoveAllListeners();
                        buttonStory.Value.onClick.AddListener(() => { GoToStory(buttonStory.Key.GetTitle()); });
                    }
                }
            foreach(KeyValuePair<Location, Button> buttonLocation in accessibleLocation)
            {
                if (LocationManager.Instance.IsLocationLocked(buttonLocation.Key.locationId)||GameManager.Instance.DEBUG_MODE)
                {
                    buttonLocation.Value.gameObject.SetActive(true);
                    buttonLocation.Value.onClick.RemoveAllListeners();
                    buttonLocation.Value.onClick.AddListener(() => {ChangeLocation(buttonLocation.Key);});
                }
                else
                {
                    buttonLocation.Value.gameObject.SetActive(false);
                }
            }
        }
        public void CloseLocation()
        {
            CanvasGroup canvas_group = GetComponent<CanvasGroup>();
            canvas_group.alpha = 0;
            canvas_group.gameObject.SetActive(false);
            gameObject.SetActive(false);
            if (locationCamera != null)
                locationCamera.SetActive(false);
            //GetComponent<CanvasGroup>().alpha = 0;
            
        }
        protected void ChangeLocation(Location newLocation)
        {
            CloseLocation();
            if (newLocation.locationCamera != null)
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

        private IEnumerator FadeIn()
        {
            CanvasGroup canvas_group = GetComponent<CanvasGroup>();
            float fade_duration = LocationManager.Instance.fadeDuration;
            canvas_group.gameObject.SetActive(true);

            float t = 0;

            while (t < fade_duration)
            {
                t += Time.deltaTime;
                canvas_group.alpha = Mathf.Lerp(0, 1, t / fade_duration);
                yield return null;
            }

            canvas_group.alpha = 1;
        }
    }
}
