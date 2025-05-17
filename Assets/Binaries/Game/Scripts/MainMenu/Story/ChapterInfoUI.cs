using Managers;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace MainMenu
{
    public class ChapterInfoUI : MonoBehaviour
    {
        #region Fields

        [Header("Adventure")]
        [SerializeField] public TextMeshProUGUI adventureTitle;

        [Header("Chapter")]
        public ChapterSelectionItem currentChapter;
        [SerializeField] private TextMeshProUGUI chapterNumber;
        [SerializeField] private TextMeshProUGUI chapterTitle;
        [SerializeField] private TextMeshProUGUI chapterUnlocked;
        [SerializeField] private TextMeshProUGUI chapterDescription;
        [SerializeField] private CanvasSwitcher canvasSwitcher;
        [SerializeField] private CanvasSwitcher lockUnlockSwitcher;

        #endregion

        #region Methods

        #region Unity Life Cycle
        #endregion

        #region Setter

        public void SetCurrentChapter(ChapterSelectionItem _currentChapter)
        {
            currentChapter = _currentChapter;

            chapterNumber.text = currentChapter.ChapterNumber;
            chapterTitle.text = currentChapter.TitleName;
            chapterDescription.text = currentChapter.Description;

            switch (currentChapter.chapterData.state)
            {
                case Dialogue.EDialogueChapterState.AVAILABLE:
                    lockUnlockSwitcher.SwitchCanva(0);
                    canvasSwitcher.gameObject.SetActive(true);
                    canvasSwitcher.SwitchCanva(2);
                    break;
                case Dialogue.EDialogueChapterState.UNLOCKED:
                    lockUnlockSwitcher.SwitchCanva(1);
                    canvasSwitcher.gameObject.SetActive(true);
                    canvasSwitcher.SwitchCanva(1);
                    break;
                case Dialogue.EDialogueChapterState.CURRENT:
                    lockUnlockSwitcher.SwitchCanva(1);
                    canvasSwitcher.gameObject.SetActive(true);
                    canvasSwitcher.SwitchCanva(0);
                    break;
                case Dialogue.EDialogueChapterState.DONE:
                    lockUnlockSwitcher.SwitchCanva(2);
                    canvasSwitcher.gameObject.SetActive(false);
                    break;
                case Dialogue.EDialogueChapterState.IN_WRITTING:
                    lockUnlockSwitcher.SwitchCanva(3);
                    canvasSwitcher.gameObject.SetActive(false);
                    break;
            }
            /*if(currentChapter.IsUnlocked)
            {
                //canvasSwitcher.SwitchCanva(currentChapter.IsAlreadyStart ? 0 : 1);
                //canvasSwitcher.SwitchCanva(SaveManager.Instance.HasSaveData() ? 0 : 1);
            }
            else
            {
                canvasSwitcher.SwitchCanva(2);
            }*/
        }

        public void SetCurrentAdventure(AdventureSelectionItem adventureItem)
        {
            adventureTitle.text = adventureItem.adventure.title;
            SetCurrentChapter(adventureItem.chapterItems[0]);
        }

        #endregion

        #endregion
    }
}
