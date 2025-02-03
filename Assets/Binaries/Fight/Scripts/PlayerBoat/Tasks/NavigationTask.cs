using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using interactable;
using Stat;

namespace MyNameSpace
{
    public class NavigationTask : MonoBehaviour, ITaskable
    {
        [SerializeField] private Slider _directionSlider;
        [SerializeField] private ShipStat _playerShip;

        private bool _isActive = false;

        private void Start()
        {
            if (_directionSlider != null)
            {
                _directionSlider.gameObject.SetActive(false);
            }
        }

        public void ActivateTask()
        {
            if (_directionSlider == null)
            {
                return;
            }

            _directionSlider.gameObject.SetActive(true);
            _directionSlider.minValue = -90f;
            _directionSlider.maxValue = 90f;
            _directionSlider.value = _playerShip.ZRotation;
            _directionSlider.onValueChanged.AddListener(OnDirectionSliderValueChanged);
            _isActive = true;
        }

        public void DeactivateTask()
        {
            if (_directionSlider == null)
            {
                return;
            }

            _directionSlider.onValueChanged.RemoveListener(OnDirectionSliderValueChanged);
            _directionSlider.gameObject.SetActive(false);
            _isActive = false;
        }

        public void OnDirectionSliderValueChanged(float value)
        {
            _playerShip.ZRotation = value;
        }

        public void PerformTask(Tools.Task task)
        {

        }
    }
}
