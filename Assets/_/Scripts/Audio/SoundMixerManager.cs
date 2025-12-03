using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SoundMixerManager : MonoBehaviour
{
    private static SoundMixerManager _instance;
    public static SoundMixerManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new GameObject().AddComponent<SoundMixerManager>();
                _instance.name = nameof(SoundMixerManager);
                DontDestroyOnLoad(_instance.gameObject);
            }
            return _instance;
        }
    }

    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;

    private const string mixerPath = "Audio/MainMixer";
    private const string MASTER_KEY = "vol_master";
    private const string MUSIC_KEY  = "vol_music";
    private const string SFX_KEY    = "vol_sfx";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        // Chercher une instance existante dans la scène d'abord
        // Si aucune instance n'existe dans la scène, en créer une automatiquement
        if (_instance == null)
        {
            _instance = FindObjectOfType<SoundMixerManager>();
            
            // Si aucune instance n'existe, en créer une
            if (_instance == null)
            {
                _ = Instance;
            }
        }
    }

    private void Awake()
    {
        // Si une instance existe déjà et que ce n'est pas nous
        if (_instance != null && _instance != this)
        {
            // Si l'instance existante est dans une scène DontDestroyOnLoad, se détruire
            // Sinon, remplacer l'instance existante par celle de la scène (pour préserver les références)
            if (_instance.gameObject.scene.name == "DontDestroyOnLoad")
            {
                Destroy(gameObject);
                return;
            }
            else
            {
                // Remplacer l'instance existante par celle de la scène
                Destroy(_instance.gameObject);
                _instance = this;
            }
        }
        else
        {
            // Devenir l'instance singleton
            _instance = this;
        }

        DontDestroyOnLoad(gameObject);

        // Charger le mixer depuis Resources si non assigné
        if (audioMixer == null)
        {
            audioMixer = Resources.Load<AudioMixer>(mixerPath);
        }

        LoadVolumes();
    }

    private void Start()
    {
        // Initialiser les sliders après le Start pour s'assurer que tous les objets sont initialisés
        InitializeSliders();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Recharger les volumes à chaque changement de scène pour s'assurer qu'ils sont appliqués
        LoadVolumes();
        // Réinitialiser les sliders avec les valeurs sauvegardées après un court délai
        // pour s'assurer que tous les objets de la scène sont initialisés
        Invoke(nameof(InitializeSliders), 0.1f);
    }

    private void InitializeSliders()
    {
        // Trouver les sliders dans la scène si non assignés
        if (masterVolumeSlider == null || musicVolumeSlider == null || sfxVolumeSlider == null)
        {
            FindSlidersInScene();
        }

        // Charger les valeurs sauvegardées
        float master = PlayerPrefs.GetFloat(MASTER_KEY, 1f);
        float music  = PlayerPrefs.GetFloat(MUSIC_KEY, 1f);
        float sfx    = PlayerPrefs.GetFloat(SFX_KEY, 1f);

        // Initialiser les sliders sans déclencher les événements
        if (masterVolumeSlider != null)
        {
            masterVolumeSlider.SetValueWithoutNotify(master);
        }
        if (musicVolumeSlider != null)
        {
            musicVolumeSlider.SetValueWithoutNotify(music);
        }
        if (sfxVolumeSlider != null)
        {
            sfxVolumeSlider.SetValueWithoutNotify(sfx);
        }
    }

    private void FindSlidersInScene()
    {
        // Chercher les sliders par leur nom dans la scène
        Slider[] allSliders = FindObjectsOfType<Slider>(true);
        
        foreach (Slider slider in allSliders)
        {
            string sliderName = slider.gameObject.name.ToLower();
            
            // Vérifier si ce slider est connecté à nos méthodes via UnityEvent
            // En regardant les événements onValueChanged
            if (slider.onValueChanged.GetPersistentEventCount() > 0)
            {
                var persistentTarget = slider.onValueChanged.GetPersistentTarget(0);
                if (persistentTarget == this)
                {
                    string methodName = slider.onValueChanged.GetPersistentMethodName(0);
                    
                    if (methodName == "SetMasterVolume" && masterVolumeSlider == null)
                    {
                        masterVolumeSlider = slider;
                    }
                    else if (methodName == "SetMusicVolume" && musicVolumeSlider == null)
                    {
                        musicVolumeSlider = slider;
                    }
                    else if (methodName == "SetSFXVolume" && sfxVolumeSlider == null)
                    {
                        sfxVolumeSlider = slider;
                    }
                }
            }
        }
    }

    private void LoadVolumes()
    {
        if (audioMixer == null) return;

        float master = PlayerPrefs.GetFloat(MASTER_KEY, 1f);
        float music  = PlayerPrefs.GetFloat(MUSIC_KEY, 1f);
        float sfx    = PlayerPrefs.GetFloat(SFX_KEY, 1f);

        // Appliquer les volumes sans sauvegarder (déjà sauvegardés)
        SetVolume("masterVolume", master);
        SetVolume("musicVolume", music);
        SetVolume("sfxVolume", sfx);
    }

    public void SetMasterVolume(float volume)
    {
        SetVolume("masterVolume", volume);
        PlayerPrefs.SetFloat(MASTER_KEY, volume);
        PlayerPrefs.Save(); // Sauvegarder immédiatement
    }

    public void SetMusicVolume(float volume)
    {
        SetVolume("musicVolume", volume);
        PlayerPrefs.SetFloat(MUSIC_KEY, volume);
        PlayerPrefs.Save(); // Sauvegarder immédiatement
    }

    public void SetSFXVolume(float volume)
    {
        SetVolume("sfxVolume", volume);
        PlayerPrefs.SetFloat(SFX_KEY, volume);
        PlayerPrefs.Save(); // Sauvegarder immédiatement
    }

    private void SetVolume(string parameterName, float volume)
    {
        if (audioMixer == null) return;
        audioMixer.SetFloat(parameterName, Mathf.Log10(volume <= 0 ? 0.001f : volume) * 40f);
    }
}
