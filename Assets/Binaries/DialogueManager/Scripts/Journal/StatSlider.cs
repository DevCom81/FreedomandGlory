using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MyNameSpace
{
    [RequireComponent(typeof(Slider))]
    public class StatSlider : MonoBehaviour
    {
        [SerializeField] private float _okLimit = 50;
        [SerializeField] private float _badLimit = 10;
        [SerializeField] private Color _goodColor;
        [SerializeField] private Color _okColor;
        [SerializeField] private Color _badColor;
        [SerializeField] private Image _fillImage;
        [SerializeField] private Sprite _goodImage;
        [SerializeField] private Sprite _okImage;
        [SerializeField] private Sprite _badImage;
        [SerializeField] private Image _iconeImage;

        public void ChangeValue(float value)
        {
            Slider slider = gameObject.GetComponent<Slider>();
            slider.value = value;
            if (value < _badLimit)
            {
                _fillImage.color = _badColor;
                _iconeImage.sprite = _badImage;
            }
            else if (value < _okLimit)
            {
                _fillImage.color = _okColor;
                _iconeImage.sprite = _okImage;
            }
            else
            {
                _fillImage.color = _goodColor;
                _iconeImage.sprite = _goodImage;
            }
        }
    }
}
