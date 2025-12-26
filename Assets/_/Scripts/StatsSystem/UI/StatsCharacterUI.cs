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
        if (characterNameText != null)
            characterNameText.text = characterName;
        else
            Debug.LogWarning("[StatsCharacterUI] characterNameText est null !");
            
        if (characterImage != null)
            characterImage.sprite = characterSprite;
        else
            Debug.LogWarning("[StatsCharacterUI] characterImage est null !");
            
        if (characterDescriptionText != null)
            characterDescriptionText.text = characterDescription;
        else
            Debug.LogWarning("[StatsCharacterUI] characterDescriptionText est null !");
    }
}
