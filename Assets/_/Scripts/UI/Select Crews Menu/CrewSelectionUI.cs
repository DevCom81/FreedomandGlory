using UnityEngine;

public class CrewSelectionUI : MonoBehaviour
{
    public static CrewSelectionUI Instance;

    private CrewSlotUI selectedSlot;

    void Awake()
    {
        Instance = this;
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
    }
}
