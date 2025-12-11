using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

public class PauseMenuOptionsUI : MonoBehaviour
{   
    [SerializeField] private CanvasGroup canvasGroup;

    [SerializeField] private GameObject soundOptionsPanel;
    [SerializeField] private GameObject controlsOptionsPanel;

    [SerializeField] private TMPro.TMP_Text tabTitleText;

    [Header("Buttons")]
    [SerializeField] private Button prevTabButton;
    [SerializeField] private Button nextTabButton;
    [SerializeField] private Button backButton;
    [SerializeField] private Button resetKeybindingsButton;

    [Header("Keybinding")]
    [SerializeField] private CrewKeybindings crewKeybindings;
    [SerializeField] private Transform crewKeybindingsContainer;
    [SerializeField] private CrewKeybindingRowUI crewKeybindingRowPrefab;

    public event Action OnBackClicked;

    private OptionsTab _currentTab = OptionsTab.Sound;
    private enum OptionsTab { Sound = 0, Controls = 1 }

    private readonly List<CrewKeybindingRowUI> _rows = new List<CrewKeybindingRowUI>();

    private bool _isListeningForKey = false;
    public bool IsOpen => canvasGroup != null && canvasGroup.interactable;

    private int _rebindingIndex = -1;

    private void Awake()
    {
        backButton.onClick.AddListener(() => OnBackClicked?.Invoke());

        if (prevTabButton != null)
        {
            prevTabButton.onClick.RemoveAllListeners();
            prevTabButton.onClick.AddListener(SwitchToPreviousTab);
        }

        if (nextTabButton != null)
        {
            nextTabButton.onClick.RemoveAllListeners();
            nextTabButton.onClick.AddListener(SwitchToNextTab);
        }

        if (resetKeybindingsButton != null)
        {
            resetKeybindingsButton.onClick.RemoveAllListeners();
            resetKeybindingsButton.onClick.AddListener(ResetKeybindingsToDefaults);
        }

        LoadKeybindingsFromPrefs();
        BuildKeybindingRows();
        SetTab(OptionsTab.Sound);
        Hide();
    }

    private void Update()
    {
        if (!_isListeningForKey)
            return;

        if (!Input.anyKeyDown)
            return;

        foreach (KeyCode key in Enum.GetValues(typeof(KeyCode)))
        {
            if (Input.GetKeyDown(key))
            {
                HandleKeyChosen(key);
                break;
            }
        }
    }

