using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Music : MonoBehaviour
{
    [SerializeField] private AudioClip music;
    [SerializeField] [Range(0,1)] private float volume = 1f;
    [SerializeField] private bool stopOnDestroy = true;
    [SerializeField] private bool playOnStart = true;

    private void Start()
    {
        if (playOnStart)
            PlayMusic();
    }

    public void PlayMusic()
    {
        if (music)
            MusicManager.Instance.PlayMusic(music, volume);
        else
            MusicManager.Instance.StopMusic();
    }

    private void OnDestroy()
    {
        if (stopOnDestroy)
            MusicManager.Instance.StopMusic();
    }
}
