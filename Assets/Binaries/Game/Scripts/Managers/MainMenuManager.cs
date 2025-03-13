using Attributes;
using MainMenu;
using Menu;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Splines;

namespace Managers
{
    public class MainMenuManager : Manager<MainMenuManager>
    {
        public enum ENavigation
        {
            MAIN_MENU = 0,
            CONTINUE = 1,
            NEW_GAME,
            OPTIONS,
            CREDITS,
            QUIT
        }

        #region Fields

        [Header("Systems")]
        [SerializeField] public MainMenuSystem mainMenu;
        [SerializeField] private StoryMenu storyMenu;

        [Header("LEVELS TEXT COMPONENTS")]
        [SerializeField] private SceneKey.SceneKeyTag level;

        [SerializeField] private ENavigation navigation = ENavigation.MAIN_MENU;

        [Header("Boat")]
        [SerializeField] private SplineAnimate boatAnimate;
        [SerializeField] private List<SplineContainer> splineContainers = new List<SplineContainer>();

        [Header("Timelines")]
        [SerializeField] private PlayableDirector boatToMenuAnimation;
        [SerializeField] private PlayableDirector MenuToBoatAnimation;

        private bool playAnimation = false;

        #endregion

        #region Methods

        #region Unity Life Cycle

        protected override void AwakeInitialize()
        {
            base.AwakeInitialize();
            needDontDestroyOnLoad = false;
        }

        protected override void StartInitialize()
        {
            base.StartInitialize();
            StartCoroutine(StartIntro());
        }

        private void Update()
        {
            if (playAnimation)
            {
                if (!boatAnimate.IsPlaying)
                {
                    switch (navigation)
                    {
                        case ENavigation.MAIN_MENU:
                            PlayAfterIntro();
                            break;
                        case ENavigation.NEW_GAME:
                            PlayNewGame();
                            break;
                        case ENavigation.OPTIONS:
                            ShowOptions();
                            break;
                        case ENavigation.CONTINUE:
                            PlayContinue();
                            break;
                        case ENavigation.CREDITS:
                            AfterShowCredits();
                            break;
                        case ENavigation.QUIT:
                            QuitGame();
                            break;
                        default:
                            break;
                    }
                    playAnimation = false;
                }
            }
        }

        #endregion

        #region Spline Container

        [Button("Pick Up Spline Containers")]
        public void PickUpSplineContainers()
        {
            ClearSplineContainers();
            splineContainers = FindObjectsByType<SplineContainer>(FindObjectsSortMode.None).ToList();
        }
        [Button("Clear Spline Containers")]
        public void ClearSplineContainers()
        {
            splineContainers.Clear();
        }

        #endregion

        #region Transition

        [Button("Play")]
        public void StartCameraTransition()
        {
            SwitchNavigation(ENavigation.MAIN_MENU);
        }

        public void TransitionMenuToBoatCamera()
        {
            ResetMenuToBoatTimeline();
            MenuToBoatAnimation.Play();
        }

        #endregion

        #region Navigation

        private void InitializeNavigation()
        {
            switch (navigation)
            {
                case ENavigation.MAIN_MENU:
                    boatAnimate.Duration = 15f;
                    break;
                case ENavigation.NEW_GAME:
                    boatAnimate.Duration = 10f;
                    break;
                case ENavigation.OPTIONS:
                    boatAnimate.Duration = 10f;
                    break;
                case ENavigation.CONTINUE:
                    boatAnimate.Duration = 10f;
                    break;
                case ENavigation.CREDITS:
                    boatAnimate.Duration = 25f;
                    break;
                case ENavigation.QUIT:
                    boatAnimate.Duration = 10f;
                    break;
                default:
                    break;
            }
        }

        public void SwitchNavigation(ENavigation _newNavigation)
        {
            playAnimation = true;
            navigation = _newNavigation;

            InitializeNavigation();

            SplineContainer spline = splineContainers[(int)navigation];
            boatAnimate.Container.gameObject.SetActive(false);
            spline.gameObject.SetActive(true);
            boatAnimate.Container = spline;
            boatAnimate.Restart(true);
        }

        #region End Navigation

        private void PlayAfterIntro()
        {
            Debug.Log("Play");
            boatToMenuAnimation.Play();
            mainMenu.AppearMainMenu();
        }

        public void ShowStoryMenu()
        {
            storyMenu.OpenStory();
        }

        private void PlayNewGame()
        {
            LoadType.Instance._isNewGame = true;
            LoadType.Instance._loadFromMenu = true;
            //SaveManager.Instance.ResetGame();
            SceneTransitionManager.Instance.StartScene(level);
        }

        private void PlayContinue()
        {
            LoadType.Instance._isNewGame = false;
            LoadType.Instance._loadFromMenu = true;
            SceneTransitionManager.Instance.StartScene(level);
        }

        private void ShowOptions()
        {
            Debug.Log("Show Options");
        }

        private void AfterShowCredits()
        {
            mainMenu.EnableMainMenu();
            Debug.Log("After Credits");
            ResetBoatToMenuTimeline();
            boatToMenuAnimation.Play();
        }

        private void QuitGame()
        {
            Debug.Log("Quit");
        }

        #endregion

        #endregion

        #region Reset Timeline

        private void ResetMenuToBoatTimeline()
        {
            MenuToBoatAnimation.time = 0f;
            MenuToBoatAnimation.Stop();
            MenuToBoatAnimation.Evaluate();
        }
        private void ResetBoatToMenuTimeline()
        {
            boatToMenuAnimation.time = 0f;
            boatToMenuAnimation.Stop();
            boatToMenuAnimation.Evaluate();
        }

        #endregion

        private IEnumerator StartIntro()
        {
            yield return null;

            StartCameraTransition();
        }

#endregion
    }
}
