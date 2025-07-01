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
using System.Linq;
using System;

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
        [SerializeField] private Image characterIlluLeft;
        [SerializeField] private Image characterIlluRight;
        [SerializeField] private GameObject mainDialogueBg;
        [SerializeField] private TMP_Text mainDialogueText;
        [SerializeField] private TMP_Text characterNameLeft;
        [SerializeField] private TMP_Text characterNameRight;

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
        DialogueCharacter leftChara;
        DialogueCharacter rightChara;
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

            HandleCharacterTag(currentPassage);
            HandleLocationTag(currentPassage);

            //Update Buttons
            int buttonId = 0;
            buttonNumber = 0;
            textCanvasOptions.gameObject.SetActive(true);


            //Update Main Text
            mainDialogueText.gameObject.SetActive(true);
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
        private void HandleLocationTag(TweePassage currentPassage)
        {
            if (currentPassage.locationName != null)
            {
                if (dialogueData.CurrentAdventure.locationBackgrounds.ContainsKey(currentPassage.locationName))
                {
                    locationBackground.gameObject.SetActive(true);
                    locationBackground.sprite = dialogueData.CurrentAdventure.locationBackgrounds[currentPassage.locationName];
                }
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
        private void HandleCharacterTag(TweePassage currentPassage)
        {
            // Update Character Illu
            if (currentPassage.characterLeft != null)
            {
                if (currentPassage.characterLeft == "none")
                {
                    characterIlluLeft.gameObject.SetActive(false);
                }
                else
                {
                    char LeftPoseNumberChar = currentPassage.characterLeft.Last();
                    int LeftPoseNumber = 0;
                    if (System.Char.IsDigit(LeftPoseNumberChar))
                    {
                        LeftPoseNumber = int.Parse(LeftPoseNumberChar.ToString());
                        leftChara = DialogueManager.Instance.characters[currentPassage.characterLeft.TrimEnd(currentPassage.characterLeft[currentPassage.characterLeft.Length - 1])];
                    }
                    else
                    {
                        leftChara = DialogueManager.Instance.characters[currentPassage.characterLeft];
                    }

                    if (leftChara.characterSprites.Count == 0)
                    {
                        characterIlluLeft.gameObject.SetActive(false);
                    }
                    else
                    {
                        characterIlluLeft.gameObject.SetActive(true);
                        characterIlluLeft.sprite = leftChara.characterSprites[LeftPoseNumber];
                    }
                }
            }

            if (currentPassage.characterRight != null)
            {
                if (currentPassage.characterRight == "none")
                {
                    characterIlluRight.gameObject.SetActive(false);
                }
                else
                {
                    char RigthPoseNumberChar = currentPassage.characterRight.Last();
                    int RigthPoseNumber = 0;

                    if (System.Char.IsDigit(RigthPoseNumberChar))
                    {
                        RigthPoseNumber = int.Parse(RigthPoseNumberChar.ToString());
                        rightChara = DialogueManager.Instance.characters[currentPassage.characterRight.TrimEnd(currentPassage.characterRight[currentPassage.characterRight.Length - 1])];
                    }
                    else
                    {
                        rightChara = DialogueManager.Instance.characters[currentPassage.characterRight];
                    }

                    if (rightChara.characterSprites.Count == 0)
                    {
                        characterIlluRight.gameObject.SetActive(false);
                    }
                    else
                    {
                        characterIlluRight.gameObject.SetActive(true);
                        characterIlluRight.sprite = rightChara.characterSprites[RigthPoseNumber];
                    }
                }
            }

            // Switch speaking character
            if (currentPassage.characterSpeaking == "l")
            {
                characterNameRight.gameObject.SetActive(false);
                characterNameLeft.gameObject.SetActive(true);
                characterNameLeft.text = leftChara.characterName;
                characterNameLeft.color = leftChara.characterColor;
                mainDialogueBg.transform.localRotation = Quaternion.Euler(0, 180, 0);
            }
            else if (currentPassage.characterSpeaking == "r")
            {
                characterNameLeft.gameObject.SetActive(false);
                characterNameRight.gameObject.SetActive(true);
                characterNameRight.text = rightChara.characterName;
                characterNameRight.color = rightChara.characterColor;
                mainDialogueBg.transform.localRotation = Quaternion.Euler(0, 0, 0);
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
