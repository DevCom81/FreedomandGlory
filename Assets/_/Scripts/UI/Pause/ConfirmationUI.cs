using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ConfirmationUI : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private Button yesButton;
    [SerializeField] private Button noButton;

    public event Action OnYesClicked;
    public event Action OnNoClicked;

    private void Awake()
    {
        yesButton.onClick.AddListener(() => OnYesClicked?.Invoke());
        noButton.onClick.AddListener(() => OnNoClicked?.Invoke());
    }

    public void Show()
    {
        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
    }

    public void Hide()
    {
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }
}
