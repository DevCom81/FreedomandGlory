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
}
