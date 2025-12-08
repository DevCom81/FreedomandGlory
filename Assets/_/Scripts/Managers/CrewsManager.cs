using System.Collections.Generic;
using UnityEngine;
using Fight;
using System.Linq;

public class CrewsManager : MonoBehaviour
{
    [field: SerializeField] private CrewSlot[] _playerCrewSlots;

    [field: SerializeField] private KeyCode _nextCrewKey = KeyCode.RightArrow;
    [field: SerializeField] private KeyCode _previousCrewKey = KeyCode.LeftArrow;

    private int _currentCrewIndex = -1;

    private void Update()
    {
        HandleCrewSelectionInput();
    }

    private void HandleNumberSelectionInput()
    {
        if (_playerCrewSlots == null || _playerCrewSlots.Length == 0) return;

        KeyCode[] keys =
        {
        KeyCode.Alpha1, KeyCode.Alpha2,
        KeyCode.Alpha3, KeyCode.Alpha4,
        KeyCode.Alpha5, KeyCode.Alpha6,
        KeyCode.Alpha7, KeyCode.Alpha8,
        KeyCode.Alpha9, KeyCode.Alpha0,
    };

        for (int i = 0; i < keys.Length && i < _playerCrewSlots.Length; i++)
        {
            if (Input.GetKeyDown(keys[i]))
            {
                SelectCrew(i);
                break;
            }
        }
    }

    private void HandleCrewSelectionInput()
    {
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
        if (slot == null)
        {
            Debug.LogWarning($"{nameof(CrewsManager)}: _playerCrewSlots[{_currentCrewIndex}] is null");
            return;
        }

        // Find the SelectableCharacter inside this slot
        var characterToSelect = slot.GetComponentInChildren<SelectableCharacter>();
        if (characterToSelect == null)
        {
            Debug.LogWarning($"{nameof(CrewsManager)}: No SelectableCharacter found in slot {slot.name}");
            return;
        }

        // Same logic as your SelectableCharacter.OnMouseDown
        var ai = characterToSelect.GetComponent<AIController>();
        if (ai == null)
        {
            Debug.LogWarning($"{nameof(CrewsManager)}: No AIController on {characterToSelect.name}");
            return;
        }

        if (!SelectionAIManager.Instance)
        {
            Debug.LogError($"{nameof(CrewsManager)}: SelectionAIManager.Instance is null – missing manager in scene?");
            return;
        }

        Debug.Log($"{nameof(CrewsManager)}: Selecting crew index {_currentCrewIndex} ({characterToSelect.name}) via keyboard");
        SelectionAIManager.Instance.SelectCharacter(ai);
    }
}
