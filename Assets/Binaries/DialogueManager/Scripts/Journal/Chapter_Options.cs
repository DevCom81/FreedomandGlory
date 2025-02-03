using System.Collections;
using System.Collections.Generic;
using Managers;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

namespace CrewManagement
{
    public class Chapter_Options : Chapter
    {
        #region Champs
        [Header("Audio")]
        [SerializeField] private AudioMixer _masterMixer;
        [SerializeField] private Slider _musicSlider;
        [SerializeField] private Slider _sfxSlider;
        [SerializeField] private Slider _masterSlider;
        [Header("UI")]
        [SerializeField] private Canvas _optionsCanvas;

        #endregion
        public override void EndChapter()
        {
            _optionsCanvas.gameObject.SetActive(false);
        }

        public override void StartChapter(bool readFromStart = true)
        {
            _optionsCanvas.gameObject.SetActive(true);
            if (PlayerPrefs.HasKey("musicVolume"))
            {
                LoadVolume();
            }
            else
            {
                SetMusicVolume();
                SetSFXVolume();
                SetMasterVolume();
            }
        }

        public void SetMusicVolume()
        {
            float volumeMusic = _musicSlider.value;
            _masterMixer.SetFloat("music", Mathf.Log10(volumeMusic) * 20);
            PlayerPrefs.SetFloat("musicVolume", volumeMusic);
        }
        public void SetSFXVolume()
        {
            float volumeSFX = _sfxSlider.value;
            _masterMixer.SetFloat("sfx", Mathf.Log10(volumeSFX) * 20);
            PlayerPrefs.SetFloat("sfxVolume", volumeSFX);
        }

        public void SetMasterVolume()
        {
            float volumeMaster = _masterSlider.value;
            _masterMixer.SetFloat("master", Mathf.Log10(volumeMaster) * 20);
            PlayerPrefs.SetFloat("masterVolume", volumeMaster);
        }
        private void LoadVolume()
        {
            _musicSlider.value = PlayerPrefs.GetFloat("musicVolume");
            _sfxSlider.value = PlayerPrefs.GetFloat("sfxVolume");
            _masterSlider.value = PlayerPrefs.GetFloat("masterVolume");
            SetMusicVolume();
            SetSFXVolume();
            SetMasterVolume();
        }
    }
}
