using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlacementUI : MonoBehaviour
{
    [SerializeField] private Button saveButton;

    public event Action OnSaveClicked;

    private void Awake()
    {
        saveButton.onClick.AddListener(() => OnSaveClicked?.Invoke());
    }
}
