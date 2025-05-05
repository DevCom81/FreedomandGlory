using Boat.Data;
using UnityEngine;
using UnityEngine.Events;

namespace Boat
{


    [CreateAssetMenu(fileName = "BoatStats", menuName = "ScriptableObjects/Boat/Stats")]
    public class BoatStats : ScriptableObject
    {
        #region Fields

        [SerializeField] private BoatStatsData boatStat = new BoatStatsData();

        #endregion

        #region Properties

        #region Getter / Setter

        public float Accuracy { get { return boatStat.Accuracy; } }

        public float Swiftness { get { return boatStat.Swiftness; } }

        public BoatStatsData BoatStatsData { get { return boatStat; } set { boatStat = value; } }

        public BoatPartsData BoatPartsData { get { return boatStat.boatPartsData; } }

        #region Health

        public float CurrentHealth { get => boatStat.currentHealth; set => boatStat.currentHealth = value; }

        public float MaxHealth { get => boatStat.maxHealth; set => boatStat.maxHealth = value; }

        #endregion

        #region Ammo
        public int CurrentAmmos { get => boatStat.currentAmmos; set => boatStat.currentAmmos = value; }

        public int MaxAmmos { get => boatStat.maxAmmos; set => boatStat.maxAmmos = value; }

        public int AmmunitionStorage { get => boatStat.ammunitionStorage; set => boatStat.ammunitionStorage = value; }

        public float FireRate { get => boatStat.fireRate; set => boatStat.fireRate = value; }

        #endregion

        #endregion

        public bool IsHpLeft { get { return boatStat.currentHealth > 0f; } }

        public bool IsAmmoLeft { get { return boatStat.currentAmmos > 0; } }

        #endregion

        #region Events

        private UnityEvent<int> OnAmmoChanged = new UnityEvent<int>();
        private UnityEvent<float> OnHPChanged = new UnityEvent<float>();
        private UnityEvent OnNoHPLeft = new UnityEvent();

        #endregion

        #region Methods

        #region Unity Life Cycle

        private void OnValidate()
        {
            boatStat.OnValidate();
        }

        #endregion

        #region Events

        public void AddListenerHP(UnityAction<float> _action)
        {
            OnHPChanged.AddListener(_action);
        }
        public void AddListenersHP(UnityAction<float>[] _actions)
        {
            foreach (UnityAction<float> action in _actions)
            {
                OnHPChanged.AddListener(action);
            }
        }

        public void AddListenerNoHPLeft(UnityAction _action)
        {
            OnNoHPLeft.AddListener(_action);
        }
        public void AddListenersNoHPLeft(UnityAction[] _actions)
        {
            foreach (UnityAction action in _actions)
            {
                OnNoHPLeft.AddListener(action);
            }
        }

        public void AddListenerAmmo(UnityAction<int> _action)
        {
            OnAmmoChanged.AddListener(_action);
        }

        public void AddListenersAmmo(UnityAction<int>[] _actions)
        {
            foreach (UnityAction<int> action in _actions)
            {
                OnAmmoChanged.AddListener(action);
            }
        }

        #endregion

        #region Actions

        public void UseAmmo()
        {
            if (boatStat.currentAmmos <= 0) return;
            boatStat.currentAmmos--;

            OnAmmoChanged?.Invoke(boatStat.currentAmmos);
        }

        public void AddHealth(float _health)
        {
            boatStat.currentHealth += _health;
        }

        public void TakeDamage(float _damage)
        {
            boatStat.currentHealth -= _damage;
            OnHPChanged?.Invoke(boatStat.currentHealth);

            if (!IsHpLeft) OnNoHPLeft?.Invoke();
        }

        public void RepairBoat(float _repairPoints)
        {
            boatStat.currentHealth += _repairPoints;
            OnHPChanged?.Invoke(boatStat.currentHealth);
        }

        #endregion



        #endregion
    }
}
