using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using Boat;
using UI;


namespace Boat
{
    public class BoatHealth : MonoBehaviour
    {
        #region Fields

        [SerializeField] private Boat boat; 

        [SerializeField] private ProgressBar hpBar;

        #endregion

        #region Properties

        // PUBLIC
        public BoatStats Stats { get => boat.Stats; set => boat.Stats = value; }

        #endregion

        #region Events

        [SerializeField] private UnityEvent _restoreEvent;
        [SerializeField] private UnityEvent _damageEvent;

        #endregion

        #region Methods

        #region Unity Life Cycle

        private void OnValidate()
        {
            boat = GetComponent<Boat>();
        }
        private void Awake()
        {
            boat = GetComponent<Boat>();
        }

        private void Start()
        {
            if (boat.IsBot)
            {
                Stats.CurrentHealth = Stats.MaxHealth;
            }
            hpBar.SetFixedProgress(Stats.CurrentHealth / Stats.MaxHealth);

        }

        #endregion

        #region Action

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

        #endregion

        #endregion
    }
}