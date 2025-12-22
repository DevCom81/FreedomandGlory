using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CharacterScrollItem : MonoBehaviour
{
    public Image portrait;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI abilityText;
    public Button button;

    private CharacterData character;

    [Header("Click Sound (optional)")]
    [SerializeField] private AudioClip clickClip;
    [SerializeField][Range(0f, 1f)] private float clickVolume = 0.5f;

    public void Setup(CharacterData data)
    {
        character = data;

        portrait.sprite = data.portrait;
        nameText.text = data.displayName;
        abilityText.text = data.specialAbilityDescription;

        button.onClick.AddListener(OnClick);
    }

    void OnClick()
    {
        CrewSelectionUI.Instance.SelectCharacter(character);
        PlayClip(clickClip, clickVolume);
    }

    private void PlayClip(AudioClip clip, float volume)
    {
        if (clip == null) return;
        SFXManager.Instance.PlaySFX(clip, null, Mathf.Clamp01(volume));
    }
}
