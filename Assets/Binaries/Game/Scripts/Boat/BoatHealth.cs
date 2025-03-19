using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using Boat;
using UI;


namespace Boat
{
    public class BoatHealth : MonoBehaviour
    {
        // INSPECTOR NOT PUBLIC
        [SerializeField] private BoatStats boatStats;
        [SerializeField] private GameObject _healthBar;
        [SerializeField] UnityEvent _restoreEvent;
        [SerializeField] UnityEvent _damageEvent;
        //[SerializeField] UnityEvent _deathEvent;
        [SerializeField] bool _ennemy;
        // PRIVATE
        [SerializeField] private ProgressBar hpBar;

        // PUBLIC
        public BoatStats ScriptableBoat { get => boatStats; set => boatStats = value; }

        private void Awake()
        {
        }

        private void Start()
        {
            if (_ennemy)
            {
                boatStats.CurrentHealth = boatStats.MaxHealth;
            }
            hpBar.SetFixedProgress(boatStats.CurrentHealth / boatStats.MaxHealth);

        }

        public void TakeDamage(float amount)
        {
            boatStats.CurrentHealth -= amount;
            _damageEvent.Invoke();
            hpBar.SetFixedProgress(boatStats.CurrentHealth / boatStats.MaxHealth);

        }

        public void RestoreDamage(float amount)
        {
            boatStats.CurrentHealth += amount;
            if (boatStats.CurrentHealth > boatStats.MaxHealth)
            {
                boatStats.CurrentHealth = boatStats.MaxHealth;
                _restoreEvent.Invoke();
            }
        }
    }
}