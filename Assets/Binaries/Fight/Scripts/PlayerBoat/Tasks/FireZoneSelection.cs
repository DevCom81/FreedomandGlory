using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Cinemachine;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Weapons;
using Managers;
using Stat;
using interactable;


namespace Tools
{
    public class FireZoneSelection : MonoBehaviour, ITaskable
    {
        #region Champs
        //INSPECTOR
        [Header("Action Map")]
        [SerializeField] InputActionReference _action;
        [Header("Fire Informations")]
        //[SerializeField] List<LoadingCannon> _loadingCannons;
        //[SerializeField] LayerMask _layerMask;
        [SerializeField] ShipStat _shipStatScriptable;
        [SerializeField] Combat_Cam_Change _changeCamera;
        [SerializeField] CoroutinesStates _coroutines;
        //[SerializeField] Transform _aimCursor; // AIM CURSOR POINT
        [Header("Fire Spawners")]
        [SerializeField] List<GameObject> _fireSpawners;
        [Header("Bullet")]
        [SerializeField] BulletDirection _bulletPrefab;
        [Header("Event")]
        [SerializeField] UnityEvent _event;
        [Header("Accuracy Settings")]
        [SerializeField][Range(0f, 1f)] float _accuracy;
        [SerializeField] float _offsetModifier;

        //PRIVATES
        Task _task;
        Transform _aimCursor; // AIM CURSOR POINT
        Coroutine _shootRoutine;
        Coroutine _reload;
        Coroutine _returnPlayer;
        Transform _spawner;
        int _currentAmmo;
        int _maxAmmos;
        bool _isready;
        bool _modeEasy;
        bool _isFire;
        float _targetHeight;
        float _targetWidth;
        float _targetDepth;
        //PUBLICS
        public BulletDirection BulletPrefab { get => _bulletPrefab; set => _bulletPrefab = value; }
        public Transform Spawner { get => _spawner; set => _spawner = value; }
        public Transform AimCursor { get => _aimCursor; set => _aimCursor = value; }
        public ShipStat ShipStatScriptable { get => _shipStatScriptable; set => _shipStatScriptable = value; }
        public Combat_Cam_Change ChangeCamera { get => _changeCamera; set => _changeCamera = value; }
        public Task Task { get => _task; set => _task = value; }
        public float TargetHeight { get => _targetHeight; set => _targetHeight = value; }
        public float TargetWidth { get => _targetWidth; set => _targetWidth = value; }
        public float TargetDepth { get => _targetDepth; set => _targetDepth = value; }
        public bool Isready { get => _isready; set => _isready = value; }
        public float Accuracy { get => _accuracy; set { _accuracy = value; _shipStatScriptable.Accuracy = value; } }
        public float OffsetModifier { get => _offsetModifier; }

        public Canvas canvas;  // Le canvas que vous souhaitez déplacer
        public TextMeshProUGUI tagDisplayText;  // Le texte UI (TMP) pour afficher le tag
        public LayerMask layerMask;  // Le layerMask pour le Raycast
        #endregion
        #region Default Informations
        #endregion
        #region Unity LifeCycle
        // Start is called before the first frame update
        void Start()
        {
            _modeEasy = true;
            _currentAmmo = _shipStatScriptable.CurrentAmmos;
            _maxAmmos = _shipStatScriptable.MaxFireAmmos;
            _accuracy = _shipStatScriptable.Accuracy;
        }

        // Update is called once per frame
        void Update()
        {
            if (_isready)
            {
                Aim();
            }
            else
            {
                return;
            }
        }
        #endregion
        #region Methods
        public void UseAmmo() 
        {
            _currentAmmo--;
            _shipStatScriptable.CurrentAmmos = _currentAmmo;
            ShootStop();
            _isready = false;
            _returnPlayer = StartCoroutine(_coroutines.ReturnPlayerCameraCoroutine(this, _task));
        }

        public void ReloadAmmo()
        {
            //if (_currentAmmo > 0)
            if (_currentAmmo > 0 && _task.CrewMember.BulletInArms == true)
            {
                _task.Stage = ETaskStage.SETUP;
                _reload = StartCoroutine(_coroutines.ReloadingCoroutine(this, _task));
            }
            else
            {
                Debug.Log("This character have no Ammos !!");
            }
}

        public void ShootStart(Transform aimCursor)
        {
            if (_shootRoutine != null) return;

            _event.Invoke();
            _shootRoutine = StartCoroutine(_coroutines.ShootCoroutine(this, aimCursor));
            UseAmmo();
        }

        public void ShootStop()
        {
            if (_shootRoutine == null) return;
            StopCoroutine(_shootRoutine);
            _shootRoutine = null;
        }

        public void Aim()
        {
            // Obtenir la position de la souris ou du toucher
            // Get touch ou mouse position
            Vector3 mousePosition = Input.mousePosition;

            // Convertir la position de l'écran en rayon dans le monde 3D
            // Convert positoin to ray in the 3D world
            Ray ray = Camera.main.ScreenPointToRay(mousePosition);
            RaycastHit hit;

            // Effectuer le raycast
            // do the RayCast
            if (Physics.Raycast(ray, out hit, Mathf.Infinity, layerMask))
            {

                if (_modeEasy)
                {
                    // Déplacer le canvas à la position du hit
                    canvas.transform.position = hit.point;

                    // Afficher le tag du GameObject touché
                    tagDisplayText.text = "Tag: " + hit.collider.name;
                }

                if (hit.collider != null)
                {
                    GameObject hitObject = hit.collider.gameObject;
                    Collider collider = hit.collider;
                    _isFire = _action.action.WasPerformedThisFrame();
                    if (_isFire)
                    {
                        for (int i = 0; i < _fireSpawners.Count; i++)
                        {
                            bool isActive = _fireSpawners[i].activeSelf;
                            if (isActive == true)
                            {
                                if (collider is BoxCollider boxCollider)
                                {
                                    // Si le collider est un BoxCollider, obtenir les dimensions
                                    Vector3 size = boxCollider.size;
                                    _targetHeight = size.y; // height (axe Y)
                                    _targetWidth = size.z; // width (axe Z)
                                    _targetDepth = size.x; // width (axe X)
                                }

                                _aimCursor = hit.transform;
                                _spawner = _fireSpawners[i].transform;
                                ShootStart(_aimCursor);
                                //_task.CrewMember.Ammo = 0;  ---> En attente de la variable du crewmember
                                
                                //foreach (var cannonLoadBar in _loadingCannons)
                                //{
                                //    if (cannonLoadBar.tag == _spawners[i].tag)
                                //    {
                                //        cannonLoadBar.Current = 0f;
                                //    }
                                //}
                            }
                        }
                    }  
                    else
                    {
                        ShootStop();
                    }
                }
            }
        }

        public void PerformTask(Task task)
        {
            _task = task;
            ReloadAmmo();
        }
        #endregion
        #region Coroutines
        #endregion
    }
}