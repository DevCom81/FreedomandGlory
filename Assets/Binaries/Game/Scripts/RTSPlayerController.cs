using UnityEngine;
using UnityEngine.AI;

namespace Player
{ 
    public class RTSPlayerController : MonoBehaviour
    {
        [SerializeField] LayerMask _ground;
        [SerializeField] GameObject _parent;
        [SerializeField] Animator _animator;
        [SerializeField] float _smooth = 5.0f; // Smooth rotation speed

        Camera _camera;
        NavMeshAgent _agent;
        float _speed;
        bool _inTask;

        void Start()
        {
            _camera = Camera.main;
            _agent = GetComponentInParent<NavMeshAgent>();
            _inTask = false;
        }

        void Update()
        {
            // Vérifie si l'agent est en mouvement, et oriente-le vers le prochain coin
            if (!_agent.isStopped && _agent.remainingDistance > _agent.stoppingDistance)
            {
                LookAtNextCorner();
            }

            UpdateAnimator(_inTask);
        }

        public void MoveTo(Vector3 destination)
        {
            _agent.SetDestination(destination); // Définir la destination
        }

        void LookAtNextCorner()
        {
            if (_agent.hasPath && _agent.path.corners.Length > 1)
            {
                Vector3 nextCorner = _agent.path.corners[1];
                Vector3 directionToLook = nextCorner - _parent.transform.position;
                directionToLook.y = 0; // Garde seulement la direction sur le plan XZ

                if (directionToLook != Vector3.zero)
                {
                    Quaternion targetRotation = Quaternion.LookRotation(directionToLook);
                    _parent.transform.rotation = Quaternion.Slerp(_parent.transform.rotation, targetRotation, Time.deltaTime * _smooth);
                }
            }
        }

        public void StopMovement()
        {
            _agent.isStopped = true;
            _agent.ResetPath();
        }

        public void UpdateAnimator(bool inTask)
        {
            _inTask = inTask;
            _speed = _agent.velocity.magnitude / _agent.speed; // Normaliser la vitesse
            _animator.SetFloat("Speed", _speed);
            _animator.SetBool("Task", _inTask);
         
        }
    }
}