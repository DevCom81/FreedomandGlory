using System.Collections;
using System.Collections.Generic;
using CrewManagement;
using Locations;
using Managers;
using StoryManager;
using TMPro;
using TwineParser;
using UnityEngine;
using UnityEngine.UI;

namespace MyNameSpace
{
    public class DialogueViewer : MonoBehaviour
    {
        #region Fields
        [Header("Data")]
        [SerializeField] private PassageParser passageParser;
        [SerializeField] private Crew crew;
        [Header("Dialogue UI")]
        [SerializeField] private Canvas dialogueCanvas;
        [SerializeField] private GameObject wipIlluGameObject; // Temporary while all character don't have illu
        [SerializeField] private GameObject wipIBgGameObject; // Temporary while all character don't have illu
        [SerializeField] private TMP_Text wipCharacterName; // Temporary while all character don't have illu
        [SerializeField] private TMP_Text wipMainDialogueText; // Temporary while all character don't have illu
        [SerializeField] private Image wipCharacterIllu; // Temporary while all character don't have illu
        [SerializeField] private Button optionButton0;
        [SerializeField] private Button optionButton1;
        [SerializeField] private Button optionButton2;
        [SerializeField] private Button optionButton3;
        [SerializeField] private Image characterIllu;
        [SerializeField] private TMP_Text mainDialogueText;
        [SerializeField] private TMP_Text characterName;
        [SerializeField] private GameObject bgGameObject;
        [SerializeField] private Image locationBackground;

        [Header("Day Passed Summary")]
        [SerializeField] private Canvas summaryCanvas;
        [SerializeField] private Canvas changesCanvas;
        [SerializeField] private TMP_Text treasureText;
        [SerializeField] private TMP_Text foodText;
        [SerializeField] private Canvas resultsCanvas;
        [SerializeField] private TMP_Text currentRessourcesText;

        [Header("Locations")]
        [SerializeField] public SerializableDictionary<string, Location> locations;

	    
        //PRIVATES
        private Button[] optionButtons = new Button[4];
        private TweePassage nextPassage;
        private int buttonNumber = 0;
        private System.Random random = new System.Random();
        #endregion

