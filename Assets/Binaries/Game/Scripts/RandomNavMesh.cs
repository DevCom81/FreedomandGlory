using UnityEngine;
using UnityEngine.AI;
using Unity.AI.Navigation;


namespace StateMachine
{
    public class RandomNavMesh : MonoBehaviour
    {
        #region Champs
        //INSPECTOR
        [SerializeField] GameObject _parent;
        [SerializeField] Animator _animator;
        //[SerializeField] float _minMovementInterval; // Minimum time interval between each move Not used atm
        //[SerializeField] float _maxMovementInterval; // Maximum time interval between each move Not used atm
        [SerializeField] float _minRadius; // Minimal movement ray
        [SerializeField] float _maxRadius; // Maximal movement ray
        //PRIVATES
        private NavMeshAgent _navMeshAgent;
        private float nextMovementTime;
        public bool _inTask;
        float _speed;
        //PUBLICS
        public NavMeshAgent NavMeshAgentVar { get => _navMeshAgent; set => _navMeshAgent = value; }
        public float MinRadius { get => _minRadius; set => _minRadius = value; }
        public float MaxRadius { get => _maxRadius; set => _maxRadius = value; }
        public float Speed { get => _speed; set => _speed = value; }
        public bool InTask { get => _inTask; set => _inTask = value; }
        #endregion
        #region Default Informations
        void Reset()
        {
            // These variables aren't used anywhere, uncomment when needed
            //_minMovementInterval = 1f;
            //_maxMovementInterval = 5f;
            _minRadius = 2f;
            _maxRadius = 10f;
            _inTask = false;
        }
        #endregion
        #region Unity LifeCycle
        // Start is called before the first frame update
        void Start()
        {
            _navMeshAgent = GetComponentInParent<NavMeshAgent>();
            //nextMovementTime = Time.time + Random.Range(_minMovementInterval, _maxMovementInterval); // start random time
            //MoveToRandomPosition(_minRadius, _maxRadius); // Move character to random position at starts;
        }

        // Update is called once per frame
        //void Update()
        //{
        //    if (_inTask == true)
        //    {
        //        StopMovement();
        //    }
        //    else
        //    {
        //        MoveToRandomPosition(_minRadius, _maxRadius);
        //        //if (Time.time >= nextMovementTime)
        //        //{
        //        //    nextMovementTime = Time.time + Random.Range(_minMovementInterval, _maxMovementInterval); // new random time
        //        //    MoveToRandomPosition(_minRadius, _maxRadius);
        //        //}
        //    }

        //    UpdateAnimator();
        //}
        #endregion
        #region Methods
        public void MoveToRandomPosition(float minRadius, float maxRadius)
        {
            minRadius = _minRadius;
            maxRadius = _maxRadius;
            Vector3 randomDirection = Random.insideUnitSphere * Random.Range(_minRadius, _maxRadius);
            randomDirection += transform.position;
            NavMeshHit hit;
            if (NavMesh.SamplePosition(randomDirection, out hit, _maxRadius, NavMesh.AllAreas))
            {
                _navMeshAgent.SetDestination(hit.position);
                _parent.transform.LookAt(hit.position); // Character look at destination position
            }

            UpdateAnimator();
        }

        private void StopMovement()
        {
            _navMeshAgent.isStopped = true; // Stop the NavMeshAgent
            _navMeshAgent.ResetPath(); // Clear the current path
        }

        private void UpdateAnimator()
        {
            _speed = _navMeshAgent.velocity.magnitude;
            _animator.SetFloat("Speed", _speed);
        }
        #endregion
    }
}