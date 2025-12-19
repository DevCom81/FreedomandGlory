using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CrewSlotUI : MonoBehaviour
{
    public int slotIndex;

    [SerializeField] private Image portraitImage;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private Button button;

    void Start()
    {
        if (button != null)
            button.onClick.AddListener(OnSlotClicked);

        Refresh();
    }

    void OnSlotClicked()
    {
        CrewSelectionUI.Instance.SelectSlot(this);
    }

    public void SetCharacter(CharacterData character)
    {
        if (portraitImage == null || nameText == null)
            return;

        if (character == null)
        {
            portraitImage.enabled = false;
            portraitImage.sprite = null;
            nameText.text = "Empty Slot";
        }
        else
        {
            portraitImage.enabled = true;
            portraitImage.preserveAspect = true;
            portraitImage.sprite = character.portrait;
            nameText.text = character.displayName;
        }
    }

    public void Refresh()
    {
        var manager = CrewManagerSelection.Instance;
        var crew = manager != null ? manager.selectedCrew : null;

        if (crew == null || slotIndex < 0 || slotIndex >= crew.Length)
        {
            SetCharacter(null);
            return;
        }

        var character = crew[slotIndex];
        SetCharacter(character);
    }
}