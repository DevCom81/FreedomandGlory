using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using interactable;
using Stat;

namespace MyNameSpace
{
    public class MastTask : MonoBehaviour, ITaskable
    {
        [SerializeField] private Slider _speedSlider;
        [SerializeField] private ShipStat _playerShip;

        private bool _isActive = false;

        private void Start()
        {
            if (_speedSlider != null)
            {
                _speedSlider.gameObject.SetActive(false);
            }
        }

        public void ActivateTask()
        {
            if (_speedSlider == null)
            {
                return;
            }

            _speedSlider.gameObject.SetActive(true);
            _speedSlider.minValue = 0f;
            _speedSlider.maxValue = 5f;
            _speedSlider.value = 2f;
            _speedSlider.value = _playerShip.Speed;
            _speedSlider.onValueChanged.AddListener(OnSpeedSliderValueChanged);
            _isActive = true;
        }

        public void DeactivateTask()
        {
            if (_speedSlider == null)
            {
                return;
            }

            _speedSlider.onValueChanged.RemoveListener(OnSpeedSliderValueChanged);
            _speedSlider.gameObject.SetActive(false);
            _isActive = false;
        }

        public void OnSpeedSliderValueChanged(float value)
        {
            _playerShip.Speed = value;
        }

        public void PerformTask(Tools.Task task)
        {

        }
    }
}