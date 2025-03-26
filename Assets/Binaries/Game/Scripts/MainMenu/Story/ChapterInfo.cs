using Managers;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UI;
using UnityEngine;

namespace MainMenu
{
    public class ChapterInfo : MonoBehaviour
    {
        #region Fields

        private Chapter currentChapter;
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

        public void SetCurrentChapter(Chapter _currentChapter)
        {
            currentChapter = _currentChapter;

            chapterNumber.text = currentChapter.ChapterNumber;
            chapterTitle.text = currentChapter.TitleName;
            chapterDescription.text = currentChapter.Description;
            lockUnlockSwitcher.SwitchCanva(currentChapter.IsUnlocked ? 0 : 1);
            if(currentChapter.IsUnlocked){
                //canvasSwitcher.SwitchCanva(currentChapter.IsAlreadyStart ? 0 : 1);
                canvasSwitcher.SwitchCanva(SaveManager.Instance.HasSaveData() ? 0 : 1);
            }
            else
            {
                canvasSwitcher.SwitchCanva(2);
            }
        }

        #endregion

        #endregion
    }
}
