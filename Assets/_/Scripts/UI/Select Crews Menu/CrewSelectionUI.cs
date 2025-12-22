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
        if (selectedSlot == null)
            return;
        if (CrewManagerSelection.Instance.IsCharacterSelected(character))
            return;

        CrewManagerSelection.Instance.AssignCharacter(selectedSlot.slotIndex, character);
        selectedSlot.Refresh();
        CharacterScrollView.Instance.Refresh();

        UpdateConfirmButtonVisibility();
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