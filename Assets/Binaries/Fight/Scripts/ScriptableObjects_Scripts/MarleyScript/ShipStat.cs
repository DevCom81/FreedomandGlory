using System.Collections;
using System.Collections.Generic;
using MyNameSpace;
using UnityEngine;

namespace Stat
{
    [CreateAssetMenu(fileName = "Health", menuName = "ScriptableObjects/Boat")]
    public class ShipStat : ScriptableObject
    {
        #region Champs
        //INSPECTOR NOT PUBLIC
        [Header("Health")]
        [SerializeField] float _currentHealth;
        [SerializeField] float _maxHealth;
        [Header("Ammos")]
        [SerializeField] int _currentAmmos;
        [SerializeField] int _maxFireAmmos;
        [SerializeField] int _ammunitionStorage;
        [SerializeField] float _fireRate;
        [Header("Minimap")]
        [SerializeField] Vector3 _position;
        [SerializeField] float _speed;
        [SerializeField] float _zRotation;
        //PRIVATE
        //PUBLIC
        public float CurrentHealth { get => _currentHealth; set => _currentHealth = value; }
        public float MaxHealth { get => _maxHealth; set => _maxHealth = value; }
        public int CurrentAmmos { get => _currentAmmos; set => _currentAmmos = value; }
        public int MaxFireAmmos { get => _maxFireAmmos; set => _maxFireAmmos = value; }
        public int AmmunitionStorage { get => _ammunitionStorage; set => _ammunitionStorage = value; }
        public float FireRate { get => _fireRate; set => _fireRate = value; }
        public Vector3 Position { get => _position; set => _position = value; }
        public float Speed { get => _speed; set => _speed = value; }
        public float ZRotation { get => _zRotation; set => _zRotation = value; }

        public void AddHealth(int amount)
        {
            _currentHealth += amount;
            if (_currentHealth > _maxHealth)
                _currentHealth = _maxHealth;
            else if (_currentHealth < 0)
                _currentHealth = 0;
        }

        #endregion
        #region Spawners

        #endregion
    }
}
