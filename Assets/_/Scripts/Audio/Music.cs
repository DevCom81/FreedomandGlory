using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Music : MonoBehaviour
{
    [SerializeField] private AudioClip music;
    [SerializeField] [Range(0,1)] private float volume = 1f;

    private void Start()
    {
        MusicManager.Instance.PlayMusic(music, volume);
    }
}
