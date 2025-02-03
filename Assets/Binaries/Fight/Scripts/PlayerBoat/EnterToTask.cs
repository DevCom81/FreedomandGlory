using UnityEngine;
using UnityEngine.Events;
using ScriptableObjects;
using StateMachine;
using Managers;
using CrewManagement;
using Player;

namespace Tools
{
    public class EnterToTask : MonoBehaviour
    {
        #region Champs
        //INSPECTOR
        [Header("LayerMask Components")]
        [SerializeField] LayerMask _layerMask; // To verify what sort of GameObject for later
        [SerializeField] ERoleId _getRole;
        [Header("This Object TagList Components")]
        [Header("Stamina Objects Components")]
        [SerializeField] GameObject _staminaWheel;
        [SerializeField] StaminaTask _stamina;
        [SerializeField] CoroutinesStates _coroutines;
        [Header("Events Exit Components")]
        [SerializeField] UnityEvent _event;
        [Header("Hapiness jauge")]
        [SerializeField] float _hapinessMin;
        [SerializeField] float _hapinessMed;
        [SerializeField] float _hapinessMax;
        [Header("Hapiness Bonus")]
        [SerializeField] float _bonus;
        [Header("Informations Fields Components")]
        [SerializeField] float _xp;
        //PRIVATES
        Coroutine _xpCoroutine, _collider, _navMesh;
        Calculating _calculate;
        GameObject _gameObject;
        Collider _collide;
        Collider _unitCollider;
        RTSPlayerController _rtsController;
        CrewMemberComponent _crewMemberscriptable;
        UnitSelectionManager _unitSelectionManager;
        Role _role;
        float _hapiness;
        string _name;
        string _tag;
        string _thisTag;
        //PUBLICS
        public Collider Collide { get => _collide; set => _collide = value; }
        public Collider UnitCollider { get => _unitCollider; set => _unitCollider = value; }
        public float HapinessMin { get => _hapinessMin; set => _hapinessMin = value; }
        public float HapinessMed { get => _hapinessMed;set => _hapinessMed = value; }
        public float HapinessMax { get => _hapinessMax; set => _hapinessMax = value; }
        public float Hapiness { get => _hapiness; set => _hapiness = value; }
        #endregion
        #region Enumerator
        #endregion
        #region Default Informations
        void Reset()
        {
            _xp = 10;
            _hapinessMin = 20f;
            _hapinessMed = 50f;
            _hapinessMax = 80f;
            _bonus = 2;
        }
        #endregion
        #region Unity LifeCycle
        // Start is called before the first frame update
        private void Start()
        {
            _unitSelectionManager = GameObject.Find("UnitSelectionManager").GetComponent<UnitSelectionManager>();
            _collide = gameObject.GetComponent<Collider>();
            SetColliderActive(true);
        }
        // Update is called once per frame
        #endregion
        #region Methods
        public void SetColliderActive(bool isActive)
        {
            _collide.enabled = isActive;
        }


        //public void ExecuteTask(Collider other)
        //public void OnTriggerEnter(Collider other)
        public void OnCollisionEnter(Collision other)
        {
            //foreach (var thisTag in _tagList.Tags) { _thisTag = thisTag; } // Get This Tag

            if (other == null) return;
            // Get required Components
            _gameObject = other.gameObject;
            
            _rtsController = _gameObject.GetComponentInChildren<RTSPlayerController>();
            _rtsController.StopMovement();
            _rtsController.UpdateAnimator(true);
            _crewMemberscriptable = _gameObject.GetComponentInChildren<CrewMemberComponent>();
            if (_crewMemberscriptable)
            {
                Second crewMember = _crewMemberscriptable._crewMemberScriptable as Second;
                _hapiness = crewMember.GetHappiness();
                _role = crewMember.GetRole();

                // test gameObject aqual This
                if (_role.Id == _getRole)
                {
                    // Activate Cannons & stamina
                    if (_hapiness < _hapinessMin)
                    {
                        _bonus = _bonus / 1.8f;
                        // Send to Wheel current stamina to start decount
                    }
                    else if (_hapiness > _hapinessMin && _hapiness < _hapinessMed)
                    {
                        _bonus = _bonus / 1.5f;
                    }
                    else if (_hapiness > _hapinessMed && _hapiness < _hapinessMax)
                    {
                        _bonus = _bonus * 1;
                    }
                    else
                    {
                        _bonus = _bonus * 2;
                    }

                    //_stamina.UsingStamina(other, _bonus);
                }
                else
                {
                    if (_hapiness < _hapinessMin)
                    {
                        _bonus = _bonus / 2;
                        // Send to Wheel current stamina to start decount    
                    }
                    else if (_hapiness > _hapinessMin && _hapiness < _hapinessMed)
                    {
                        _bonus = _bonus / 1.8f;

                    }
                    else if (_hapiness > _hapinessMed && _hapiness < _hapinessMax)
                    {
                        _bonus = _bonus / 1.5f;
                    }
                    else
                    {
                        _bonus = _bonus * 1;
                    }

                    //_stamina.UsingStamina(other, _bonus);
                }

                _staminaWheel.SetActive(true);
                //_stamina.UsingStamina(other, _bonus);
            }
            else
            {
                Debug.Log("no Component CrewMemberComponent");
            }
        }

        private void OnCollisionStay(Collision collision)
        {
            _unitSelectionManager.EnableUnitMovement(_gameObject, false);
            _unitCollider = collision.collider.GetComponent<Collider>();
            _unitCollider.enabled = false;
            _unitSelectionManager.TriggerSelectionIndicator(_gameObject, false, true);
        }

        public void OnCollisionExit(Collision collision)
        {
            // Get GObject informations && Calculating 
            _name = gameObject.name;
            _calculate = GameObject.Find("GameManager").GetComponentInChildren<Calculating>();

            if (_role.Id == _getRole)
            {
                _xp *= _bonus;
            }
            else
            {
                _xp /= _bonus;
                // Send to an other script _xp 
            }

            _calculate.DamageCalculating(_name, _xp);

            //Effects and reattribute variables
            _event.Invoke(); //use effects for finished task
            SetColliderActive(false);
            //_collider = _coroutines.StartCoroutine(_coroutines.ColliderCoroutine(this));

            //_gameObject = collision.collider.gameObject;
            _unitSelectionManager.TriggerSelectionIndicator(_gameObject, false, false); //Parameters GameObject, Bool selection, Bool Intask
            _rtsController = collision.collider.gameObject.GetComponentInChildren<RTSPlayerController>();
            _rtsController.UpdateAnimator(false);
            var randomNavMesh = collision.collider.gameObject.GetComponentInChildren<RandomNavMesh>();
            randomNavMesh.MoveToRandomPosition(1, 90);
        }
        #endregion
    }
}