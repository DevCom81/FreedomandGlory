using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Events;
using Managers;

namespace Menu
{
    public class InGameMenuSystem : MonoBehaviour
    {
        [Header("CANVAS COMPONENTS")]
        [SerializeField] private Canvas _inGameMenuCanvas;

        [Header("BUTTON COMPONENTS")]
        [SerializeField] private Button _saveButton;
        [SerializeField] private Button _loadButton;
        [SerializeField] private Button _returnToMainMenuButton;

        [Header("LOAD CONFIRMATION COMPONENTS")]
        [SerializeField] private GameObject _loadConfirmationPanel;
        [SerializeField] private Button _confirmLoadButton;
        [SerializeField] private Button _cancelLoadButton;

        // Allows locations to refresh buttons on save
        public UnityEvent CloseMenu = new  UnityEvent();

        private void Start()
        {
            if (_inGameMenuCanvas != null)
            {
                _inGameMenuCanvas.gameObject.SetActive(false);
            }

            if (_saveButton != null)
            {
                //_saveButton.onClick.AddListener(SaveGame);
            }

            if (_loadButton != null)
            {
                _loadButton.onClick.AddListener(ShowLoadConfirmationPanel);
            }

            if (_returnToMainMenuButton != null)
            {
                _returnToMainMenuButton.onClick.AddListener(ReturnToMainMenu);
            }

            if (_loadConfirmationPanel != null)
            {
                _loadConfirmationPanel.SetActive(false);
            }

            if (_confirmLoadButton != null)
            {
                //_confirmLoadButton.onClick.AddListener(LoadGame);
            }

            if (_cancelLoadButton != null)
            {
                _cancelLoadButton.onClick.AddListener(HideLoadConfirmationPanel);
            }
        }

        public void OpenInGameMenu()
        {
            if (_inGameMenuCanvas != null)
            {
                _inGameMenuCanvas.gameObject.SetActive(true);
            }
        }

        public void CloseInGameMenu()
        {
            if (_inGameMenuCanvas != null && _inGameMenuCanvas.gameObject.activeSelf)
            {
                _inGameMenuCanvas.gameObject.SetActive(false);
            }
        }

        public void SaveGame()
        {
            // TODO : Enable the Crypt
            SaveManager.Instance.SaveGame();
            Debug.Log("Game saved!");
        }

        /*private void LoadGame()
        {
            SaveManager.Instance.LoadGame();
            Debug.Log("Game loaded!");
            HideLoadConfirmationPanel();
        }*/

        private void ReturnToMainMenu()
        {
            SceneManager.LoadScene("Menu");
        }

        private void ShowLoadConfirmationPanel()
        {
            if (_loadConfirmationPanel != null)
            {
                _loadConfirmationPanel.SetActive(true);
            }
        }

        private void HideLoadConfirmationPanel()
        {
            if (_loadConfirmationPanel != null)
            {
                _loadConfirmationPanel.SetActive(false);
            }
        }
    }
}