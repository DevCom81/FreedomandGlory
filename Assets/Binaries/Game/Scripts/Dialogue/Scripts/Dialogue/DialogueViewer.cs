using System.Collections;
using System.Collections.Generic;
using CrewManagement;
using Locations;
using Managers;
using Dialogue;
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
        [SerializeField] private SO_Dialogue dialogueData;
        [Header("Dialogue UI")]
        [SerializeField] private Canvas dialogueCanvas;
        [SerializeField] private Image locationBackground;
        [Header("Main Canvas")]
        [SerializeField] private Canvas textCanvasOptions;
        [SerializeField] private Button optionButton0;
        [SerializeField] private Button optionButton1;
        [SerializeField] private Button optionButton2;
        [SerializeField] private Button optionButton3;
        [SerializeField] private Image characterIllu;
        [SerializeField] private TMP_Text mainDialogueText;
        [SerializeField] private TMP_Text characterName;
        [Header("Short Canvas")]
        [SerializeField] private Canvas textCanvasShort;
        [SerializeField] private Button nextButton;
        [SerializeField] private Image shortCharacterIllu;
        [SerializeField] private TMP_Text shortDialogueText;
        [SerializeField] private TMP_Text shortCharacterName;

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

        public PassageParser PassageParser { get => passageParser; }
        #endregion

        #region Unity Life Cycle
        void Start()
        {
            SetupButton();
            DialogueManager.Instance.dialogueViewer = this;
            DialogueManager.Instance.OnDialogueSceneLoaded();
        }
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

            SetLocationBackground(DialogueManager.Instance.currentScene);

            //Update Buttons
            int buttonId = 0;
            buttonNumber = 0;
            if (currentPassage.links.Count == 1 && currentPassage.links[0].linkText.Equals("Suite"))
            {
                textCanvasOptions.gameObject.SetActive(false);
                textCanvasShort.gameObject.SetActive(true);

                // Update Character
                DialogueCharacter character = DialogueManager.Instance.characters[currentPassage.character];
                
                characterIllu.gameObject.SetActive(false);
                characterName.gameObject.SetActive(false);
                mainDialogueText.gameObject.SetActive(false);
                shortCharacterIllu.gameObject.SetActive(true);
                shortCharacterName.gameObject.SetActive(true);
                shortDialogueText.gameObject.SetActive(true);

                shortCharacterName.text = character.characterName;
                shortCharacterName.color = character.characterColor;
                if (character.characterSprite == null)
                {
                    shortCharacterIllu.gameObject.SetActive(false);
                    shortDialogueText.rectTransform.offsetMin = new Vector2(-284, shortDialogueText.rectTransform.offsetMin.y);
                    shortCharacterName.rectTransform.offsetMin = new Vector2(-284, shortCharacterName.rectTransform.offsetMin.y);
                }
                else
                {
                    shortCharacterIllu.gameObject.SetActive(true);
                    shortCharacterName.rectTransform.offsetMin = new Vector2(0, shortCharacterName.rectTransform.offsetMin.y);
                    shortDialogueText.rectTransform.offsetMin = new Vector2(0, shortDialogueText.rectTransform.offsetMin.y);
                    shortCharacterIllu.sprite = character.characterSprite;
                    shortCharacterIllu.rectTransform.anchoredPosition = character.IlluPosition;
                }
                //Update Main Text
                shortDialogueText.text = PassageParser.ApplyTextTags(currentPassage.body);

                string nextPassage = currentPassage.links[0].passageName;
                nextButton.onClick.RemoveAllListeners();
                nextButton.onClick.AddListener(() => { GoToPassage(nextPassage); });
            }
            else 
            {
                textCanvasShort.gameObject.SetActive(false);
                textCanvasOptions.gameObject.SetActive(true);

                // Update Character
                DialogueCharacter character = DialogueManager.Instance.characters[currentPassage.character];
               
                shortCharacterIllu.gameObject.SetActive(false);
                shortCharacterName.gameObject.SetActive(false);
                shortDialogueText.gameObject.SetActive(false);
                characterIllu.gameObject.SetActive(true);
                characterName.gameObject.SetActive(true);
                mainDialogueText.gameObject.SetActive(true);

                characterName.text = character.characterName;
                characterName.color = character.characterColor;
                if (character.characterSprite == null)
                {
                    characterIllu.gameObject.SetActive(false);
                    characterName.rectTransform.offsetMin = new Vector2(-284, characterName.rectTransform.offsetMin.y);
                    mainDialogueText.rectTransform.offsetMin = new Vector2(-284, mainDialogueText.rectTransform.offsetMin.y);
                    foreach(Button b in optionButtons)
                    {
                        b.GetComponent<RectTransform>().offsetMin = new Vector2(-284, b.GetComponent<RectTransform>().offsetMin.y);
                    }
                }
                else
                {
                    characterName.rectTransform.offsetMin = new Vector2(0, characterName.rectTransform.offsetMin.y);
                    mainDialogueText.rectTransform.offsetMin = new Vector2(0, mainDialogueText.rectTransform.offsetMin.y);
                    characterIllu.gameObject.SetActive(true);
                    characterIllu.sprite = character.characterSprite;
                    characterIllu.rectTransform.anchoredPosition = character.IlluPosition;
                    foreach(Button b in optionButtons)
                    {
                        b.GetComponent<RectTransform>().offsetMin = new Vector2(0, b.GetComponent<RectTransform>().offsetMin.y);
                    }
                }
                //Update Main Text
                mainDialogueText.text = PassageParser.ApplyTextTags(currentPassage.body);
                

                for (int i = 0; i < currentPassage.links.Count; i++)
                {
                    if (buttonId > 3)
                        break;

                    string nextPassage = currentPassage.links[i].passageName;
                    if (PassageParser.TestConditions(currentPassage.links[i].conditions))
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
                }
            }
            UpdateButtons();
        }

        public void DisplayStoryEnd(TweePassage currentPassage)
        {
            PassageParser.ApplyTextTags(currentPassage.body);
            if (locations.ContainsKey(currentPassage.title))
            {
                dialogueCanvas.gameObject.SetActive(false);
                if (currentPassage.locationName == currentPassage.title)
                    locations[currentPassage.title].OpenLocation(true);
                else
                    locations[currentPassage.title].OpenLocation();
            }            
            PassageParser.sailorsInStory.Clear();

        }
        private void SetLocationBackground(DialogueScene currentScene)
        {
            if (currentScene.sceneBackground == null)
            {
                locationBackground.gameObject.SetActive(false);
                return;
            }
            else
            {
                locationBackground.gameObject.SetActive(true);
                locationBackground.sprite = currentScene.sceneBackground;
            }
        }
        public void DayPassedChanges()
        {
            summaryCanvas.gameObject.SetActive(true);
            changesCanvas.gameObject.SetActive(true);
            treasureText.text = crew.GetMoney()+" + 0"+"- "+crew.GetCrewPay();
            foodText.text = crew.inventory.GetItemAmount("Food")+" + 0"+"- "+(crew.TotalCrewCount()+1).ToString();
        }
        public void DayPassedResult()
        {
            crew.DayPassed();
            changesCanvas.gameObject.SetActive(false);
            resultsCanvas.gameObject.SetActive(true);
            currentRessourcesText.text = crew.GetMoney()+"\n"+crew.inventory.GetItemAmount("Food");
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
        public void GoToPassage(TweePassage _nextPassage)
        {
            optionButtons[0].onClick.RemoveAllListeners();
            optionButtons[1].onClick.RemoveAllListeners();
            optionButtons[2].onClick.RemoveAllListeners();
            optionButtons[3].onClick.RemoveAllListeners();

            nextPassage = _nextPassage;
            UpdateButtons();
        }

        private void GoToPassage(string _nextPassage)
        {
            optionButtons[0].onClick.RemoveAllListeners();
            optionButtons[1].onClick.RemoveAllListeners();
            optionButtons[2].onClick.RemoveAllListeners();
            optionButtons[3].onClick.RemoveAllListeners();

            nextPassage = DialogueManager.Instance.currentScene.GetPassages()[_nextPassage];
            DialogueManager.Instance.currentPassage = nextPassage;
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
