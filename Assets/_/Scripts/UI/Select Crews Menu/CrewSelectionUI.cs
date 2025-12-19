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

        // Empêche les doublons
        if (CrewManager.Instance.IsCharacterSelected(character))
            return;

        CrewManager.Instance.AssignCharacter(selectedSlot.slotIndex, character);

        selectedSlot.Refresh();
        CharacterScrollView.Instance.Refresh();
    }
}
