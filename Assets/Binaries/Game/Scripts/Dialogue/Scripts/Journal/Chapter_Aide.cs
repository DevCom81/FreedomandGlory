using System.Collections;
using System.Collections.Generic;
using Managers;
using UI;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

namespace CrewManagement
{
    public class Chapter_Options : JournalChapter
    {
        #region Champs
        [Header("Data")]
        [SerializeField] private Crew crew;
        [Header("UI")]
        [SerializeField] private Canvas optionsCanvas;
        [SerializeField] private CanvasSwitcher canvasSwitcher;

        #endregion
        public override void EndChapter()
        {
            optionsCanvas.gameObject.SetActive(false);

        }

        public override void StartChapter(bool _readFromStart = true)
        {
            optionsCanvas.gameObject.SetActive(true);
            pageCount = crew.data.unlockedHelpPageIds.Count;
            if (pageCount == 0)
            {
                PageLeft();
                return;
            }
            currentPage = _readFromStart ? 0 : pageCount-1;
            canvasSwitcher.SwitchCanva(crew.data.unlockedHelpPageIds[currentPage]);
        } 

        public override void PageLeft()
        {
            if (currentPage == 0) // Chapter's first page
            {
                prevChapterEvent.Invoke();
            }
            else
            {
                currentPage--;
                canvasSwitcher.SwitchCanva(crew.data.unlockedHelpPageIds[currentPage]);
            }
        }
        public override void PageRight()
        {
            if (currentPage == pageCount-1) // Chapter's last page
            {
                nextChapterEvent.Invoke();
            }
            else
            {
                currentPage++;
                canvasSwitcher.SwitchCanva(crew.data.unlockedHelpPageIds[currentPage]);
            }
        }
    }
}
