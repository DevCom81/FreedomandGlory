using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CrewSlotUI : MonoBehaviour
{
    public int slotIndex;

    [SerializeField] private Image portraitImage;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private Button button;

    [SerializeField] private AudioClip clickClip;
    [SerializeField][Range(0f, 1f)] private float clickVolume = 0.5f;

    void Start()
    {
        if (button != null)
            button.onClick.AddListener(OnSlotClicked);

        Refresh();
    }

    void OnSlotClicked()
    {
        CrewSelectionUI.Instance.SelectSlot(this);
        PlayClip(clickClip, clickVolume);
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

    private void PlayClip(AudioClip clip, float volume)
    {
        if (clip == null) return;
        SFXManager.Instance.PlaySFX(clip, null, Mathf.Clamp01(volume));
    }
}