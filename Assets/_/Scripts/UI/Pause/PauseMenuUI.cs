using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PauseMenuUI : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;

    [Header("Buttons")]
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button loadButton;
    [SerializeField] private Button saveButton;
    [SerializeField] private Button optionsButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Button quitButton;

    public event Action OnResumeClicked, OnLoadClicked, OnSaveClicked, OnOptionsClicked, OnMainMenuClicked, OnQuitClicked;

    private void Awake()
    {
        resumeButton.onClick.AddListener(() => OnResumeClicked?.Invoke());
        loadButton.onClick.AddListener(() => OnLoadClicked?.Invoke());
        saveButton.onClick.AddListener(() => OnSaveClicked?.Invoke());
        optionsButton.onClick.AddListener(() => OnOptionsClicked?.Invoke());
        mainMenuButton.onClick.AddListener(() => OnMainMenuClicked?.Invoke());
        quitButton.onClick.AddListener(() => OnQuitClicked?.Invoke());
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
