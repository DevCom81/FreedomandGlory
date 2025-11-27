using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Music : MonoBehaviour
{
    [SerializeField] private AudioClip music;

    private void Start()
    {
        MusicManager.Instance.PlayMusic(music);
    }
}
