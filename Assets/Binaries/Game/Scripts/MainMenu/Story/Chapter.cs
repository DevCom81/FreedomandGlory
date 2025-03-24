using Attributes;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MainMenu
{
    public class Chapter : MonoBehaviour
    {
        #region Fields

        [Header("Settings")]
        [SerializeField, Range(1, 10)] private int number = 1;
        [SerializeField] private string defaultTitle = "Chapitre";
        [SerializeField] private string titleName;
        [SerializeField] private bool isUnlocked = false;
        [SerializeField] private bool isAlreadyStart = false;
        [SerializeField] private string description;

        [Header("Components")]
        [SerializeField] private Image chapterImage;
        [SerializeField] private Image lockImage;
        [SerializeField] private TextMeshProUGUI titleChapter;
        private Button clickableButton;
        public ChapterInfo chapterInfo;

        #endregion

        #region Properties

        public string ChapterNumber { get { return $"Chapitre {number}"; } }
        public string TitleName { get { return titleName; } }
        public string Description { get { return description; } }

        public bool IsUnlocked { get { return isUnlocked; } }
        public bool IsAlreadyStart { get { return isAlreadyStart; } }

        #endregion

        #region Methdods

        #region Unity Life Cycle

        void Start()
        {
            clickableButton = GetComponent<Button>();
            clickableButton.onClick.AddListener(() => chapterInfo.SetCurrentChapter(this));
            titleChapter.text = ChapterNumber;
            lockImage.gameObject.SetActive(!isUnlocked);
        }

        private void OnValidate()
        {

            titleChapter.text = ChapterNumber;
            lockImage.gameObject.SetActive(!isUnlocked);
        }

        #endregion

        #region Settings

        [Button("Reset Name")]
        public void ResetName()
        {
            titleName = defaultTitle;
        }

        public void Unlock()
        {
            isUnlocked = true;
            lockImage.gameObject.SetActive(false);
        }

        #endregion

        #endregion
    }
}
