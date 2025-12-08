using System.Collections.Generic;
using UnityEngine;

public class SFX : MonoBehaviour
{
    enum PlayMode
    {
        Once,
        Loop,
        Repeat
    }

    [SerializeField] private AudioClip audioClip;
    [SerializeField] private List<AudioClip> alternateClips;
    [SerializeField][Range(0f, 1f)] private float volume = 1f;
    [SerializeField] private PlayMode playMode;
    [SerializeField] private bool playOnAwake = false;
    [SerializeField] private float minDelay = 0f;
    [SerializeField] private float maxDelay = 0f;

    private AudioSource audioSource;
    private bool scheduled;

    private void Start()
    {
        if (playOnAwake)
            SchedulePlay();
    }

    private void Update()
    {
        if (playMode != PlayMode.Repeat)
            return;

        if (scheduled || (audioSource && audioSource.isPlaying))
            return;

        SchedulePlay();
    }

    private void SchedulePlay()
    {
        scheduled = true;
        float delay = Random.Range(minDelay, maxDelay);
        Invoke(nameof(Play), delay);
    }

    public void Play()
    {
        scheduled = false;

        if (!audioClip && alternateClips.Count == 0)
            return;

        if (alternateClips.Count == 0)
            audioSource = SFXManager.Instance.PlaySFX(audioClip, transform, volume);
        else
            audioSource = SFXManager.Instance.PlayRandomSFX(alternateClips, transform, volume);

        if (playMode == PlayMode.Loop)
            audioSource.loop = true;
        else
            audioSource.loop = false;

        if (playMode == PlayMode.Once)
            Invoke(nameof(ClearPlaying), audioClip.length);
    }

    private void ClearPlaying()
    {
        if (playMode != PlayMode.Loop)
            audioSource = null;
    }

    public void Stop()
    {
        scheduled = false;
        CancelInvoke();

        if (audioSource)
        {
            audioSource.Stop();
            audioSource = null;
        }
    }

    private void OnDestroy()
    {
        Stop();
    }
}
