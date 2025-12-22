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

    private void Awake()
    {
        if (!background)
            Debug.LogError("Background Image is not assigned in the inspector.", this);
        if (!salesman)
            Debug.LogError("Salesman Image is not assigned in the inspector.", this);
    }

    public void SetShopData(Sprite backgroundSprite, Sprite salesmanSprite)
    {
        background.sprite = backgroundSprite;
        salesman.sprite = salesmanSprite;
    }
}
