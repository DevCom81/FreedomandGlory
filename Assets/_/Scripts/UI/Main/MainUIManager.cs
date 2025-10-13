using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class MainUIManager : MonoBehaviour
{
    [SerializeField] private MainUI _mainUI;
    public MainUI mainUI { get; private set; }
    void Start()
    {
        mainUI = Instantiate(_mainUI);
        mainUI.Initialize();
    }
}
