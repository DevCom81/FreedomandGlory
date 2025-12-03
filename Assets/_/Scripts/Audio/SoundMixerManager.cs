using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SoundMixerManager : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    void Start()
    {
        float value;
        audioMixer.GetFloat("masterVolume", out value);
        masterSlider.value = Mathf.Pow(10,value/40);
        audioMixer.GetFloat("musicVolume",out value);
        musicSlider.value = Mathf.Pow(10,value/40);
        audioMixer.GetFloat("sfxVolume",out value);
        sfxSlider.value = Mathf.Pow(10,value/40);
    }

    public void SetMasterVolume(float volume)
    {
        audioMixer.SetFloat("masterVolume", Mathf.Log10(volume <= 0 ? 0.001f : volume) * 40f);
    }

    public void SetMusicVolume(float volume)
    {
        audioMixer.SetFloat("musicVolume", Mathf.Log10(volume <= 0 ? 0.001f : volume) * 40f);
    }

    public void SetSFXVolume(float volume)
    {
        audioMixer.SetFloat("sfxVolume", Mathf.Log10(volume <= 0 ? 0.001f : volume) * 40f);
    }
}