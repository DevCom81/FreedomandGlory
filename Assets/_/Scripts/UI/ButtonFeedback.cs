using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonFeedback : MonoBehaviour, IPointerClickHandler
{
    [Header("Audio")]
    [SerializeField] private AudioClip clickClip;
    [SerializeField][Range(0f, 1f)] private float clickVolume = 0.5f;
    public void OnPointerClick(PointerEventData eventData)
    {
        PlayClip(clickClip, clickVolume);
    }

    private void PlayClip(AudioClip clip, float volume)
    {
        if (clip == null) return;
        SFXManager.Instance.PlaySFX(clip, null, Mathf.Clamp01(volume));
    }

}
