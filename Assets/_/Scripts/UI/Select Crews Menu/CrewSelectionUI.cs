using UnityEngine;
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
        UpdateConfirmButtonVisibility();
    }

    public void SelectSlot(CrewSlotUI slot)
    {
        selectedSlot = slot;
    }

    public void SelectCharacter(CharacterData character)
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
}