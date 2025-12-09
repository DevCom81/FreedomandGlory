using System;
using UnityEngine;
using UnityEngine.UI;

public class PauseMenuUI : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private DirectionalTransition directionalTransition;
    [SerializeField] private FadeImage background;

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

        if (directionalTransition != null)
            directionalTransition.OnExitComplete += OnTransitionExitComplete;
    }

    private void OnDestroy()
    {
        if (directionalTransition != null)
            directionalTransition.OnExitComplete -= OnTransitionExitComplete;
    }

    public void Show()
    {
        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
        background.FadeIn();

        if (directionalTransition != null)
            directionalTransition.PlayEnter();
    }

    public void Hide(bool hideImmediatly = false)
    {
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        if (directionalTransition && !hideImmediatly)
        {
            directionalTransition.PlayExit();
            background.FadeOut();
        }
        else
        {
            canvasGroup.alpha = 0f;
            background.SetAlpha(0f);
        }
    }

    private void OnTransitionExitComplete()
    {
        canvasGroup.alpha = 0f;
    }
}
