using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopUpgradeUI : MonoBehaviour
{
    [Header("Canvas")]
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private DirectionalTransition shopTransition;

    [Header("Navigation")]
    [SerializeField] private Button backButton;

    [Header("Stat Buttons")]
    [SerializeField] private Button hullButton;
    [SerializeField] private Button floodButton;
    [SerializeField] private Button artilleryButton;
    [SerializeField] private Button maneuveringButton;
    [SerializeField] private Button fireButton;
    [SerializeField] private Button cargoButton;

    [Header("Visual States")]
    [SerializeField] private Color availableColor = Color.white;
    [SerializeField] private Color unavailableColor = new Color(1f, 1f, 1f, 0.35f);

    public event Action OnBackButtonClicked;

    public event Action<BoatStatType> OnStatsButtonClicked;

    private void Awake()
    {
        backButton.onClick.AddListener(() => OnBackButtonClicked?.Invoke());

        hullButton.onClick.AddListener(() => OnStatsButtonClicked?.Invoke(BoatStatType.Hull));
        floodButton.onClick.AddListener(() => OnStatsButtonClicked?.Invoke(BoatStatType.FloodControl));
        artilleryButton.onClick.AddListener(() => OnStatsButtonClicked?.Invoke(BoatStatType.Artillery));
        maneuveringButton.onClick.AddListener(() => OnStatsButtonClicked?.Invoke(BoatStatType.Maneuvering));
        fireButton.onClick.AddListener(() => OnStatsButtonClicked?.Invoke(BoatStatType.FireControl));
        cargoButton.onClick.AddListener(() => OnStatsButtonClicked?.Invoke(BoatStatType.Cargo));

        if (shopTransition != null)
            shopTransition.OnExitComplete += OnTransitionExitComplete;
    }

    private void OnDestroy()
    {
        if (shopTransition != null)
            shopTransition.OnExitComplete -= OnTransitionExitComplete;
    }

    public void Show()
    {
        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
        if (shopTransition != null)
            shopTransition.PlayEnter();
    }

    public void Hide(bool hideImmediatly = false)
    {
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        if (shopTransition && !hideImmediatly)
        {
            shopTransition.PlayExit();
        }
        else
        {
            canvasGroup.alpha = 0f;
        }
    }

    public void SetAvailableButtons(Dictionary<BoatStatType, int> statLevels, Dictionary<BoatStatType, int> levels)
    {
        SetButton(hullButton, statLevels.ContainsKey(BoatStatType.Hull) ? statLevels[BoatStatType.Hull] > levels[BoatStatType.Hull] : false);
        SetButton(floodButton, statLevels.ContainsKey(BoatStatType.FloodControl) ? statLevels[BoatStatType.FloodControl] > levels[BoatStatType.FloodControl] : false);
        SetButton(artilleryButton, statLevels.ContainsKey(BoatStatType.Artillery) ? statLevels[BoatStatType.Artillery] > levels[BoatStatType.Artillery] : false);
        SetButton(maneuveringButton, statLevels.ContainsKey(BoatStatType.Maneuvering) ? statLevels[BoatStatType.Maneuvering] > levels[BoatStatType.Maneuvering] : false);
        SetButton(fireButton, statLevels.ContainsKey(BoatStatType.FireControl) ? statLevels[BoatStatType.FireControl] > levels[BoatStatType.FireControl] : false);
        SetButton(cargoButton, statLevels.ContainsKey(BoatStatType.Cargo) ? statLevels[BoatStatType.Cargo] > levels[BoatStatType.Cargo] : false);
    }

    private void SetButton(Button button, bool available)
    {
        Image img = button.image;
        img.color = available ? availableColor : unavailableColor;

        button.interactable = available;
    }

    private void OnTransitionExitComplete()
    {
        canvasGroup.alpha = 0f;
    }
}
