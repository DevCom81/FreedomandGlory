using Attributes;
using Boat;
using CrewManagement;
using Dialogue;
using MainMenu;
using Menu;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.Splines;

namespace Managers
{
    public class MainMenuManager : Manager<MainMenuManager>
    {
        public enum ENavigation
        {
            MAIN_MENU = 0,
            RETURN_TO_MENU = 1,
            CONTINUE,
            NEW_GAME,
            OPTIONS,
            OPTIONS_TO_MENU,
            CREDITS,
            QUIT
        }

        

        #region Fields

        [Header("Systems")]
        [SerializeField] public MainMenuSystem mainMenu;
        [SerializeField] private StoryMenu storyMenu;
        [SerializeField] private SO_Dialogue dialogue;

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

        [Header("Settings System")]
        [SerializeField] private SettingsSystem settings;

        [Header("Scriptable Objects")]
        [SerializeField] private SO_Dialogue SO_Dialogue;
        [SerializeField] private BoatStats SO_BoatStats;
        [SerializeField] private Crew SO_Crew;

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
                        case ENavigation.RETURN_TO_MENU:
                            if (GameManager.Instance.eProvenance == EMainMenuProvenance.BACK_TO_MENU)
                                PlayAfterIntro();
                            else
                                ShowStoryMenu();
                            break;
                        case ENavigation.CONTINUE:
                            PlayContinue();
                            break;
                        case ENavigation.NEW_GAME:
                            PlayNewGame();
                            break;
                        case ENavigation.OPTIONS:
                            ShowOptions();
                            break;
                        case ENavigation.OPTIONS_TO_MENU:
                            MenuFromOptions();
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
            if (GameManager.Instance.eProvenance != EMainMenuProvenance.GAME_LAUNCH)
            {
                SwitchNavigation(ENavigation.RETURN_TO_MENU);
            }
            else
            {
                SwitchNavigation(ENavigation.MAIN_MENU);
            }
        }

        public void TransitionMenuToBoatCamera()
        {
            ResetMenuToBoatTimeline();
            MenuToBoatAnimation.Play();
        }

        public void TransitionBoatToMenuCamera()
        {
            ResetBoatToMenuTimeline();
            boatToMenuAnimation.Play();
        }

        #endregion

        public void GoToFightScene()
        {
            SceneManager.LoadScene("FightScene");
        }

        #region Navigation

        private void InitializeNavigation()
        {
            switch (navigation)
            {
                case ENavigation.MAIN_MENU:
                    boatAnimate.Duration = 15f;
                    break;
                case ENavigation.RETURN_TO_MENU:
                    boatAnimate.ObjectUpAxis = SplineComponent.AlignAxis.ZAxis;
                    boatAnimate.Duration = 5f;
                    break;
                case ENavigation.CONTINUE:
                    boatAnimate.ObjectUpAxis = SplineComponent.AlignAxis.NegativeZAxis;
                    mainMenu.DisableMainMenu();
                    boatAnimate.Duration = 10f;
                    break;
                case ENavigation.NEW_GAME:
                    boatAnimate.ObjectUpAxis = SplineComponent.AlignAxis.NegativeZAxis;
                    mainMenu.DisableMainMenu();
                    boatAnimate.Duration = 10f;
                    break;
                case ENavigation.OPTIONS:
                    mainMenu.DisableMainMenu();
                    boatAnimate.ObjectUpAxis = SplineComponent.AlignAxis.ZAxis;
                    boatAnimate.Duration = 5f;
                    break;
                case ENavigation.OPTIONS_TO_MENU:
                    mainMenu.DisableMainMenu();
                    boatAnimate.ObjectUpAxis = SplineComponent.AlignAxis.NegativeZAxis;
                    boatAnimate.Duration = 5f;
                    break;
                case ENavigation.CREDITS:
                    boatAnimate.ObjectUpAxis = SplineComponent.AlignAxis.NegativeZAxis;
                    mainMenu.DisableMainMenu();
                    boatAnimate.Duration = 45f;
                    break;
                case ENavigation.QUIT:
                    boatAnimate.ObjectUpAxis = SplineComponent.AlignAxis.ZAxis;
                    mainMenu.DisableMainMenu();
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

            boatAnimate.Container.gameObject.SetActive(false);
            boatAnimate.Container = splineContainers[(int)navigation];
            boatAnimate.Container.gameObject.SetActive(true);

            InitializeNavigation();

            boatAnimate.Restart(true);
        }

        #region End Navigation

        public void PlayAfterIntro()
        {
            boatToMenuAnimation.Play();
            mainMenu.AppearMainMenu();
        }
        public void ShowStoryMenu()
        {
            storyMenu.OpenStory();
        }


        public void PlayNewGame()
        {
            SaveManager.Instance.LoadNewGame();
            // Initialize Dialogue SO and Manager
            dialogue.SetCurrent();
            dialogue.data.returnToText = true;
            dialogue.CurrentChapter.state = EDialogueChapterState.CURRENT;
            dialogue.GetChapterState(ProfileManager.Instance.CurrentProfile);
            DialogueManager.Instance.Parse(dialogue.CurrentChapter);
            DialogueManager.Instance.Initialize();

            SceneTransitionManager.Instance.StartScene(level);  
        }

        public void PlayContinue()
        {
            if (dialogue.CurrentChapter.state != EDialogueChapterState.CURRENT)
            {
                PlayStartChapter();
            }
            else
            {
                SaveManager.Instance.LoadGame();
            }
            SceneTransitionManager.Instance.StartScene(level);
        }

        public void PlayStartChapter()
        {
            // si 1er chapitre load 'aventure'StartSave, sinon load 'currentAdventure'Save
            dialogue.data.returnToText = true;
            dialogue.CurrentChapter.state = EDialogueChapterState.CURRENT;
            dialogue.GetChapterState(ProfileManager.Instance.CurrentProfile);
            DialogueManager.Instance.Parse(dialogue.CurrentChapter);
            DialogueManager.Instance.Initialize();
        }

        private void ShowOptions()
        {
            settings.OnBoatArrived();
        }

        private void AfterShowCredits()
        {
            mainMenu.EnableMainMenu();
            TransitionBoatToMenuCamera();
        }

        private void MenuFromOptions()
        {
            TransitionBoatToMenuCamera();
            mainMenu.EnableMainMenu();
        }

        private void QuitGame()
        {
            //Debug.Log("Quit");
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
