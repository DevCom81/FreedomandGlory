using System.Collections.Generic;
using UnityEngine;
using Fight;
using System.Linq;
using System.Diagnostics;

public class CrewsManager : MonoBehaviour
{
    [field: SerializeField] private CrewSlot[] _playerCrewSlots;

    [field: SerializeField] private KeyCode _nextCrewKey = KeyCode.RightArrow;
    [field: SerializeField] private KeyCode _previousCrewKey = KeyCode.LeftArrow;
    [field: SerializeField] private PauseMenuOptionsUI _optionsMenu;
    [field: SerializeField] private PauseMenu _pauseMenu;

    [Header("Keybindings")]
    [field: SerializeField] private CrewKeybindings _crewKeybindings;

    private int _currentCrewIndex = -1;

    private void Update()
    {
        HandleCrewSelectionInput();
    }

    private void HandleNumberSelectionInput()
    {
        if (_pauseMenu != null && _pauseMenu.IsPaused)
            return;

        if (_playerCrewSlots == null || _playerCrewSlots.Length == 0)
            return;

        int maxSlots = Mathf.Min(_playerCrewSlots.Length, _crewKeybindings.CrewSelectionKeys.Count);

        for (int i = 0; i < maxSlots; i++)
        {
            KeyCode key = _crewKeybindings.GetKeyForCrewIndex(i);
            if (key == KeyCode.None)
                continue;

            if (Input.GetKeyDown(key))
            {
                SelectCrew(i);
                break;
            }
        }
    }

    private void HandleCrewSelectionInput()
    {
        if (_pauseMenu != null && _pauseMenu.IsPaused)
            return;

        if (Input.GetKeyDown(_nextCrewKey))
        {
            SelectNextCrew();
        }
        else if (Input.GetKeyDown(_previousCrewKey))
        {
            SelectPreviousCrew();
        }
        else
        {
            HandleNumberSelectionInput();
        }
    }

    public void SelectNextCrew()
    {
        if (_playerCrewSlots == null || _playerCrewSlots.Length == 0) return;

        if (_currentCrewIndex == -1)
            SelectCrew(0);
        else
            SelectCrew(_currentCrewIndex + 1);
    }

    public void SelectPreviousCrew()
    {
        if (_playerCrewSlots == null || _playerCrewSlots.Length == 0) return;

        if (_currentCrewIndex == -1)
            SelectCrew(_playerCrewSlots.Length - 1);
        else
            SelectCrew(_currentCrewIndex - 1);
    }

    private void SelectCrew(int index)
    {
        if (_playerCrewSlots == null || _playerCrewSlots.Length == 0) return;

        index = (index + _playerCrewSlots.Length) % _playerCrewSlots.Length;
        _currentCrewIndex = index;

        CrewSlot slot = _playerCrewSlots[_currentCrewIndex];


        var characterToSelect = slot.GetComponentInChildren<SelectableCharacter>();

        var ai = characterToSelect.GetComponent<AIController>();
        SelectionAIManager.Instance.SelectCharacter(ai);
    }
}