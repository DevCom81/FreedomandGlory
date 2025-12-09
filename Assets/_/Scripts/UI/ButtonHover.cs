using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private float scaleFactor = 1.1f;
    private bool hovered = false;
    private Tween currentTween;

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!hovered)
        {
            currentTween.Kill();
            hovered = true;
            currentTween = transform.DOScale(scaleFactor, 0.2f).SetEase(Ease.OutBack).SetUpdate(true);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (hovered)
        {
            currentTween.Kill();
            hovered = false;
            currentTween = transform.DOScale(1f, 0.2f).SetEase(Ease.OutBack).SetUpdate(true);
        }
    }
}
