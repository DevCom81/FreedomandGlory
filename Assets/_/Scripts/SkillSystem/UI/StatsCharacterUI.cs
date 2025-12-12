using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatsCharacterUI : MonoBehaviour
{
    [SerializeField] private Image characterImage;
    [SerializeField] private TMP_Text characterNameText;

    public void Setup(Sprite characterSprite, string characterName)
    {
        characterNameText.text = characterName;
        characterImage.sprite = characterSprite;
    }
}
