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
        [SerializeField] private List<Story> stories = new List<Story>();

        [SerializeField] private Story currentStory;

        [SerializeField] private ChapterInfo chapterInfo;

        [SerializeField] private float fadeDuration = 1f;

        private CanvasGroup canvasGroup;

        private void Awake()
        {
            canvasGroup = GetComponent<CanvasGroup>();
            foreach (Story story in stories)
            {
                story.chapterInfo = chapterInfo;
            }
            currentStory = stories[0];

            canvasGroup.alpha = 0f;
        }

        private void Start()
        {
            chapterInfo.SetCurrentChapter(currentStory.CurrentClickedChapter);
            gameObject.SetActive(false);
        }

        private void OnValidate()
        {
            stories = GetComponentsInChildren<Story>().ToList();
        }

        public void OpenStory()
        {
            Debug.Log("OpenStorySelect");
            gameObject.SetActive(true);
            StartCoroutine(OpenStoryAnimation());

        }

        public void Close()
        {
            StartCoroutine(CloseStoryAnimation());

        }

        public void StoryChoosenAndStarted()
        {
            Close();
            MainMenuManager.Instance.mainMenu.Play();
        }

        public void StoryChoosenAndContinue()
        {
            Close();
            MainMenuManager.Instance.mainMenu.Play();
        }

        public void StoryChoosenAndRestart()
        {
            Close();
            MainMenuManager.Instance.mainMenu.Play();
        }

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
    }
}
