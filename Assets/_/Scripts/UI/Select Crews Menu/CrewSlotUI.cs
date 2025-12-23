using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CrewSlotUI : MonoBehaviour
{
    public int slotIndex;

    [SerializeField] private Image portraitImage;
    [SerializeField] private Image highlight;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private Button button;

    [SerializeField] private AudioClip clickClip;
    [SerializeField][Range(0f, 1f)] private float clickVolume = 0.5f;

    private static CrewSlotUI s_currentSelected = null;

    void Start()
    {
        if (button != null)
            button.onClick.AddListener(OnSlotClicked);

        var manager = CrewManagerSelection.Instance;
        if (manager != null)
            manager.OnCrewChanged += Refresh;

        SetHighlighted(false);
        Refresh();
    }

    void OnDestroy()
    {
        var manager = CrewManagerSelection.Instance;
        if (manager != null)
            manager.OnCrewChanged -= Refresh;
    }

    void OnSlotClicked()
    {
        if (s_currentSelected == this)
        {
            SetHighlighted(false);
            s_currentSelected = null;
            CrewSelectionUI.Instance.SelectSlot(null);
            PlayClip(clickClip, clickVolume);
            return;
        }

        if (s_currentSelected != null && s_currentSelected != this)
            s_currentSelected.SetHighlighted(false);

        CrewSelectionUI.Instance.SelectSlot(this);

        SetHighlighted(true);
        s_currentSelected = this;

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

    private void SetHighlighted(bool enabled)
    {
        if (highlight != null)
            highlight.enabled = enabled;
    }

    private void PlayClip(AudioClip clip, float volume)
    {
        if (clip == null) return;
        SFXManager.Instance.PlaySFX(clip, null, Mathf.Clamp01(volume));
    }
}