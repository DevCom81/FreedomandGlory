using System.Collections;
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

    [SerializeField] private List<AudioClip> clips;
    [SerializeField][Range(0f, 1f)] private float volume = 1f;
    [SerializeField] private PlayMode playMode;
    [SerializeField] private float minDelay = 0f;
    [SerializeField] private float maxDelay = 0f;
    [SerializeField] private bool waitForPrevious = true;

    private AudioSource audioSource;
    private bool scheduled;
    private Coroutine playRoutine;

    private void Start()
    {
        SchedulePlay();
    }

    private void Update()
    {
        if (playMode != PlayMode.Repeat)
            return;

        if (scheduled || (waitForPrevious && audioSource && audioSource.isPlaying))
            return;

        SchedulePlay();
    }

    private void SchedulePlay()
    {
        scheduled = true;
        float delay = Random.Range(minDelay, maxDelay);
        playRoutine = StartCoroutine(DelayedPlay(delay));
    }

    private IEnumerator DelayedPlay(float delay)
    {
        yield return new WaitForSeconds(delay);
        Play();
    }

    public void Play()
    {
        scheduled = false;

        if (clips == null || clips.Count == 0)
            return;

        audioSource = SFXManager.Instance.PlayRandomSFX(clips, transform, volume);

        if (!audioSource)
            return;

        audioSource.loop = playMode == PlayMode.Loop;

        if (playMode == PlayMode.Once)
            StartCoroutine(ClearAfterPlay(audioSource.clip.length));
    }

    private IEnumerator ClearAfterPlay(float length)
    {
        yield return new WaitForSeconds(length);
        audioSource = null;
    }

    public void Stop()
    {
        scheduled = false;

        if (playRoutine != null)
        {
            StopCoroutine(playRoutine);
            playRoutine = null;
        }

        if (audioSource)
        {
            audioSource.Stop();
            audioSource = null;
        }
    }
}
