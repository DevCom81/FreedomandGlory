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

        public void Open()
        {
            gameObject.SetActive(true);
            StartCoroutine(OpenStoryAnimation());
            foreach(SO_ProfileData profil in ProfileManager.Instance.profiles)
            {
                ProfileSelectionItem newProfilSelectionItem = Instantiate(profileSelectionItemPrefab, content).GetComponentInChildren<ProfileSelectionItem>();
                newProfilSelectionItem.SetupProfilInfo(profil);
                newProfilSelectionItem.newProfileButton.onClick.AddListener(() => {OnNewProfil(profil);});
                newProfilSelectionItem.selectProfileButton.onClick.AddListener(() => {OnSelectProfil(profil);});
            }
        }
        public void OnNewProfil(SO_ProfileData profile)
        {
            Close();
            ProfileManager.Instance.CreateNewProfile(profile);
            MainMenuManager.Instance.TransitionMenuToBoatCamera();
            MainMenuManager.Instance.SwitchNavigation(MainMenuManager.ENavigation.NEW_GAME);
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
