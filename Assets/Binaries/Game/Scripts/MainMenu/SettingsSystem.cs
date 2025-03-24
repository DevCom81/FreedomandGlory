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
        [SerializeField] private PlayableDirector arriveBoat;
        [SerializeField] private PlayableDirector leaveBoat;

        [SerializeField] private LocalizedDropdown language;
        // Start is called before the first frame update
        void Start()
        {
            language.GetComponent<TMP_Dropdown>().onValueChanged.AddListener(SwitchLanguage);
        }

        // Update is called once per frame
        void Update()
        {
        
        }


        public void SwitchLanguage(Int32 _index)
        {
            string _language = language.LocalizationKeys[_index].Split('.')[1]; // Get the language from the key list
            InternationalizationManager.Instance.SwitchLanguage(_language);
        }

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


        private void ResetTimeLine(PlayableDirector _animation)
        {
            _animation.time = 0f;
            _animation.Stop();
            _animation.Evaluate();
        }
    }
}
