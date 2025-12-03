using UnityEngine;
using UnityEngine.Audio;

public class SoundMixerManager : MonoBehaviour
{
    private static SoundMixerManager _instance;
    public static SoundMixerManager Instance => _instance;

    [SerializeField] private AudioMixer audioMixer;

    private const string MASTER_KEY = "vol_master";
    private const string MUSIC_KEY  = "vol_music";
    private const string SFX_KEY    = "vol_sfx";

    private void Awake()
    {
        // Singleton propre
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);

        LoadVolumes();
    }

    private void LoadVolumes()
    {
        float master = PlayerPrefs.GetFloat(MASTER_KEY, 1f);
        float music  = PlayerPrefs.GetFloat(MUSIC_KEY, 1f);
        float sfx    = PlayerPrefs.GetFloat(SFX_KEY, 1f);

        SetMasterVolume(master);
        SetMusicVolume(music);
        SetSFXVolume(sfx);
    }

    public void SetMasterVolume(float volume)
    {
        SetVolume("masterVolume", volume);
        PlayerPrefs.SetFloat(MASTER_KEY, volume);
    }

    public void SetMusicVolume(float volume)
    {
        SetVolume("musicVolume", volume);
        PlayerPrefs.SetFloat(MUSIC_KEY, volume);
    }

    public void SetSFXVolume(float volume)
    {
        SetVolume("sfxVolume", volume);
        PlayerPrefs.SetFloat(SFX_KEY, volume);
    }

    private void SetVolume(string parameterName, float volume)
    {
        if (audioMixer == null) return;
        audioMixer.SetFloat(parameterName, Mathf.Log10(volume <= 0 ? 0.001f : volume) * 40f);
    }
}
