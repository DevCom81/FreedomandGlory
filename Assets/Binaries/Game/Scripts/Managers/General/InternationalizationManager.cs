using Assets.SimpleLocalization.Scripts;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Managers
{
    [Serializable]
    public enum ELanguage
    {
        ENGLISH = 0, FRENCH = 1,
    }
    public class InternationalizationManager : Manager<InternationalizationManager>
    {

        [SerializeField] private bool isSavedLanguage = false;
        [SerializeField] private ELanguage language;
        [SerializeField] private SerializableDictionary<ELanguage, string> keyLanguages = new SerializableDictionary<ELanguage, string>();

        protected override void AwakeInitialize()
        {
            base.AwakeInitialize();

            LocalizationManager.Read();

            if (!isSavedLanguage) ActiveSystemLanguage();
        }


        private void ActiveSystemLanguage()
        {
            string language;
            switch (Application.systemLanguage)
            {
                case SystemLanguage.English:
                    if (keyLanguages.TryGetValue(ELanguage.ENGLISH, out language))
                        LocalizationManager.Language = language;
                    break;

                case SystemLanguage.French:
                    if (keyLanguages.TryGetValue(ELanguage.FRENCH, out language))
                        LocalizationManager.Language = language;
                    break;

                default:
                    if (keyLanguages.TryGetValue(ELanguage.ENGLISH, out language))
                        LocalizationManager.Language = language;
                    break;
            }
        }

        public void SwitchLanguage(ELanguage _eLanguage)
        {
            string language;
            if (keyLanguages.TryGetValue(_eLanguage, out language))
                LocalizationManager.Language = language;
        }

        public void SwitchLanguage(string _language)
        {
            //Debug.Log("Language : " + _language);

                LocalizationManager.Language = _language;
            
        }
    }
}
