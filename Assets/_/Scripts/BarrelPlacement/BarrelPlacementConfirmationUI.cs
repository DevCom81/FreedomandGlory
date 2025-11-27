using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BarrelPlacementConfirmationUI : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;

    [SerializeField] private Button yesButton;
    [SerializeField] private Button noButton;

    [SerializeField] private TMP_Text woodText;
    [SerializeField] private TMP_Text cannonballText;
    [SerializeField] private TMP_Text waterText;

    [SerializeField] private GameObject emptySlotsText;

    public event Action OnYesClicked;
    public event Action OnNoClicked;

    private void Awake()
    {
        yesButton.onClick.AddListener(() => OnYesClicked?.Invoke());
        noButton.onClick.AddListener(() => OnNoClicked?.Invoke());
    }

    public void SetBarrelValue(int wood, int cannonball, int water)
    {
        woodText.text = wood.ToString();
        cannonballText.text = cannonball.ToString();
        waterText.text = water.ToString();
    }

    public void ShowEmptySlotText()
    {
        emptySlotsText.SetActive(true);
    }

    public void HideEmptySlotText()
    {
        emptySlotsText.SetActive(false);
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
