using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BarrelPlacementConfirmationDataUI : MonoBehaviour
{
    [SerializeField] private TMP_Text woodText;
    [SerializeField] private TMP_Text cannonballText;
    [SerializeField] private TMP_Text waterText;

    [SerializeField] private GameObject emptySlotsText;

    public void SetBarrelValue(int wood, int cannonball, int water)
    {
        woodText.text = FormatCount(wood);
        cannonballText.text = FormatCount(cannonball);
        waterText.text = FormatCount(water);
    }

    public void ShowEmptySlotText()
    {
        emptySlotsText.SetActive(true);
    }

    public void HideEmptySlotText()
    {
        emptySlotsText.SetActive(false);
    }

    private static string FormatCount(int count) => $"x{count}";
}