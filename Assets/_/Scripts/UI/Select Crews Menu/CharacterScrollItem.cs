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
    }
}
