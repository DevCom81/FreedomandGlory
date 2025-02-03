using UnityEngine;
using UnityEngine.Events;
using Health;

namespace Weapons
{
    public class BulletDirection : MonoBehaviour
    {
        #region Champs
        //INSPECTOR
        [Header("Bullet Informations")]
        [SerializeField] Rigidbody _rb;
        [SerializeField] float _speed;
        [SerializeField] float _damage;
        [Header("Tags informations")]
        [SerializeField] string _gameObjectTag;
        [Header("Events")]
        [SerializeField] UnityEvent _event;
        //PRIVATES
        Vector3 _direction;
        float _initDamage;
        //PUBLICS
        public float Damage { get => _damage; set => _damage = value; }
        public float InitDamage { get => _initDamage; set => _initDamage = value; }
        #endregion
        #region Default Informations
        void Reset()
        {
            _speed = 100f;
            _damage = 10;
            _initDamage = _damage;
            _gameObjectTag = "DamageZone";
        }
        #endregion
        #region Unity LifeCycle
        // Start is called before the first frame update
        // Update is called once per frame
        void Update()
        {
            _rb.AddForce(_direction * _speed);
        }

        #endregion
        #region Methods
        internal void SetDirection(Transform aimCursor)
        {
            _direction = (aimCursor.position - transform.position).normalized;
            //Debug.Log($"Bullet direction set: {_direction}");
        }

        private void OnCollisionEnter(Collision collision)
        {
            //Debug.Log($"Qui je touche = {collision.gameObject.name}");
            bool tagCompare = collision.gameObject.CompareTag(_gameObjectTag);
            if (tagCompare == true)
            {
                _event.Invoke();
                var effect = collision.gameObject.GetComponentInChildren<ParticleSystem>();
                effect.Play();
                var sound = collision.gameObject.GetComponentInChildren<AudioSource>();
                sound.Play(); 
            }
            else
            {
                _event.Invoke();
            }   
        }
        #endregion
    }
}