using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Cinemachine;
using UnityEngine;
using Weapons;
using Managers;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Tools;

namespace Managers_Legacy
{
    public class Calculating : MonoBehaviour
    {
        #region Champs
        //INSPECTOR
        [Header("COMPONENTS")]
        [SerializeField] BulletDirection _bulletDirection;
        [SerializeField] CoroutinesStates _coroutinesStates;
        [SerializeField] float _coroutineTime;
        [SerializeField] float _xpMultiplier;
        //PRIVATES
        EnterToTask _enterToTask;
        Coroutine _coroutine;
        //PUBLICS
        public BulletDirection BulletDirection { get => _bulletDirection; set => _bulletDirection = value; }
        #endregion
        #region Default Informations
        #endregion
        #region Unity LifeCycle
        // Start is called before the first frame update
        // Update is called once per frame
        // FixUpdate
        #endregion
        #region Methods

        public void DamageCalculating(string objectName, float xp)
        {
            switch (objectName)
            {
                case "Side_starboard":
                    HandleCannonDamage(xp);
                    break;
                case "Side_Port":
                    HandleCannonDamage(xp);
                    break;
                case "Reload":
                    HandleCannonReloading();
                    break;
                case "Mast":
                    HandleShipSpeed(xp);
                    break;
                case "WheelBar":
                    HandleShipNavigation(xp);
                    break;
                default:
                    HandleDefaultExperience(xp); // Passer uniquement l'XP ici
                    break;
            }
        }

        private void HandleCannonDamage(float xp)
        {
            // Your logic for Cannon damage to BulletDirection
            _bulletDirection.Damage *= xp;
            _coroutine = StartCoroutine(_coroutinesStates.CannonCoroutine(_bulletDirection, _coroutineTime));
        }

        private void HandleCannonReloading()
        {
            // Your logic for Cannon Reloading to 
            Debug.Log("Set Cannon raloadind: " + 0);
        }

        private void HandleShipSpeed(float xp)
        {
            //// Improve the precision of the X or Z axis by 10%
            //GameObject tempDirectionObject = new GameObject("TempDirection");
            //tempDirectionObject.transform.position = _bulletDirection.transform.position;
            ////tempDirectionObject.transform.rotation = _bulletDirection.transform.rotation;

            //Vector3 newPosition = tempDirectionObject.transform.position + _bulletDirection.transform.forward;
            //newPosition.x *= 1.1f; // Increase the X axis precision by 10%
            //tempDirectionObject.transform.position = newPosition;

            //_bulletDirection.SetDirection(tempDirectionObject.transform);
            //Destroy(tempDirectionObject);
            //Debug.Log("Ship speed precision improved by 10% with XP: " + xp);
        }

        private void HandleShipNavigation(float xp)
        {
            //// Improve the precision of the Y axis by 10%
            //GameObject tempDirectionObject = new GameObject("TempDirection");
            //tempDirectionObject.transform.position = _bulletDirection.transform.position;
            //tempDirectionObject.transform.rotation = _bulletDirection.transform.rotation;

            //Vector3 newPosition = tempDirectionObject.transform.position + _bulletDirection.transform.forward; 
            //newPosition.y *= 1.1f; // Increase the Y axis precision by 10%
            //tempDirectionObject.transform.position = newPosition;

            //_bulletDirection.SetDirection(tempDirectionObject.transform);
            //Destroy(tempDirectionObject);
            //Debug.Log("Ship navigation precision improved by 10% with XP: " + xp);
        }

        private void HandleDefaultExperience(float xp)
        {
            if (_enterToTask.Hapiness < _enterToTask.HapinessMin)
            {
                _xpMultiplier = 0.5f; // XP reduite
            }
            else if (_enterToTask.Hapiness >= _enterToTask.HapinessMin && _enterToTask.Hapiness < _enterToTask.HapinessMed)
            {
                _xpMultiplier = 1.0f; // XP normale
            }
            else if (_enterToTask.Hapiness >= _enterToTask.HapinessMed && _enterToTask.Hapiness < _enterToTask.HapinessMax)
            {
                _xpMultiplier = 1.25f; // XP augmentee
            }
            else
            {
                _xpMultiplier = 1.50f; // XP maximum
            }

            float adjustedXP = Mathf.CeilToInt(xp * _xpMultiplier); // Calculer l'XP ajust�e
            Debug.Log($"Default damage with XP: {adjustedXP}");
        }
        #endregion
        #region Coroutines
        #endregion
    }
}
