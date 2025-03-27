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
        [SerializeField] private Boat boat;
        [SerializeField] private GameObject _healthBar;
        [SerializeField] UnityEvent _restoreEvent;
        [SerializeField] UnityEvent _damageEvent;
        //[SerializeField] UnityEvent _deathEvent;
        [SerializeField] bool _ennemy;
        // PRIVATE
        [SerializeField] private ProgressBar hpBar;

        // PUBLIC
        public BoatStats Stats { get => boat.Stats; set => boat.Stats = value; }

        private void OnValidate()
        {
            boat = GetComponent<Boat>();
        }
        private void Awake()
        {
        }

        private void Start()
        {
            if (_ennemy)
            {
                Stats.CurrentHealth = Stats.MaxHealth;
            }
            hpBar.SetFixedProgress(Stats.CurrentHealth / Stats.MaxHealth);

        }

        public void TakeDamage(float amount)
        {
            Stats.CurrentHealth -= amount;
            _damageEvent.Invoke();
            hpBar.SetFixedProgress(Stats.CurrentHealth / Stats.MaxHealth);

        }

        public void RestoreDamage(float amount)
        {
            Stats.CurrentHealth += amount;
            if (Stats.CurrentHealth > Stats.MaxHealth)
            {
                Stats.CurrentHealth = Stats.MaxHealth;
                _restoreEvent.Invoke();
            }
        }
    }
}