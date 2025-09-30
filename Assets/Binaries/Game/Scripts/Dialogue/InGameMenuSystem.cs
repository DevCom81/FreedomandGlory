using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Events;
using Managers;
using Dialogue;

namespace Menu
{
    public class InGameMenuSystem : MonoBehaviour
    {
        [SerializeField] private SO_Dialogue dialogue;
        [Header("CANVAS COMPONENTS")]
        [SerializeField] private Canvas inGameMenuCanvas;

        [Header("BUTTON COMPONENTS")]
        [SerializeField] private Button optionsButton;
        [SerializeField] private Button returnToMainMenuButton;
        [SerializeField] private Button returnToChapterSelectionButton;

        // Allows locations to refresh buttons on save
        public UnityEvent CloseMenu = new  UnityEvent();

        private void Start()
        {
            if (inGameMenuCanvas != null)
            {
                inGameMenuCanvas.gameObject.SetActive(false);
            }

            if (optionsButton != null)
            {
                //_saveButton.onClick.AddListener(SaveGame);
            }

            if (returnToMainMenuButton != null)
            {
                returnToMainMenuButton.onClick.AddListener(ReturnToMainMenu);
            }

            if (returnToChapterSelectionButton != null)
            {
                returnToChapterSelectionButton.onClick.AddListener(ReturnToChapterSelection);
            }
        }

        public void OpenInGameMenu()
        {
            if (inGameMenuCanvas != null)
            {
                inGameMenuCanvas.gameObject.SetActive(true);
            }
        }

        public void CloseInGameMenu()
        {
            if (inGameMenuCanvas != null && inGameMenuCanvas.gameObject.activeSelf)
            {
                inGameMenuCanvas.gameObject.SetActive(false);
            }
        }

        private void ReturnToMainMenu()
        {
            SaveManager.Instance.SaveGame();
            SaveManager.Instance.SaveProfiles();
            GameManager.Instance.eProvenance = EMainMenuProvenance.BACK_TO_MENU;
            SceneTransitionManager.Instance.StartScene(SceneKey.SceneKeyTag.MAIN_MENU);
        }
        private void ReturnToChapterSelection()
        {
            SaveManager.Instance.SaveGame();
            SaveManager.Instance.SaveProfiles();
            GameManager.Instance.eProvenance = EMainMenuProvenance.BACK_TO_CHAPTER_SELECTION;
            SceneTransitionManager.Instance.StartScene(SceneKey.SceneKeyTag.MAIN_MENU);
        }
    }
}