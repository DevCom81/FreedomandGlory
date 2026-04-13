using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace SaveSystem
{
    public class SettingsSaveAdapter : MonoBehaviour, ISaveable
    {
        [SerializeField] private AudioMixer audioMixer;

        public void SaveData(SaveData data)
        {
            // Music volume (linear 0-1, stored in PlayerPrefs by MusicManager)
            data.settings.musicVolume = PlayerPrefs.GetFloat("music_volume", 1f);

            // SFX volume (linear 0-1, stored in PlayerPrefs by SFXManager.Awake)
            data.settings.sfxVolume = PlayerPrefs.GetFloat("vol_sfx", 1f);

            // Master volume (dB in AudioMixer → convert back to linear)
            if (audioMixer != null && audioMixer.GetFloat("masterVolume", out float masterDb))
                data.settings.masterVolume = Mathf.Pow(10f, masterDb / 40f);
            else
                data.settings.masterVolume = 1f;

            // Graphics
            data.settings.graphicsQuality = QualitySettings.GetQualityLevel();
            data.settings.resolutionWidth = Screen.width;
            data.settings.resolutionHeight = Screen.height;
            data.settings.fullscreen = Screen.fullScreen;

            // Language
            var locale = LocalizationSettings.SelectedLocale;
            data.settings.languageCode = locale != null ? locale.Identifier.Code : "fr";
        }

        public void LoadData(SaveData data)
        {
            // Music volume
            MusicManager.Instance.SetVolume(data.settings.musicVolume);

            // SFX volume (UpdateSFXVolume doesn't write PlayerPrefs, so we do it manually)
            SFXManager.Instance.UpdateSFXVolume(data.settings.sfxVolume);
            PlayerPrefs.SetFloat("vol_sfx", data.settings.sfxVolume);

            // Master volume (linear → dB)
            if (audioMixer != null)
            {
                float masterDb = Mathf.Log10(Mathf.Max(data.settings.masterVolume, 0.001f)) * 40f;
                audioMixer.SetFloat("masterVolume", masterDb);
            }

            // Graphics
            QualitySettings.SetQualityLevel(data.settings.graphicsQuality, true);
            Screen.SetResolution(data.settings.resolutionWidth, data.settings.resolutionHeight, data.settings.fullscreen);

            // Language
            if (!string.IsNullOrEmpty(data.settings.languageCode))
            {
                List<Locale> locales = LocalizationSettings.AvailableLocales.Locales;
                Locale match = locales.FirstOrDefault(l => l.Identifier.Code == data.settings.languageCode);
                if (match != null)
                    LocalizationSettings.SelectedLocale = match;
            }

            PlayerPrefs.Save();
        }
    }
}
