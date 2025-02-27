using Stat;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;


namespace Health
{
    public class BoatHealth : MonoBehaviour
    {
        // INSPECTOR NOT PUBLIC
        [SerializeField] private ShipStat _scriptableBoat;
        [SerializeField] private GameObject _healthBar;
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
        public ShipStat ScriptableBoat { get => _scriptableBoat; set => _scriptableBoat = value; }

        private void Awake()
        {  
        }

        private void Start()
        {
            if (_ennemy)
            {
                _scriptableBoat.CurrentHealth = _scriptableBoat.MaxHealth;
            }
            _health = _healthBar.GetComponent<Image>();
            _health.fillAmount = 1;
            UpdateHealthBar();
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
                _health.fillAmount = _scriptableBoat.CurrentHealth / _scriptableBoat.MaxHealth;
            }
            else
            {
                _health.fillAmount = 0f;
            }
        }
    }
}
