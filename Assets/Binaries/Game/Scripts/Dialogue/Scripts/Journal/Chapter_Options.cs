using System.Collections;
using System.Collections.Generic;
using Managers;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

namespace CrewManagement
{
    public class Chapter_Options : JournalChapter
    {
        #region Champs
        [Header("Audio")]
        [SerializeField] private AudioMixer masterMixer;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider sfxSlider;
        [SerializeField] private Slider masterSlider;
        [Header("UI")]
        [SerializeField] private Canvas optionsCanvas;

        #endregion
        public override void EndChapter()
        {
            optionsCanvas.gameObject.SetActive(false);
        }

        public override void StartChapter(bool _readFromStart = true)
        {
            optionsCanvas.gameObject.SetActive(true);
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
            float volumeMusic = musicSlider.value;
            masterMixer.SetFloat("music", Mathf.Log10(volumeMusic) * 20);
            PlayerPrefs.SetFloat("musicVolume", volumeMusic);
        }
        public void SetSFXVolume()
        {
            float volumeSFX = sfxSlider.value;
            masterMixer.SetFloat("sfx", Mathf.Log10(volumeSFX) * 20);
            PlayerPrefs.SetFloat("sfxVolume", volumeSFX);
        }

        public void SetMasterVolume()
        {
            float volumeMaster = masterSlider.value;
            masterMixer.SetFloat("master", Mathf.Log10(volumeMaster) * 20);
            PlayerPrefs.SetFloat("masterVolume", volumeMaster);
        }
        private void LoadVolume()
        {
            musicSlider.value = PlayerPrefs.GetFloat("musicVolume");
            sfxSlider.value = PlayerPrefs.GetFloat("sfxVolume");
            masterSlider.value = PlayerPrefs.GetFloat("masterVolume");
            SetMusicVolume();
            SetSFXVolume();
            SetMasterVolume();
        }
    }
}
