using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MyNameSpace
{
    [RequireComponent(typeof(Slider))]
    public class StatSlider : MonoBehaviour
    {
        [SerializeField] private float okLimit = 50;
        [SerializeField] private float badLimit = 10;
        [SerializeField] private Color goodColor;
        [SerializeField] private Color okColor;
        [SerializeField] private Color badColor;
        [SerializeField] private Image fillImage;
        [SerializeField] private Sprite goodImage;
        [SerializeField] private Sprite okImage;
        [SerializeField] private Sprite badImage;
        [SerializeField] private Image iconeImage;

        public float OkLimit { get => okLimit; set => okLimit = value; }
        public float BadLimit { get => badLimit; set => badLimit = value; }

        public void ChangeSliderMaximumValue(int _value)
        {
            Slider slider = gameObject.GetComponent<Slider>();
            slider.maxValue = _value;
        }
        public void ChangeValue(float _value)
        {
            Slider slider = gameObject.GetComponent<Slider>();
            slider.value = _value;
            if (_value < BadLimit)
            {
                fillImage.color = badColor;
                iconeImage.sprite = badImage;
            }
            else if (_value < OkLimit)
            {
                fillImage.color = okColor;
                iconeImage.sprite = okImage;
            }
            else
            {
                fillImage.color = goodColor;
                iconeImage.sprite = goodImage;
            }
        }
    }
}
