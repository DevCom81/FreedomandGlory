using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;

public class BarrelPlacementUI : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;

    [SerializeField] private Button saveButton;
    [SerializeField] private TMP_Text infoText;
    [SerializeField] private float autoHideDelay = 2f;

    public event Action OnSaveClicked;

    private Coroutine hideRoutine;

    private void Awake()
    {
        saveButton.onClick.AddListener(() => OnSaveClicked?.Invoke());
        HideText();
    }

    public void SetInfoText(string text)
    {
        infoText.text = text;
        ShowText();

        if (hideRoutine != null)
            StopCoroutine(hideRoutine);

        hideRoutine = StartCoroutine(AutoHide());
    }

    private IEnumerator AutoHide()
    {
        yield return new WaitForSeconds(autoHideDelay);
        HideText();
    }

    private void ShowText()
    {
        infoText.gameObject.SetActive(true);
    }

    private void HideText()
    {
        infoText.gameObject.SetActive(false);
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
