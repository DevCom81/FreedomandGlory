using UnityEngine;
using Health;
using UnityEngine.Events;


namespace Weapons
{
    public class EnemyBullet : MonoBehaviour
    {
        #region Champs
        //INSPECTOR
        [Header("Bullet Informations")]
        [SerializeField] int _damage;
        [Header("Tags informations")]
        [SerializeField] string _gameObjectTag;
        [Header("Events")]
        [SerializeField] UnityEvent _touchEvent;
        //PRIVATES
        //PUBLICS
        public int Damage { get => _damage; set => _damage = value; }
        #endregion
        #region Enumerator
        #endregion
        #region Default Informations
        void Reset()
        {
            _damage = 10;
            _gameObjectTag = "DamageZone";
        }
        #endregion
        #region Unity LifeCycle
        #endregion
        #region Methods
        private void OnCollisionEnter(Collision collision)
        {
            //Debug.Log($"Enemy touche = {collision.gameObject.name}");

                //Use effects
                _touchEvent.Invoke();
                //Debug.Log($"Event launch");
        }
        #endregion
        #region Coroutines
        #endregion
    }
}