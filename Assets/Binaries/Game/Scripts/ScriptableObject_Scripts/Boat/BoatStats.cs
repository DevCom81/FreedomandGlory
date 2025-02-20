using Boat.Equipment;
using Boat.Parts;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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

        #region Methods

        public void UseAmmo()
        {
            if(currentAmmos > 0)
            currentAmmos--;
        }

        public void TakeDamage(float _damage)
        {  
            currentHealth -= _damage;
        }

        public void RepairBoat(float _repairPoints)
        {
            currentHealth += _repairPoints;
        }

        #endregion
    }
}
