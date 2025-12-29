using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class SliderDrag : MonoBehaviour, IPointerUpHandler
{
    [SerializeField] private List<AudioClip> testClips;

    public void OnPointerUp(PointerEventData eventData)
    {
        PlayTestSFX();
    }

    private void PlayTestSFX()
    {
        if (testClips.Count > 0)
        {
            SFXManager.Instance.PlayRandomSFX(testClips);
        }
    }
}