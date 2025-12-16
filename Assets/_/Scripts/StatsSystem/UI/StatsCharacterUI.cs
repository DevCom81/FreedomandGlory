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

    public void Setup(Sprite characterSprite, string characterName, string characterDescription)
    {
        characterNameText.text = characterName;
        characterImage.sprite = characterSprite;
        characterDescriptionText.text = characterDescription;
    }
}