    private void BuildKeybindingRows()
    {
        foreach (Transform child in crewKeybindingsContainer)
            Destroy(child.gameObject);

        _rows.Clear();

        var keys = crewKeybindings.CrewSelectionKeys;
        for (int i = 0; i < keys.Count; i++)
        {
            var row = Instantiate(crewKeybindingRowPrefab, crewKeybindingsContainer);
            row.Initialize(i, crewKeybindings.GetKeyForCrewIndex(i), StartRebindingForIndex);
            _rows.Add(row);
        }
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

    private void SwitchToPreviousTab()
    {
        if (_currentTab == OptionsTab.Sound)
            _currentTab = OptionsTab.Controls;
        else
            _currentTab = OptionsTab.Sound;

        SetTab(_currentTab);
    }

    private void SwitchToNextTab()
    {
        if (_currentTab == OptionsTab.Sound)
            _currentTab = OptionsTab.Controls;
        else
            _currentTab = OptionsTab.Sound;

        SetTab(_currentTab);
    }

    private void SetTab(OptionsTab tab)
    {
        _currentTab = tab;

        if (soundOptionsPanel != null)
            soundOptionsPanel.SetActive(tab == OptionsTab.Sound);

        if (controlsOptionsPanel != null)
            controlsOptionsPanel.SetActive(tab == OptionsTab.Controls);

        if (tabTitleText != null)
        {
            tabTitleText.text = tab == OptionsTab.Sound ? "Sound" : "Controls";
        }
    }

    private void StartRebindingForIndex(int index)
    {
        if (index < 0 || index >= _rows.Count)
            return;

        if (_isListeningForKey && _rebindingIndex >= 0 && _rebindingIndex < _rows.Count)
        {
            var oldKey = crewKeybindings.GetKeyForCrewIndex(_rebindingIndex);
            _rows[_rebindingIndex].SetKeyDisplay(oldKey);
        }

        _rebindingIndex = index;
        _isListeningForKey = true;

        _rows[index].SetListeningDisplay();
    }

    private void HandleKeyChosen(KeyCode key)
    {
        if (crewKeybindings.ForbiddenKeys.Any(k => k == key))
        {
            CancelRebinding();
            return;
        }

        if (_rebindingIndex < 0 || _rebindingIndex >= _rows.Count)
        {
            CancelRebinding();
            return;
        }

        int existingIndex = -1;
        var keys = crewKeybindings.CrewSelectionKeys;

        for (int i = 0; i < keys.Count; i++)
        {
            if (i == _rebindingIndex)
                continue;

            if (keys[i] == key)
            {
                existingIndex = i;
                break;
            }
        }
        if (existingIndex != -1)
        {
            KeyCode oldKeyForThis = crewKeybindings.GetKeyForCrewIndex(_rebindingIndex);

            crewKeybindings.SetKeyForCrewIndex(existingIndex, oldKeyForThis);
            _rows[existingIndex].SetKeyDisplay(oldKeyForThis);

            string otherPrefKey = $"CrewKey_{existingIndex}";
            PlayerPrefs.SetInt(otherPrefKey, (int)oldKeyForThis);
        }

        crewKeybindings.SetKeyForCrewIndex(_rebindingIndex, key);

        string prefKey = $"CrewKey_{_rebindingIndex}";
        PlayerPrefs.SetInt(prefKey, (int)key);
        PlayerPrefs.Save();

        string typed = Input.inputString;
        _rows[_rebindingIndex].SetKeyDisplayLabel(typed, key);

        _isListeningForKey = false;
        _rebindingIndex = -1;
    }

    private void CancelRebinding()
    {
        if (_rebindingIndex >= 0 && _rebindingIndex < _rows.Count)
        {
            var currentKey = crewKeybindings.GetKeyForCrewIndex(_rebindingIndex);
            _rows[_rebindingIndex].SetKeyDisplay(currentKey);
        }

        _isListeningForKey = false;
        _rebindingIndex = -1;
    }

    private void LoadKeybindingsFromPrefs()
    {
        if (crewKeybindings == null)
            return;

        var keys = crewKeybindings.CrewSelectionKeys;

        for (int i = 0; i < keys.Count; i++)
        {
            string prefKey = $"CrewKey_{i}";

            if (!PlayerPrefs.HasKey(prefKey))
                continue;

            int storedValue = PlayerPrefs.GetInt(prefKey);
            KeyCode storedKey = (KeyCode)storedValue;

            crewKeybindings.SetKeyForCrewIndex(i, storedKey);
        }
    }

    private void ResetKeybindingsToDefaults()
    {
        if (crewKeybindings == null)
            return;

        var keys = crewKeybindings.CrewSelectionKeys;
        int count = keys.Count;

        for (int i = 0; i < count; i++)
        {
            KeyCode key = GetDefaultKeyForIndex(i);

            crewKeybindings.SetKeyForCrewIndex(i, key);

            if (i < _rows.Count)
                _rows[i].SetKeyDisplay(key);

            string prefKey = $"CrewKey_{i}";
            PlayerPrefs.SetInt(prefKey, (int)key);
        }

        PlayerPrefs.Save();
    }

    private KeyCode GetDefaultKeyForIndex(int index)
    {
        if (index == 9)
            return KeyCode.Alpha0;

        if (index >= 0 && index < 9)
            return KeyCode.Alpha1 + index;

        return KeyCode.None;
    }
}