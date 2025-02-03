using System.Collections.Generic;
using UnityEngine;
using Managers;
using UnityEngine.Events;
using System.Diagnostics;
using Debug = UnityEngine.Debug;

namespace Weapons
{
    public class EnemyFire : MonoBehaviour
    {
        #region Champs
        //INSPECTOR
        [Header("Bullet")]
        [Header("Fire Zones Informations")]
        [SerializeField] int _numberOfBullets;
        [Header("Cannon Settings")]
        [SerializeField] private GameObject _cannonBallPrefab; // Bullet prefab
        [SerializeField] private Transform _cannonMuzzle; // Fire Spawner position
        [SerializeField] private float _minShootInterval; // min time fire
        [SerializeField] private float _maxShootInterval; // max time fire
        [SerializeField] private float _reloadTimeMin; // time to reload
        [SerializeField] private float _reloadTimeMax; // time to reload
        [Header("Shooting Settings")]
        [SerializeField] private float _cannonForce; // Force de tir des boules de canon
        [Header("Events")]
        [SerializeField] UnityEvent _fireEvent;
        

        //PRIVATES
        bool _isReloading; // État de rechargement
        Coroutine _enemyFire;
        CoroutinesStates _coroutines;
        List<Collider> _damageZones = new List<Collider>();
        //PUBLICS
        public GameObject CannonBallPrefab { get => _cannonBallPrefab; set => _cannonBallPrefab = value; }
        public Transform CannonMuzzle { get => _cannonMuzzle; set => _cannonMuzzle = value; }
        public List<Collider> DamageZones { get => _damageZones; set => _damageZones = value; }
        public UnityEvent FireEvent { get => _fireEvent; set => _fireEvent = value; }
        public int NumberOfBullets { get => _numberOfBullets; set => _numberOfBullets = value; }
        public float MinShootInterval { get => _minShootInterval; set => _minShootInterval = value; }
        public float MaxShootInterval { get => _maxShootInterval; set => _maxShootInterval = value; }
        public float CannonForce { get => _cannonForce; set => _cannonForce = value; }
        public float ReloadTimeMax { get => _reloadTimeMax; set => _reloadTimeMax = value; }
        public float ReloadTimeMin { get => _reloadTimeMin; set => _reloadTimeMin = value; }
        public bool IsReloading { get => _isReloading; set => _isReloading = value; }
        #endregion
        #region Default Informations
        void Reset()
        {
            _minShootInterval = 1f;
            _maxShootInterval = 10f;
            _reloadTimeMin = 15f;
            _reloadTimeMax = 25f;
            _cannonForce = 10f;
        }
        #endregion
        #region Unity LifeCycle
        // Start is called before the first frame update

        void Awake()
        {
            _coroutines = FindFirstObjectByType<CoroutinesStates>();
            if (_coroutines == null){Debug.Log("No CoroutinesStates");}

            GameObject playerBoat = GameObject.Find("PlayerBoat");
            Transform damageZones = playerBoat.transform.Find("DamageZone");
            if (playerBoat == null){Debug.LogError("No PlayerBoat");return;}
            if (damageZones == null){Debug.LogError("No DamageZones");return;}

            foreach (Transform child in damageZones)
            {
                Collider childCollider = child.GetComponent<Collider>(); 
                if (childCollider != null)
                {
                    _damageZones.Add(childCollider);
                }   
            }
        }
        void Start()
        {
            _isReloading = false;
            if (_coroutines.ShootEnemyRoutine(this) != null)
            {
                _enemyFire = StartCoroutine(_coroutines.ShootEnemyRoutine(this));
            }  
        }

        // Update is called once per frame
        #endregion
        #region Methods
        public void ShootCannonBall(GameObject cannonBall, Vector3 targetPosition)
        {
            // Cuse force & direction
            Vector3 direction = (targetPosition - _cannonMuzzle.position).normalized;
            Rigidbody rb = cannonBall.GetComponent<Rigidbody>();
            rb.AddForce(direction * _cannonForce, ForceMode.Impulse);
        }
        #endregion
        #region Coroutines
        #endregion
    }
}