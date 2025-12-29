using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StatsGeneralUI : MonoBehaviour
{
    [SerializeField] private Button leftButton;
    [SerializeField] private Button rightButton;

    public event Action OnLeftButtonClicked, OnRightButtonClicked;

    private void Awake()
    {
        leftButton.onClick.AddListener(() => OnLeftButtonClicked?.Invoke());
        rightButton.onClick.AddListener(() => OnRightButtonClicked?.Invoke());
    }
}
