using Boat.Equipment;
using Boat.Parts;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Boat
{

    [CreateAssetMenu(fileName = "BoatStats", menuName = "ScriptableObjects/Boat/Stats")]
    public class BoatStats : ScriptableObject
    {
        #region Fields

        [Header("Health")]
        [SerializeField] private float currentHealth;
        [SerializeField] private float maxHealth;

        [Header("Ammos")]
        [SerializeField] private int currentAmmos;
        [SerializeField] private int maxAmmos;
        [SerializeField] private int ammunitionStorage;
        [SerializeField] private float fireRate;

        [Header("Cannons")]
        [SerializeField] private int maxCannonsNumber;
        [SerializeField] private List<Cannon> cannons;
        // Cannon ball

        [Header("Parts")]
        [SerializeField] private List<Mast> masts;
        // Hull

        [Header("Settings")]
        [SerializeField, Range(0f, 1f)] private float accuracy = 0f;

        #endregion

        #region Properties

        #region Getter / Setter

        public float Accuracy { get { return accuracy; } }

        #region Health
        public float CurrentHealth { get => currentHealth; set => currentHealth = value; }

        public float MaxHealth { get => maxHealth; set => maxHealth = value; }

        #endregion


        #region Ammo
        public int CurrentAmmos { get => currentAmmos; set => currentAmmos = value; }

        public int MaxAmmos { get => maxAmmos; set => maxAmmos = value; }

        public int AmmunitionStorage { get => ammunitionStorage; set => ammunitionStorage = value; }

        public float FireRate { get => fireRate; set => fireRate = value; }

        #endregion

        #endregion

        public bool IsHpLeft { get { return currentHealth > 0f; } }

        public bool IsAmmoLeft { get { return currentAmmos > 0; } }

        #endregion

        #region Events

        private UnityEvent<int> OnAmmoChanged = new UnityEvent<int>();
        private UnityEvent<float> OnHPChanged = new UnityEvent<float>();
        private UnityEvent OnNoHPLeft = new UnityEvent();

        #endregion

        #region Methods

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
            if (currentAmmos <= 0) return;
            currentAmmos--;

            OnAmmoChanged?.Invoke(currentAmmos);
        }

        public void TakeDamage(float _damage)
        {
            currentHealth -= _damage;
            OnHPChanged?.Invoke(currentHealth);

            if (!IsHpLeft) OnNoHPLeft?.Invoke();
        }

        public void RepairBoat(float _repairPoints)
        {
            currentHealth += _repairPoints;
            OnHPChanged?.Invoke(currentHealth);
        }

        #endregion

        #endregion
    }
}