        #region Setup
        public void SetupButton()
        {
            optionButtons = new Button[4]{optionButton0,optionButton1, optionButton2, optionButton3};
        }
        #endregion
        #region Display
        public void DisplayNarration(TweePassage currentPassage)
        {
            //Change Canvas
            dialogueCanvas.gameObject.SetActive(true);

            SetLocationBackground(currentPassage.location);

            // Update Character
            DialogueCharacter character = DialogueManager.Instance.characters[currentPassage.character];
            if (character.illuIsDone)
            {
                wipIlluGameObject.SetActive(false);
                wipCharacterName.gameObject.SetActive(false);
                wipMainDialogueText.gameObject.SetActive(false);
                wipIBgGameObject.SetActive(false);
                characterIllu.gameObject.SetActive(true);
                characterName.gameObject.SetActive(true);
                mainDialogueText.gameObject.SetActive(true);
                bgGameObject.SetActive(true);

                characterName.text = character.characterName;
                characterName.color = character.characterColor;
                characterIllu.sprite = character.characterSprite;
                //Update Main Text
                mainDialogueText.text = passageParser.ApplyTextTags(currentPassage.body);
            }
            else
            {
                wipIlluGameObject.SetActive(true);
                wipCharacterName.gameObject.SetActive(true);
                wipMainDialogueText.gameObject.SetActive(true);
                wipIBgGameObject.SetActive(true);
                characterIllu.gameObject.SetActive(false);
                characterName.gameObject.SetActive(false);
                mainDialogueText.gameObject.SetActive(false);
                bgGameObject.SetActive(false);

                if (character.characterName == "cap")
                {
                    wipCharacterName.text = crew.GetCaptain().GetName();
                }
                else
                {
                    wipCharacterName.text = character.characterName;
                }
                wipCharacterName.color = character.characterColor;
                wipCharacterIllu.sprite = character.characterSprite;
                //Update Main Text
                wipMainDialogueText.text = passageParser.ApplyTextTags(currentPassage.body);
            }

            //Update Buttons
            int buttonId = 0;
            buttonNumber = 0;
            for (int i = 0; i < currentPassage.links.Count; i++)
            {
                if (buttonId > 3)
                    break;

                string nextPassage = currentPassage.links[i].passageName;
                if (passageParser.TestConditions(currentPassage.links[i].conditions))
                {
                    if (nextPassage.Equals("END"))
                    {
                        optionButtons[buttonId].onClick.AddListener(() => { StartCoroutine("CGoToEnd"); });
                    }
                    else
                    {
                        optionButtons[buttonId].onClick.AddListener(() => { GoToPassage(nextPassage); });
                    }

                    optionButtons[buttonId].GetComponentInChildren<TMP_Text>().text = currentPassage.links[i].linkText;
                    buttonNumber++;
                    buttonId++;
                }
            };
            UpdateButtons();
        }
        public void DisplaySideStory(TweePassage currentPassage)
        {
            DialogueManager.Instance.data.bookmarkStory = DialogueManager.Instance.data.currentStory;
            DialogueManager.Instance.data.bookmarkPassageName = DialogueManager.Instance.data.currentPassage.links[0].passageName;
            List<Story> possibleSideStories = new List<Story>();
            foreach (Story story in DialogueManager.Instance.sideStories)
            {
                if (story.GetTitle()==currentPassage.title)
                {
                    possibleSideStories.Clear();
                    possibleSideStories.Add(story);
                    break;
                }
                else if (story.IsUnlocked() && passageParser.TestConditions(story.GetConditions()))
                    possibleSideStories.Add(story);
            }
            if (possibleSideStories.Count == 0)
            {
                DialogueManager.Instance.data.bookmarkStory = null;
                DialogueManager.Instance.data.bookmarkPassageName = null;
                GoToPassage(currentPassage.links[0].passageName);
            }
            else
            {
                DialogueManager.Instance.GoToSideStory(possibleSideStories[random.Next(possibleSideStories.Count-1)]);
            }
            DialogueManager.Instance.UpdateDialogue();
        }
        public void DisplayStoryEnd(TweePassage currentPassage)
        {
            passageParser.ApplyTextTags(currentPassage.body);
            if (locations.ContainsKey(currentPassage.title))
            {
                dialogueCanvas.gameObject.SetActive(false);
                locations[currentPassage.title].OpenLocation();
            }            
            passageParser.sailorsInStory.Clear();

        }
        private void SetLocationBackground(string _locationName)
        {
            if (_locationName == null)
            {
                return;
            }
            if (_locationName.Equals("default"))
            {
                locationBackground.gameObject.SetActive(false);
                return;
            }

            foreach(KeyValuePair<string,Location> location in locations)
            {
                if (location.Key.Equals(_locationName))
                {
                    locationBackground.gameObject.SetActive(true);
                    locationBackground.sprite = location.Value.background;
                    return;
                }
            }
        }
        public void DayPassedChanges()
        {
            summaryCanvas.gameObject.SetActive(true);
            changesCanvas.gameObject.SetActive(true);
            treasureText.text = crew.GetMoney()+" + 0"+"- "+crew.GetCrewPay();
            foodText.text = crew.data.inventory.GetItemAmount("Food")+" + 0"+"- "+(crew.TotalCrewCount()+1).ToString();
        }
        public void DayPassedResult()
        {
            crew.DayPassed();
            changesCanvas.gameObject.SetActive(false);
            resultsCanvas.gameObject.SetActive(true);
            currentRessourcesText.text = crew.GetMoney()+"\n"+crew.data.inventory.GetItemAmount("Food");
        }
        public void DayPassedClose()
        {
            resultsCanvas.gameObject.SetActive(false);
            summaryCanvas.gameObject.SetActive(false);
        }
        public void UpdateButtons()
        {
            for (int i = 0; i < 4; i++)
            {
                if (i < buttonNumber)
                {
                    optionButtons[i].gameObject.SetActive(true);
                }
                else
                {
                    optionButtons[i].gameObject.SetActive(false);
                }
            }
        }
        private void GoToPassage(string _nextPassage)
        {
            optionButtons[0].onClick.RemoveAllListeners();
            optionButtons[1].onClick.RemoveAllListeners();
            optionButtons[2].onClick.RemoveAllListeners();
            optionButtons[3].onClick.RemoveAllListeners();
            
            nextPassage = DialogueManager.Instance.data.currentStory.GetPassages()[_nextPassage];
            DialogueManager.Instance.data.currentPassage = nextPassage;
            DialogueManager.Instance.UpdateDialogue();
            UpdateButtons();
        }
        #endregion
        #region Coroutines
        private IEnumerator CGoToEnd()
        {
            // Hide the current buttons
            UpdateButtons();
            
            yield return null;
        }
        #endregion
    }
}
