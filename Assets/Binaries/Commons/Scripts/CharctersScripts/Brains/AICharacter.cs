using UnityEngine;


namespace StateMachine
{
    public class AICharacter : MonoBehaviour
    {
        #region Champs
        //INSPECTOR
        [Header("Enemy Target")]
        [SerializeField] Transform _target;
        [Header("seek distance")]
        [SerializeField] float _chaseRange;
        [Header("attack")]
        [SerializeField, Range(1f, 5f)] float _attackRange;
        [SerializeField] float _attackRepeatTime;
        [Header("Dammages")]
        //[SerializeField] int _damage;
        [Header("Coroutines")]
        [SerializeField] Coroutine _gameCoroutines;
        //[SerializeField] DissolveController _Dissolver;
        [Header("Animations States")]
        [SerializeField] Animator _animator;
        //PRIVATES
        EnemyState _currentState;
        private Vector3 _enemyStartPosition;
        private Vector3 _position;
        private UnityEngine.AI.NavMeshAgent _agent;
        private Coroutine _dieCoroutine;
        private float _distance; // distance between Player - Enemy
        private float _attackTime;
        bool _pong;
        //PUBLICS
        public EnemyState CurrentState { get => _currentState; set => _currentState = value; }
        #endregion
        #region Enumerator
        public enum EnemyState
        {
            IDLE,
            CHASE,
            ATTACK,
            DEATH
        }
        #endregion
        #region Default Informations
        void Reset()
        {
            _chaseRange = 10;
            _attackRange = 2.2f;
            _attackRepeatTime = 1f;
            // These variables aren't used anywhere, uncomment when needed
            //_damage = 1;
        }
        #endregion
        #region Unity LifeCycle
        // Start is called before the first frame update
        void Start()
        {
            _enemyStartPosition = transform.position;
            _agent = gameObject.GetComponentInParent<UnityEngine.AI.NavMeshAgent>();
            _attackTime = Time.time;
        }

        // Update is called once per frame
        void Update()
        {
            //// seeking player
            //_target = GameObject.Find("Player").transform;
            // calculating distance between player - enemy
            _position = transform.position;
            _distance = Vector3.Distance(_target.position, transform.position);
            OnStateUpdate();
        }
        #endregion
        #region Methods
        #endregion
        #region StatesMachine
        void OnStateEnter()
        {
            switch (_currentState)
            {
                case EnemyState.IDLE:
                    if (_position != _enemyStartPosition)
                    {
                        _animator.SetBool("ISWALKING", true);
                    }
                    else
                    {
                        _animator.SetInteger("IdleIndex", Random.Range(0, 4));
                    }
                    break;
                case EnemyState.CHASE:
                    if (_position != _enemyStartPosition)
                    {
                        _animator.SetBool("ISWALKING", true);
                    }
                    break;
                case EnemyState.ATTACK:
                    _animator.SetBool("ISFIGHTING", true);
                    _animator.SetInteger("AttacksIndex", Random.Range(0, 4));
                    break;
                case EnemyState.DEATH:
                    _animator.SetBool("ISDEAD", true);
                    _animator.SetInteger("DieIndex", Random.Range(0, 3));
                    break;
                default:
                    break;
            }
        }
        void OnStateUpdate()
        {
            switch (_currentState)
            {
                case EnemyState.IDLE: //Base statement
                    // When the enemy is close but not close enough to attack
                    if (_distance < _chaseRange && _distance > _attackRange)
                    {
                        TransitionToState(EnemyState.CHASE);
                    }
                    else if (_distance < _attackRange) // when the enemy is to close
                    {
                        TransitionToState(EnemyState.ATTACK);
                    }
                    break;
                case EnemyState.CHASE: // State Start to move and make interactions
                    if (_distance > _chaseRange)
                    {
                        TransitionToState(EnemyState.IDLE);
                    }
                    else if (_distance < _attackRange)
                    {
                        TransitionToState(EnemyState.ATTACK);
                    }
                    _agent.destination = _target.position;
                    break;
                case EnemyState.ATTACK:
                    if (_distance > _chaseRange)
                    {
                        TransitionToState(EnemyState.IDLE);
                    }
                    else if (_distance < _chaseRange && _distance > _attackRange)
                    {
                        TransitionToState(EnemyState.CHASE);
                    }

                    // prevents the enemy from crossing the player
                    _agent.destination = transform.position;
                    //if character not die
                    if (Time.time > _attackTime)
                    {
                        //_target.GetComponent<Managers.Health>().TakeDamage(_damage);
                        _attackTime = Time.time + _attackRepeatTime;
                    }
                    break;
                case EnemyState.DEATH:
                    //_waypoints.gameObject.SetActive(false);
                    //_dieCoroutine = StartCoroutine(_gameCoroutines.IsDiying(_Dissolver));
                    //_dieCoroutine = StartCoroutine(_Dissolver.IsDiying());
                    break;
                default:
                    break;
            }
        }

        void OnStateExit()
        {
            switch (_currentState)
            {
                case EnemyState.IDLE:
                    break;
                case EnemyState.CHASE:
                    _animator.SetBool("ISWALKING", false);
                    break;
                case EnemyState.ATTACK:
                    _animator.SetBool("ISFIGHTING", false);
                    break;
                case EnemyState.DEATH:
                    break;
                default:
                    break;
            }
        }
        public void TransitionToState(EnemyState nextState)
        {
            OnStateExit();
            _currentState = nextState;
            OnStateEnter();
        }
        #endregion
        #region Coroutines
        #endregion
    }
}

