using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class FadeImage : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private float duration = 0.5f;

    private Tween currentTween;

    public void FadeIn()
    {
        currentTween?.Kill();
        image.enabled = true;
        currentTween = image.DOFade(1f, duration).SetEase(Ease.Linear);
    }

    public void FadeOut() 
    {
        currentTween?.Kill();
        currentTween = image.DOFade(0f, duration).SetEase(Ease.Linear).OnComplete(() => { image.enabled = false; });
    }
}