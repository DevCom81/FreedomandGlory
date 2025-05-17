using System.Collections;
using System.Collections.Generic;
using Managers;
using UnityEngine;

namespace MainMenu
{
    public class ProfileSelection : MonoBehaviour
    {
        [SerializeField] GameObject profileSelectionItemPrefab;
        [SerializeField] Transform content;
        [SerializeField] private float fadeDuration = 1f;
        private List<GameObject> profilItems = new List<GameObject>();

        public void Open()
        {
            gameObject.SetActive(true);
            StartCoroutine(OpenStoryAnimation());

            foreach (var item in profilItems)
            {
                Destroy(item);
            }
            profilItems.Clear();

            foreach(SO_ProfileData profile in ProfileManager.Instance.profiles)
            {
                ProfileSelectionItem newProfilSelectionItem = Instantiate(profileSelectionItemPrefab, content).GetComponentInChildren<ProfileSelectionItem>();
                profilItems.Add(newProfilSelectionItem.gameObject);
                newProfilSelectionItem.SetupProfilInfo(profile);
                newProfilSelectionItem.newProfileButton.onClick.AddListener(() => {OnNewProfil(profile);});
                newProfilSelectionItem.selectProfileButton.onClick.AddListener(() => {OnSelectProfil(profile);});
                newProfilSelectionItem.deleteProfileButton.onClick.AddListener(() => {newProfilSelectionItem.DeleteProfile(profile);});
            }
        }
        public void OnNewProfil(SO_ProfileData profile)
        {
            Close();
            ProfileManager.Instance.CreateNewProfile(profile);
            if (GameManager.Instance.DEBUG_MODE)
            {
                MainMenuManager.Instance.ShowStoryMenu();
            }
            else
            {
                MainMenuManager.Instance.SwitchNavigation(MainMenuManager.ENavigation.NEW_GAME);
                MainMenuManager.Instance.TransitionMenuToBoatCamera();
            }
        }
        public void OnSelectProfil(SO_ProfileData profile)
        {
            Close();
            ProfileManager.Instance.SelectProfile(profile);
            MainMenuManager.Instance.ShowStoryMenu();
        }

        private void Close()
        {
            StartCoroutine(CloseStoryAnimation());
        }

        private IEnumerator OpenStoryAnimation()
        {
            CanvasGroup canvasGroup = GetComponent<CanvasGroup>();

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
            CanvasGroup canvasGroup = GetComponent<CanvasGroup>();
            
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
