using Attributes;
using Dialogue;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace MainMenu
{
    public class ChapterSelectionItem : MonoBehaviour
    {
        #region Fields

        [Header("Settings")]
        [SerializeField] public DialogueChapter chapterData;

        [Header("Components")]
        [SerializeField] private Image chapterImage;
        [SerializeField] private CanvasSwitcher stateCanvaseSwitcher;
        [SerializeField] private TextMeshProUGUI titleChapter;
        private Button clickableButton;
        public ChapterInfoUI chapterInfoUI;

        #endregion

        #region Properties

        public string ChapterNumber 
        { 
            get 
            { 
                if (!chapterData)
                    return "Chapitre 0";
                else
                    return $"Chapitre {chapterData.chapterId+1}";
            } 
        }
        public string TitleName { get { return chapterData.title; } }
        public string Description { get { return chapterData.desc; } }

        public bool IsUnlocked 
        { 
            get
            { 
                return chapterData.state != EDialogueChapterState.AVAILABLE || chapterData.state != EDialogueChapterState.IN_WRITTING; 
            } 
        }

        #endregion

        #region Methdods

        #region Unity Life Cycle

        void Start()
        {
            clickableButton = GetComponent<Button>();
            clickableButton.onClick.AddListener(() => chapterInfoUI.SetCurrentChapter(this));
            titleChapter.text = ChapterNumber;
            chapterImage.sprite = chapterData.background;
            UpdateStateImage();
        }

        private void OnValidate()
        {
            //titleChapter.text = ChapterNumber; 
            //lockImage.gameObject.SetActive(!IsUnlocked);
        }

        #endregion

        #region Settings

        public void Unlock()
        {
            chapterData.state = EDialogueChapterState.UNLOCKED;
            UpdateStateImage();
        }
        public void UpdateStateImage()
        {
            switch (chapterData.state)
            {
                case EDialogueChapterState.AVAILABLE:
                    stateCanvaseSwitcher.gameObject.SetActive(true);
                    stateCanvaseSwitcher.SwitchCanva(0);
                break;
                case EDialogueChapterState.UNLOCKED:
                    stateCanvaseSwitcher.gameObject.SetActive(false);
                break;
                case EDialogueChapterState.CURRENT:
                    stateCanvaseSwitcher.gameObject.SetActive(true);
                    stateCanvaseSwitcher.SwitchCanva(1);
                break;
                case EDialogueChapterState.DONE:
                    stateCanvaseSwitcher.gameObject.SetActive(true);
                    stateCanvaseSwitcher.SwitchCanva(2);
                break;
                case EDialogueChapterState.IN_WRITTING:
                    stateCanvaseSwitcher.gameObject.SetActive(true);
                    stateCanvaseSwitcher.SwitchCanva(3);
                break;
            }
        }

        #endregion

        #endregion
    }
}
