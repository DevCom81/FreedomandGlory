using Stat;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UI;
using Boat;


namespace Health
{
    public class BoatHealth : MonoBehaviour
    {
        // INSPECTOR NOT PUBLIC
        [SerializeField] private BoatStats _scriptableBoat;
        [SerializeField] private ProgressBar _healthBar;
        [SerializeField] UnityEvent _restoreEvent;
        [SerializeField] UnityEvent _damageEvent;
        //[SerializeField] UnityEvent _deathEvent;
        [SerializeField] bool _ennemy;
        // PRIVATE
        private Image _health;
        private float _currentHealth;
        private float _maxHealth;

        // PUBLIC
        public float CurrentHealth { get => _currentHealth; set => _currentHealth = value; }
        public float MaxHealth { get => _maxHealth; set => _maxHealth = value; }
        public BoatStats ScriptableBoat { get => _scriptableBoat; set => _scriptableBoat = value; }

        private void Awake()
        {  
        }

        private void Start()
        {
            if (_ennemy)
            {
                _scriptableBoat.CurrentHealth = _scriptableBoat.MaxHealth;
            }
            _healthBar.SetFixedProgress(1f);
            _healthBar.DisplayProgressBar(true);
        }

        private void Update()
        {            
            UpdateHealthBar();
        }

        public void TakeDamage(float amount)
        {
            _scriptableBoat.CurrentHealth -= amount;
            _damageEvent.Invoke();

            //if (_scriptableBoat.CurrentHealth <= 0)
            //{
            //    _deathEvent.Invoke();
            //}
        }

        public void RestoreDamage(float amount)
        {
            _scriptableBoat.CurrentHealth += amount;
            if (_scriptableBoat.CurrentHealth > _scriptableBoat.MaxHealth)
            {
                _scriptableBoat.CurrentHealth = _scriptableBoat.MaxHealth;
                _restoreEvent.Invoke();
            }
        }
            
        private void UpdateHealthBar()
        {
            if (_scriptableBoat.CurrentHealth > 0f)
            {
                _healthBar.SetFixedProgress(_scriptableBoat.CurrentHealth / _scriptableBoat.MaxHealth);
            }
            else
            {
                _healthBar.SetFixedProgress(0f);
            }
        }
    }
}
