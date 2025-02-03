using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Cinemachine;
using UnityEngine;
using Managers;
using interactable;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Linq;


namespace Tools
{
    public class FireTask : MonoBehaviour, ITaskable
    {
        #region Champs
        //INSPECTOR
        [SerializeField] CoroutinesStates _coroutines;
        [SerializeField] Health.BoatHealth _boatHealth;
        [SerializeField] List<FireTask> _neighbours = new List<FireTask>();
        [SerializeField] Vector2 _cooldownRange; //Time until propagation
        //PRIVATES
        UnityEvent _stopFireEvent = new UnityEvent();
        float _cooldown = 0f;
        float _maxCooldown = 0f;
        bool _isOnFire = false;
        System.Random _random = new System.Random();

        //PUBLICS
        public bool IsOnFire { get => _isOnFire; set => _isOnFire = value; }
        #endregion
        #region Unity Life Cycle
        private void Start() 
        {
            _stopFireEvent.AddListener(StopFire);
        }
        private void Update() 
        {
            if (IsOnFire)
            {
                _boatHealth.TakeDamage(5f * Time.deltaTime);
                
                _cooldown += Time.deltaTime;
                // Propagate fire
                if (_cooldown >= _maxCooldown)
                {
                    _cooldown = 0f;
                    // Search for a neighbours whose fire didn't start yet
                    IEnumerable<int> validNeighboursEnum = Enumerable
                        .Range(0,_neighbours.Count)
                        .Where(i =>_neighbours[i].gameObject.activeSelf == false);
                    
                    int[] validNeighbours = validNeighboursEnum.ToArray();

                    if (validNeighbours.Count() > 0)
                    {
                        int n = validNeighbours[_random.Next(validNeighbours.Count())];
                        _neighbours[n].StartFire();
                    }
                }
            }
        }
        #endregion
        #region Methods
        public void StartFire()
        {
            gameObject.SetActive(true);
            IsOnFire = true;
            _cooldown = 0f;
            _maxCooldown = _random.Next((int)_cooldownRange.x, (int)_cooldownRange.y);
        }
        public void StopFire()
        {
            IsOnFire = false;
            gameObject.SetActive(false);
        }
        public void PerformTask(Task task)
        {
            StartCoroutine(_coroutines.FireCoroutine(_stopFireEvent, task));
        }
        #endregion
        #region Coroutines
        #endregion
    }
}