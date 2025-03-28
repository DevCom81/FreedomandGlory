using System.Collections;
using System.Collections.Generic;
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
        [Header("Settings")]
        [SerializeField] private Color defeatColor = Color.red;
        [SerializeField] private Color victoryColor = Color.green;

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
            }
            else
            {
                backgroundImage.color = defeatColor;
                endText.text = "Defeat";
            }
        }

        #endregion

        #endregion
    }
}
