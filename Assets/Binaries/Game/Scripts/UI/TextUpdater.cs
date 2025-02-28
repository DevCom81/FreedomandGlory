using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace UI
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class TextUpdater : MonoBehaviour
    {
        #region Fields

        private TextMeshProUGUI text;

        #endregion

        #region Methods

        #region Unity Life Cycle

        private void Awake()
        {
            text = GetComponent<TextMeshProUGUI>();
        }

        #endregion

        public void SetText(float _progress)
        {
            text.SetText($"{(_progress * 100f).ToString("N2")}%");
        }

        #endregion
    }
}
