using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatsCharacterUI : MonoBehaviour
{
    [SerializeField] private Image characterImage;
    [SerializeField] private TMP_Text characterNameText;
    [SerializeField] private TMP_Text characterDescriptionText;
    [SerializeField] private Slider moralSlider;
    [SerializeField] private Image moralSmileyImage;

    [Header("Smiley Sprites")]
    [SerializeField] private Sprite happySmiley;
    [SerializeField] private Sprite neutralSmiley;
    [SerializeField] private Sprite sadSmiley;
    [SerializeField] private Sprite angrySmiley;

    public void Setup(Sprite characterSprite, string characterName, string characterDescription, int characterMoral)
    {
        if (characterNameText != null)
            characterNameText.text = characterName;
            
        if (characterImage != null)
            characterImage.sprite = characterSprite;
            
        if (characterDescriptionText != null)
            characterDescriptionText.text = characterDescription;

        SetMoral(characterMoral);
    }

    private void SetMoral(int moral)
    {
        moral = Mathf.Clamp(moral, 0, 100);

        if (moralSlider != null)
        {
            moralSlider.minValue = 0;
            moralSlider.maxValue = 100;
            moralSlider.value = moral;
        }

        UpdateSmiley(moral);
    }


    private void UpdateSmiley(int moral)
    {
        if (moralSmileyImage == null)
            return;

        if (moral >= 76)
            moralSmileyImage.sprite = happySmiley;
        else if (moral >= 51)
            moralSmileyImage.sprite = neutralSmiley;
        else if (moral >= 26)
            moralSmileyImage.sprite = sadSmiley;
        else
            moralSmileyImage.sprite = angrySmiley;
    }
}
