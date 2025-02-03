using System.Collections.Generic;
using UnityEngine;

namespace Managers
{
    public class MusicPlayer : MonoBehaviour
    {
        #region Champs
        //INSPECTOR
        [SerializeField] List<AudioClip> _Musicaudioclips = new List<AudioClip>();
        //PRIVATES
        AudioSource _audioSource;
        AudioClip _music;
        //PUBLICS
        public static bool globalSoundState;
        public static MusicPlayer instance;
        public AudioClip Music { get => _music; set => _music = value; }
        #endregion
        #region Default Informations
        void Reset()
        {
        
        }
        #endregion
        #region Unity LifeCycle
        // Start is called before the first frame update
    
        void Awake()
        {
            //globalSoundState = true;
            DontDestroyOnLoad(this);
            instance = this;

            //Enable audio & music in the first run
            if (!PlayerPrefs.HasKey("Inited"))
            {
                print("Game is Inited!");
                PlayerPrefs.SetInt("Inited", 1);
                PlayerPrefs.SetFloat("music", 0.5f);
                PlayerPrefs.SetFloat("musicVolume", 0.5f);
                PlayerPrefs.SetFloat("sfxVolume", 0.5f);
            }

            //fetch saved status
            //Sound
            if (PlayerPrefs.GetInt("music") == 1)
                globalSoundState = true;
            else
                globalSoundState = false;
            //music
            if (PlayerPrefs.GetInt("Musicvolume") == 0)
                ToggleMusic();

            // Get the AudioSource component
            _audioSource = GetComponent<AudioSource>();
        }
        void Start()
        {
            playMusic(_music);
        }

        // Update is called once per frame
        void Update()
        {
            if (!_audioSource.isPlaying)
            {
                playMusic(_music);
            }
        }
        #endregion
        #region Methods
        public void playMusic(AudioClip clip)
        {
            if (_Musicaudioclips.Count == 0)
                return;

            int randomIndex = Random.Range(0, _Musicaudioclips.Count);
            AudioClip randomClip = _Musicaudioclips[randomIndex];

            if (clip == null)
            {
                _audioSource.clip = randomClip;   
            }
            else
            {
                _audioSource.clip = clip;
            }

            _audioSource.Play();
        }

        public void ToggleMusic()
        {
            GetComponent<AudioSource>().mute = !GetComponent<AudioSource>().mute;
        }

        public void ToggleSound()
        {
            globalSoundState = !globalSoundState;
        }
        #endregion
        #region Coroutines
        #endregion
    }
}