using System.Collections;
using System.Collections.Generic;
using TMPro;
using Cinemachine;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


namespace Managers
{
    public class SfxPlayer : MonoBehaviour
    {
        #region Champs
        //INSPECTOR
        [SerializeField] List<AudioClip> _availableSfx = new List<AudioClip>();
        [SerializeField] List<AudioClip> _availableAnnounce = new List<AudioClip>();
        //PRIVATES
        AudioSource _audioSource;
        //PUBLICS
        public static SfxPlayer instance;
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
            DontDestroyOnLoad(this.gameObject);
            instance = this;
        }
        void Start()
        {
            _audioSource = GetComponent<AudioSource>();
        }
        #endregion
        #region Methods
        public void PlaySfx(int sfxID = -1, float vol = 1f)
        {
            int clipID = sfxID;
            if (clipID == -1)
                clipID = Random.Range(0, _availableSfx.Count);

            if (MusicPlayer.globalSoundState)
                _audioSource.PlayOneShot(_availableSfx[clipID], vol);
        }

        public void PlayAnnounce(int sfxID = -1, float vol = 0.6f)
        {
            int clipID = sfxID;
            if (clipID == -1)
                clipID = Random.Range(0, _availableAnnounce.Count);

            if (MusicPlayer.globalSoundState)
                _audioSource.PlayOneShot(_availableAnnounce[clipID], vol);
        }
        #endregion
        #region Coroutines
        #endregion
    }
}