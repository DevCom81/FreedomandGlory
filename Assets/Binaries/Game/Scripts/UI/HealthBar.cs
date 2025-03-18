using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UI
{
    [RequireComponent(typeof(ProgressBar))]
    public class HealthBar : MonoBehaviour
    {
        #region Fields

        [SerializeField] private ProgressBar progressBar;
        private Color currentColor;

        [SerializeField] private Color highHPColor = Color.green;
        [SerializeField] private Color mediumHPColor = Color.yellow;
        [SerializeField] private Color lowHPColor = Color.red;

        [SerializeField, Range(0f, 1f)] private float ratioHighHP = 1f;
        [SerializeField, Range(0f, 1f)] private float ratioMediumHP = 0.5f;
        [SerializeField, Range(0f, 1f)] private float ratioLowHP = 0.3f;

        #endregion

        #region Methods

        #region Unity Life Cycle

        private void OnValidate()
        {
            progressBar = GetComponent<ProgressBar>();
        }

        private void Start()
        {
            progressBar.OnProgress.AddListener(OnHealthChanged);
        }

        #endregion

        public void OnHealthChanged(float _health)
        {
            if(_health > ratioMediumHP && _health <= ratioHighHP && currentColor != highHPColor)
            {
                ChangeColor(highHPColor);
            }
            else if(_health > ratioLowHP && _health <= ratioMediumHP && currentColor != mediumHPColor)
            {
                ChangeColor(mediumHPColor);
            }
            else if (_health >= 0f && _health <= ratioLowHP && currentColor != lowHPColor)
            {
                ChangeColor(lowHPColor);
            }
        }

        private void ChangeColor(Color _newColor)
        {
            progressBar.ProgressImage.color = _newColor;
            currentColor = _newColor;
        }

        #endregion
    }
}
