using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Cinemachine;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


namespace ScriptableObjects
{
    public class StaminaTask : MonoBehaviour
    {
        #region Champs
        [Header("Images Informations")]
        [SerializeField] Tools.Task _task;
        [SerializeField] GameObject _staminaWheel;
        [SerializeField] Image _greenWheel;
        [SerializeField] Image _redWheel;
        [Header("Endurance Informations")]
        [SerializeField] float _maxStamina;
        /*[SerializeField] float _upStamina;
        [SerializeField] float _downStamina;*/
        [SerializeField] float _decal;
        [Header("Coroutines Informations")]
        [SerializeField] Managers.CoroutinesStates _coroutines;
        //[SerializeField] float _coroutineTime;
        //Private
        float _bonus;
        float _stamina;
        bool _staminaExhausted;
        Coroutine _wheelCoroutine;
        Collision _collision;

        public float Stamina { get => _stamina; set => _stamina = value; }
        //public float CoroutineTime { get => _coroutineTime; set => _coroutineTime = value; }
        public bool StaminaExhausted { get => _staminaExhausted; set => _staminaExhausted = value; }
        public GameObject StaminaWheel { get => _staminaWheel; set => _staminaWheel = value; }
        #endregion
        #region Default Informations
        #endregion
        #region Unity LifeCycle
        void Update()
        {
            if (_task.Stage == Tools.ETaskStage.SETUP)
            {
                _stamina = 0f;
                _maxStamina = _task.Timer;
                Debug.Log("Stamina wheel timer "+_maxStamina);
                _staminaWheel.SetActive(true);
                _task.Stage = Tools.ETaskStage.IN_PROGRESS;
            }
            else if (_task.Stage == Tools.ETaskStage.IN_PROGRESS)
            {
                UsingStamina(1);
            }    
            else if (_task.Stage == Tools.ETaskStage.ENDING)
            {
                _staminaWheel.SetActive(false);
                _task.Stage = Tools.ETaskStage.IDLE;
            }
            
        }
        #endregion
        #region Methods
        public void UsingStamina(float bonus)
        {
            _bonus = bonus;
            if (_stamina < _maxStamina)
            {
                _stamina += Time.deltaTime;
                _redWheel.fillAmount = _stamina / _maxStamina + _decal;

                if (_stamina >= _maxStamina)
                {
                    //_wheelCoroutine = _coroutines.StartCoroutine(_coroutines.WheelCoroutine(this, collision));
                    _staminaExhausted = false;
                    _greenWheel.enabled = true;
                }
            }
            _greenWheel.fillAmount = _stamina / _maxStamina;
        }
        /*public void UsedStamina()
        {
            _staminaWheel.SetActive(true);

            if (_stamina > 0)
            {
                //_stamina -= _downStamina * Time.deltaTime;
                _stamina -= _downStamina * Time.deltaTime;
            }
            else
            {
                _staminaExhausted = true;
                _greenWheel.enabled = false;
            }
            _redWheel.fillAmount = _stamina / _maxStamina + _decal;
        }*/
        #endregion
    }
}