using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopGeneralUI : MonoBehaviour
{
    [Header("Visuals")]
    [SerializeField] private Image background;
    [SerializeField] private Image salesman;

    [Header("Text")]
    [SerializeField] private TMP_Text welcomeMessage;

    private void Awake()
    {
        if (!background)
            Debug.LogError("Background Image is not assigned in the inspector.", this);
        if (!salesman)
            Debug.LogError("Salesman Image is not assigned in the inspector.", this);
        if (!welcomeMessage)
            Debug.LogError("Welcome Message Text is not assigned in the inspector.", this);
    }

    public void SetShopData(ShopSO shopData)
    {
        if (shopData)
        {
            background.sprite = shopData.background;
            salesman.sprite = shopData.salesman;
            welcomeMessage.text = shopData.welcomeMessage;
        }
        else
        {
            Debug.LogError("Shop Data is null.", this);
        }
    }
}
