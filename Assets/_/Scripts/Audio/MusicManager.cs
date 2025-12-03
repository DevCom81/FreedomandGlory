using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class MusicManager : MonoBehaviour
{
    private static MusicManager _Instance;
    public static MusicManager Instance
    {
        get
        {
            if (_Instance == null)
            {
                _Instance = new GameObject().AddComponent<MusicManager>();
                _Instance.name = _Instance.GetType().ToString();
                DontDestroyOnLoad(_Instance.gameObject);
            }
            return _Instance;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Init()
    {
        _ = Instance;
    }

    private AudioSource musicSource;
    private AudioMixerGroup musicMixerGroup;

    private const string mixerPath = "Audio/MainMixer";
    private const string musicGroupName = "Music";

    private const string PREF_MUSIC_VOL = "music_volume";

    private float currentVolume = 1f;

    private void Awake()
    {
        LoadMixerGroup();
        CreateSource();
        LoadSavedVolume();
    }

    private void LoadMixerGroup()
    {
        AudioMixer mixer = Resources.Load<AudioMixer>(mixerPath);
        if (mixer == null) return;

        AudioMixerGroup[] groups = mixer.FindMatchingGroups(musicGroupName);
        if (groups.Length > 0)
            musicMixerGroup = groups[0];
    }

    private void CreateSource()
    {
        GameObject go = new GameObject("Music_Source");
        go.transform.SetParent(transform);

        musicSource = go.AddComponent<AudioSource>();
        musicSource.playOnAwake = false;
        musicSource.loop = true;
        musicSource.spatialBlend = 0f;
        musicSource.outputAudioMixerGroup = musicMixerGroup;
    }

    private void LoadSavedVolume()
    {
        currentVolume = PlayerPrefs.GetFloat(PREF_MUSIC_VOL, 1f);
        ApplyVolume();
    }

    private void ApplyVolume()
    {
        musicSource.volume = currentVolume;
    }

    public void PlayMusic(AudioClip clip, float volume = -1f, bool loop = true)
    {
        if (clip == null) return;

        if (musicSource.clip == clip && musicSource.isPlaying)
            return;

        musicSource.clip = clip;
        musicSource.loop = loop;

        if (volume >= 0)
            currentVolume = Mathf.Clamp01(volume);

        ApplyVolume();
        musicSource.Play();
    }

    public void StopMusic()
    {
        if (!musicSource.isPlaying)
            return;

        musicSource.Stop();
        musicSource.clip = null;
    }

    public void SetVolume(float volume)
    {
        currentVolume = Mathf.Clamp01(volume);

        PlayerPrefs.SetFloat(PREF_MUSIC_VOL, currentVolume);
        PlayerPrefs.Save();

        ApplyVolume();
    }

    public bool IsPlaying()
    {
        return musicSource.isPlaying;
    }
}
