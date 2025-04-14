using System.Collections;
using System.Collections.Generic;
using Managers;
using UnityEngine;
using UnityEngine.Events;

namespace CrewManagement
{
    public class Journal : MonoBehaviour
    {
        [SerializeField] private List<JournalChapter> _chapters;
        [SerializeField] private Canvas _journalCanvas;
        [SerializeField] private List<GameObject> _leftBookmark;
        [SerializeField] private List<GameObject> _rightBookmark;
        public UnityEvent OnCloseJournal = new UnityEvent();

        int _currentChapter = 0;

        private void Start() 
        {
            JournalChapter.nextChapterEvent.AddListener(OnNextChapter);
            JournalChapter.prevChapterEvent.AddListener(OnPrevChapter);
        }

        public void OnPageLeft()
        {
            _chapters[_currentChapter].PageLeft();
        }
        public void OnPageRight()
        {
            _chapters[_currentChapter].PageRight();
        }
        private void OnNextChapter()
        {
            _chapters[_currentChapter].EndChapter();

            if (_currentChapter < _chapters.Count-1)
                _currentChapter++;
            else
                _currentChapter = 0;

            _chapters[_currentChapter].StartChapter();
            UpdateBookmark();
        }
        private void OnPrevChapter()
        {
            _chapters[_currentChapter].EndChapter();

            if (_currentChapter != 0)
                _currentChapter--;
            else
                _currentChapter = _chapters.Count-1;

            _chapters[_currentChapter].StartChapter(false);
            UpdateBookmark();
        }
        public void OpenJournal()
        {
            _chapters[_currentChapter].EndChapter();
            _currentChapter = 0;
            _journalCanvas.gameObject.SetActive(true);
            _chapters[_currentChapter].StartChapter();
            UpdateBookmark();
        }
        public void CloseJournal()
        {
            if (_journalCanvas.gameObject.activeSelf)
                _journalCanvas.gameObject.SetActive(false);
            OnCloseJournal.Invoke();
            LocationManager.Instance.RefreshCurrentLocation();
        }
        public void GoToChapter(int chapterNumber)
        {
            if (chapterNumber < _chapters.Count)
            {
                _chapters[_currentChapter].EndChapter();
                _currentChapter = chapterNumber;
                _chapters[_currentChapter].StartChapter();
                UpdateBookmark();
            }
        }
        private void UpdateBookmark()
        {
            for (int i = 0; i < _leftBookmark.Count; i++)
            {
                if (i >= _currentChapter)
                    _leftBookmark[i].SetActive(false);
                else
                    _leftBookmark[i].SetActive(true);
            }
            for (int j = 0; j < _rightBookmark.Count; j++)
            {
                if (j < _currentChapter)
                    _rightBookmark[j].SetActive(false);
                else
                    _rightBookmark[j].SetActive(true);
            }
        }
    }
}
