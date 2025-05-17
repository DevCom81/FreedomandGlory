using System.Collections;
using System.Collections.Generic;
using Dialogue;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class EndScreenFight : MonoBehaviour
    {
        #region Fields

        [Header("Components")]
        [SerializeField] private Image backgroundImage;
        [SerializeField] private TextMeshProUGUI endText;
        [SerializeField] private Button continueButton;
        [Header("Settings")]
        [SerializeField] private Color defeatColor = Color.red;
        [SerializeField] private Color victoryColor = Color.green;
        [Header("Dialogue Link")]
        [SerializeField] private SO_Dialogue dialogueSO;

        #endregion

        #region Methods

        #region Unity Life Cycle

        void Start()
        {
            backgroundImage = GetComponentInChildren<Image>();
            endText = GetComponentInChildren<TextMeshProUGUI>();
            gameObject.SetActive(false);
        }

        #endregion

        #region State

        public void ShowEndScreen(bool _isVictory)
        {
            gameObject.SetActive(true);
            if (_isVictory)
            {
                backgroundImage.color = victoryColor;
                endText.text = "Victory";
                continueButton.onClick.RemoveAllListeners();
                continueButton.onClick.AddListener(dialogueSO.Victory);
            }
            else
            {
                backgroundImage.color = defeatColor;
                endText.text = "Defeat";
                continueButton.onClick.RemoveAllListeners();
                continueButton.onClick.AddListener(dialogueSO.Defeat);
            }
            continueButton.onClick.AddListener(CloseEndScreen);
        }

        public void CloseEndScreen()
        {
            gameObject.SetActive(true);
        }

        #endregion

        #endregion
    }
}
