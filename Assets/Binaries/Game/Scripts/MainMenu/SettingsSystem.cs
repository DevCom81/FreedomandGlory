using Assets.SimpleLocalization.Scripts;
using Managers;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.Playables;

namespace MainMenu
{
    public class SettingsSystem : MonoBehaviour
    {
        #region Fields

        [Header("Camera Animation")]
        [SerializeField] private PlayableDirector arriveBoat;
        [SerializeField] private PlayableDirector leaveBoat;

        [Header("Dropdown Language")]
        [SerializeField] private LocalizedDropdown language;

        #endregion

        #region Methods

        #region Unity Life Cycle

        void Start()
        {
            language.GetComponent<TMP_Dropdown>().onValueChanged.AddListener(SwitchLanguage);
        }

        #endregion

        #region Switch

        public void SwitchLanguage(Int32 _index)
        {
            string _language = language.LocalizationKeys[_index].Split('.')[1]; // Get the language from the key list
            InternationalizationManager.Instance.SwitchLanguage(_language);
        }

        #endregion

        #region Boat State

        public void OnBoatArrived()
        {
            ResetTimeLine(arriveBoat);
            arriveBoat.Play();
        }

        public void OnBoatLeft()
        {
            ResetTimeLine(leaveBoat);
            leaveBoat.Play();
            MainMenuManager.Instance.SwitchNavigation(MainMenuManager.ENavigation.OPTIONS_TO_MENU);
        }

        #endregion

        #region Camera Animation

        private void ResetTimeLine(PlayableDirector _animation)
        {
            _animation.time = 0f;
            _animation.Stop();
            _animation.Evaluate();
        }

        #endregion

        #endregion
    }
}
