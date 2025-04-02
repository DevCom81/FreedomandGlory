using Attributes;
using Dialogue;
using Managers;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UI;
using UnityEngine;

namespace MainMenu
{
    public class MainMenuSystem : MonoBehaviour
    {
        #region Fields

        [Header("Island Buttons")]
        [SerializeField] private SO_Dialogue dialogueSO;
        [SerializeField] private float timerPerIslands = 0.3f;
        [SerializeField] private float timerIslandAppear = 2f;
        public List<IslandButton> islandButtons = new List<IslandButton>();

        [Header("Links")]
        [SerializeField] private SerializableDictionary<string, string> links = new SerializableDictionary<string, string>(); // Create Buttons with it

        #endregion

        #region Methods

        #region Island Buttons

        [Button("Pick up Island Buttons")]
        public void PickUpIslandButtons()
        {
            ClearIslandButtons();
            islandButtons = GetComponentsInChildren<IslandButton>().ToList();
        }

        [Button("Clear Island Buttons")]
        public void ClearIslandButtons()
        {
            islandButtons.Clear();
        }

        #endregion

        #region Main Menu Display


        public void AppearMainMenu()
        {
            StartCoroutine(AppearIslandButtonsAnimation());
        }

        private IEnumerator AppearIslandButtonsAnimation()
        {
            foreach (var button in islandButtons)
            {
                button.AppearButton(timerIslandAppear);

                yield return new WaitForSeconds(timerPerIslands);
            }

            EnableMainMenu();
        }

        public void EnableMainMenu()
        {
            foreach (var button in islandButtons)
            {
                button.EnableClick();
            }
        }

        public void DisableMainMenu()
        {
            foreach (var button in islandButtons)
            {
                button.DisableClick();
            }
        }

        #endregion

        #region Actions

        public void LinkCameraToBoat()
        {
            DisableMainMenu();
            MainMenuManager.Instance.TransitionMenuToBoatCamera();
        }

        public void ShowStorySelection()
        {
            MainMenuManager.Instance.ShowStoryMenu();
        }
        public void Play()
        {
            Debug.Log("Show Play");
            LinkCameraToBoat();
            MainMenuManager.Instance.SwitchNavigation(MainMenuManager.ENavigation.NEW_GAME);
        }


        /*public void Continue()
        {
            Debug.Log("Show Continue");
            LinkCameraToBoat();
            MainMenuManager.Instance.SwitchNavigation(MainMenuManager.ENavigation.CONTINUE);
        }

        public void RestartStory()
        {
            Debug.Log("Show Restart");
            LinkCameraToBoat();
            MainMenuManager.Instance.SwitchNavigation(MainMenuManager.ENavigation.NEW_GAME);
        }*/

        public void Options()
        {
            Debug.Log("Show Options");
            LinkCameraToBoat();
            MainMenuManager.Instance.SwitchNavigation(MainMenuManager.ENavigation.OPTIONS);
        }

        public void Credits()
        {
            Debug.Log("Show Credits");
            LinkCameraToBoat();
            MainMenuManager.Instance.SwitchNavigation(MainMenuManager.ENavigation.CREDITS);
        }
            
        public void QuitGame()
        {
            LinkCameraToBoat();
            MainMenuManager.Instance.SwitchNavigation(MainMenuManager.ENavigation.QUIT);
            StartCoroutine(QuitAnimation());
        }

        public void ViewUrl()
        {
            string url = "https://pillow-interactive.fr/";
            Application.OpenURL(url);
        }

        public void ViewPatreon()
        {
            string url = "https://www.patreon.com/PillowInteractive";
            Application.OpenURL(url);
        }
        #endregion

        #region Animation

        private IEnumerator QuitAnimation()
        {
            yield return new WaitForSeconds(2f);
            SceneTransitionManager.Instance.ApplyFadeIn();
            yield return new WaitForSeconds(2f);
            Application.Quit();
        }

        #endregion

        #endregion
    }
}
