using Dialogue;
using MainMenu;
using Managers;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MainMenu
{
    public class StoryMenu : MonoBehaviour
    {
        [SerializeField] private SO_Dialogue dialogue;
        [SerializeField] private GameObject adventureSelectItemPrefab;
        [SerializeField] private Transform adventureListContent;
        [SerializeField] private List<AdventureSelectionItem> adventureSelectItems = new List<AdventureSelectionItem>();
        [SerializeField] private AdventureSelectionItem currentAdventureItem;
        [SerializeField] private ChapterInfoUI chapterInfo;
        [SerializeField] private float fadeDuration = 1f;

        private CanvasGroup canvasGroup;
        private int currentAdventurItemIdx;

        #region Methods
        #region Unity Life Cycle
        private void Awake()
        {
            canvasGroup = GetComponent<CanvasGroup>();

            adventureSelectItems.Clear();
            foreach (Adventure a in dialogue.adventures)
            {
                AdventureSelectionItem newAdventureSelectItem = Instantiate(adventureSelectItemPrefab, adventureListContent).GetComponent<AdventureSelectionItem>();
                newAdventureSelectItem.adventure = a;
                newAdventureSelectItem.chapterInfoUI = chapterInfo;
                newAdventureSelectItem.SetChapterItems();
                newAdventureSelectItem.gameObject.SetActive(false);
                adventureSelectItems.Add(newAdventureSelectItem);
            } 
            SetCurrentAdventure(0);
            canvasGroup.alpha = 0f;
        }

        private void Start()
        {
            //chapterInfo.SetCurrentChapter(currentAdventureItem.GetCurrentChapSelectItem());
            gameObject.SetActive(false);
        }

        private void OnValidate()
        {
            adventureSelectItems = GetComponentsInChildren<AdventureSelectionItem>().ToList();
        }
        #endregion

        public void OpenStory()
        {
            gameObject.SetActive(true);
            foreach (AdventureSelectionItem a in adventureSelectItems)
            {
                foreach(ChapterSelectionItem c in a.chapterItems)
                {
                    c.UpdateStateImage();
                }
            }
            StartCoroutine(OpenStoryAnimation());

        }
        public void Close()
        {
            StartCoroutine(CloseStoryAnimation());

        }

        #region Button Interaction
        public void StoryChoosenAndStarted()
        {
            Close();
            // Set Profile data
            ProfileManager.Instance.CurrentProfile.data.currentAdventureId = currentAdventureItem.adventure.adventureId;
            ProfileManager.Instance.CurrentProfile.data.currentChapterId = chapterInfo.currentChapter.chapterData.chapterId;
            // Initialize Dialogue SO and Manager
            dialogue.SetCurrent();
            DialogueManager.Instance.Parse(dialogue.CurrentChapter);
            DialogueManager.Instance.Initialize();
            // Start menu's boat navigation
            MainMenuManager.Instance.TransitionMenuToBoatCamera();
            MainMenuManager.Instance.SwitchNavigation(MainMenuManager.ENavigation.CONTINUE);
        }

        public void OnContinueButton()
        {
            Close();
            // Set Profile data
            ProfileManager.Instance.CurrentProfile.data.currentAdventureId = currentAdventureItem.adventure.adventureId;
            ProfileManager.Instance.CurrentProfile.data.currentChapterId = chapterInfo.currentChapter.chapterData.chapterId;
            // Initialize Dialogue SO and Manager
            dialogue.SetCurrent();
            DialogueManager.Instance.Parse(dialogue.CurrentChapter);
            DialogueManager.Instance.Initialize();
            // Set Chapter state 
            dialogue.CurrentChapter.state = EDialogueChapterState.CURRENT;
            dialogue.GetChapterState(ProfileManager.Instance.CurrentProfile);
            // Start menu's boat navigation
            MainMenuManager.Instance.TransitionMenuToBoatCamera();
            MainMenuManager.Instance.SwitchNavigation(MainMenuManager.ENavigation.CONTINUE);
        }
        public void NextAdventure()
        {
            if (currentAdventurItemIdx == adventureSelectItems.Count-1)
            {
                currentAdventurItemIdx = 0;
            }
            else
            {
                currentAdventurItemIdx++;
            }
            SetCurrentAdventure(currentAdventurItemIdx);
        }
        public void PrevAdventure()
        {
            if (currentAdventurItemIdx == 0)
            {
                currentAdventurItemIdx = adventureSelectItems.Count-1;
            }
            else
            {
                currentAdventurItemIdx--;
            }
            SetCurrentAdventure(currentAdventurItemIdx);
        }
        #endregion
        #region Coroutines
        private IEnumerator OpenStoryAnimation()
        {
            float t = 0f;

            while (t < fadeDuration)
            {
                t += Time.deltaTime;
                canvasGroup.alpha = Mathf.Lerp(0f, 1f, t / fadeDuration);
                yield return null;
            }

            canvasGroup.alpha = 1f;
        }

        private IEnumerator CloseStoryAnimation()
        {
            float t = 0f;

            while (t < fadeDuration)
            {
                t += Time.deltaTime;
                canvasGroup.alpha = Mathf.Lerp(1f, 0f, t / fadeDuration);
                yield return null;
            }

            canvasGroup.alpha = 0f;
            canvasGroup.gameObject.SetActive(false);
        }
        #endregion
        public void SetCurrentAdventure(int idx)
        {
            if (adventureSelectItems.Count == 0)
            {
                Debug.LogError("No adventure items in storyMenu");
            }
            else if (idx > adventureSelectItems.Count-1)
            {
                idx = 0;
            }
            currentAdventureItem?.gameObject.SetActive(false);

            currentAdventurItemIdx = idx;
            currentAdventureItem = adventureSelectItems[idx]; 

            currentAdventureItem.gameObject.SetActive(true);
            chapterInfo.SetCurrentAdventure(currentAdventureItem);
        }
        #endregion
    }
}
