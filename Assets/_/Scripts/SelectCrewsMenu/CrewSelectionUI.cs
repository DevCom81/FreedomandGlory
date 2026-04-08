using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UI;

public class CrewSelectionUI : MonoBehaviour
{
    public static CrewSelectionUI Instance;

    [SerializeField] private Button confirmButton;
    private CrewSlotUI selectedSlot;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        HandleCrewSelection();
        UpdateConfirmButtonVisibility();
    }

    public void SelectSlot(CrewSlotUI slot)
    {
        selectedSlot = slot;
    }

    public void SelectCharacter(StatsSO character)
    {
        if (character == null)
            return;

        var manager = CrewManagerSelection.Instance;
        if (manager == null)
            return;

        if (manager.IsCharacterSelected(character))
            return;

        bool assigned = false;

        if (selectedSlot != null)
        {
            manager.AssignCharacter(selectedSlot.slotIndex, character);
            assigned = true;
        }
        else
        {
            var crew = manager.selectedCrew;
            if (crew != null)
            {
                for (int i = 0; i < crew.Length; i++)
                {
                    if (crew[i] == null)
                    {
                        manager.AssignCharacter(i, character);
                        assigned = true;
                        break;
                    }
                }
            }
        }

        if (assigned)
        {
            if (selectedSlot != null)
                selectedSlot.Refresh();

            CharacterScrollView.Instance.Refresh();
            UpdateConfirmButtonVisibility();
        }
    }

    private void UpdateConfirmButtonVisibility()
    {
        if (confirmButton == null)
            return;

        var manager = CrewManagerSelection.Instance;
        var crew = manager != null ? manager.selectedCrew : null;

        bool allFilled = crew != null && crew.Length > 0;
        if (allFilled)
        {
            for (int i = 0; i < crew.Length; i++)
            {
                if (crew[i] == null)
                {
                    allFilled = false;
                    break;
                }
            }
        }
        confirmButton.gameObject.SetActive(allFilled);
        confirmButton.interactable = allFilled;
    }
    void HandleCrewSelection()
    {
        var unlocked = CrewHelper.GetUnlockedCharacters();

        if (unlocked.Count <= 4)
        {
            Debug.Log("Auto assign crew (<=4)");

            AutoAssignCrew(unlocked);

            SkipSelectionPanel();
        }
    }

    private void SkipSelectionPanel()
    {
        confirmButton.onClick?.Invoke();
    }

    void AutoAssignCrew(List<Character> unlocked)
    {
        var manager = CrewManagerSelection.Instance;

        int crewSize = manager.selectedCrew.Length;

        for (int i = 0; i < crewSize; i++)
        {
            Character chosenCharacter;

            if (i < unlocked.Count)
            {
                chosenCharacter = unlocked[i];
            }
            else
            {
                chosenCharacter = GetDefaultMatelot(i);
            }

            StatsSO stats = GetStatsFromCharacter(chosenCharacter);

            if (stats != null)
            {
                manager.AssignCharacter(i, stats);
            }
            else
            {
                Debug.Log($"Stats introuvable pour {chosenCharacter}");
            }
        }
    }

    private Character GetDefaultMatelot(int index)
    {

        // Si plusieurs type de matelot decommenter
        switch (index)
        {
            case 1: return Character.Matelot1;
            //case 2: return Character.Matelot2;
            //case 3: return Character.Matelot3;
            default: return Character.Matelot1;
        }
    }

    StatsSO GetStatsFromCharacter(Character character)
    {
        foreach (var c in CharacterScrollView.Instance.allCharacters)
        {
            if (c.character == character)
                return c;
        }

        return null;
    }
}