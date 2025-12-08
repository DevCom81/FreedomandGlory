using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class SFXManager : MonoBehaviour
{
    private static SFXManager _Instance;
    public static SFXManager Instance
    {
        get
        {
            if (!_Instance)
            {
                _Instance = new GameObject().AddComponent<SFXManager>();
                _Instance.name = nameof(SFXManager);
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

    private const int poolSize = 16;
    private List<AudioSource> audioSources;
    private AudioMixerGroup sfxMixerGroup;

    private const string mixerPath = "Audio/MainMixer";
    private const string sfxGroupName = "SFX";

    private void Awake()
    {
        // Empêche les doublons
        if (_Instance && _Instance != this)
        {
            Debug.LogError($"SFXManager instance already exists.");
            Destroy(gameObject);
            return;
        }

        _Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadMixerGroup();

        // Applique le volume utilisateur si sauvegardé (sinon 1f)
        UpdateSFXVolume(PlayerPrefs.GetFloat("vol_sfx", 1f));

        audioSources = new List<AudioSource>(poolSize);
        for (int i = 0; i < poolSize; i++)
            CreateSource();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }


    // ------------------------
    // MIXER
    // ------------------------

    private void LoadMixerGroup()
    {
        AudioMixer mixer = Resources.Load<AudioMixer>(mixerPath);
        if (mixer != null)
        {
            AudioMixerGroup[] groups = mixer.FindMatchingGroups(sfxGroupName);
            if (groups.Length > 0)
                sfxMixerGroup = groups[0];
        }
    }

    public void UpdateSFXVolume(float volume)
    {
        if (sfxMixerGroup == null) return;

        float v = Mathf.Log10(Mathf.Max(volume, 0.001f)) * 40f;
        sfxMixerGroup.audioMixer.SetFloat("sfxVolume", v);
    }


    // ------------------------
    // AUDIO SOURCES (POOL)
    // ------------------------

    private AudioSource CreateSource()
    {
        GameObject go = new GameObject("SFX_Source");
        go.transform.SetParent(transform);

        AudioSource src = go.AddComponent<AudioSource>();
        src.playOnAwake = false;
        src.outputAudioMixerGroup = sfxMixerGroup;

        audioSources.Add(src);
        return src;
    }

    private AudioSource GetAvailableAudioSource()
    {
        foreach (var src in audioSources)
        {
            if (!src.isPlaying)
                return src;
        }
        return null;
    }


    // ------------------------
    // PLAY LOGIC
    // ------------------------

    public AudioSource PlaySFX(AudioClip clip, Transform spawnTransform = null, float volume = 1f)
    {
        if (!clip) return null;

        AudioSource src = GetAvailableAudioSource();
        if (!src) return null;

        if (spawnTransform != null)
        {
            src.transform.position = spawnTransform.position;
            src.spatialBlend = 1f;
        }
        else
        {
            src.transform.position = Vector3.zero;
            src.spatialBlend = 0f;
        }

        src.clip = clip;
        src.volume = Mathf.Clamp01(volume);
        src.Play();

        return src;
    }

    public AudioSource PlayRandomSFX(List<AudioClip> clips, Transform spawnTransform = null, float volume = 1f)
    {
        if (clips == null || clips.Count == 0) return null;

        int i = Random.Range(0, clips.Count);
        return PlaySFX(clips[i], spawnTransform, volume);
    }

    public void PlaySFXDelayed(AudioClip clip, Transform spawnTransform, float delay, float volume = 1f)
    {
        if (!clip) return;
        StartCoroutine(PlayDelayedRoutine(clip, spawnTransform, delay, volume));
    }

    private IEnumerator PlayDelayedRoutine(AudioClip clip, Transform spawnTransform, float delay, float volume)
    {
        yield return new WaitForSeconds(delay);
        PlaySFX(clip, spawnTransform, volume);
    }


    // ------------------------
    // SCENE CHANGE
    // ------------------------

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Sécurise et évite les sons fantômes entre scènes sans casser ton pool
        ClearAudioSources();
        StopAllCoroutines();
    }

    private void ClearAudioSources()
    {
        foreach (var src in audioSources)
        {
            src.Stop();
            src.loop = false;
        }
    }
}
