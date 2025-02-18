using UnityEngine;

namespace Managers
{
    public abstract class Manager<T> : MonoBehaviour where T : MonoBehaviour
    {
        // Singleton
        private static T instance;
        public static T Instance
        {
            get
            {
                return instance;
            }
        }

        private void Awake()
        {
            if (instance == null)
            {
                instance = this as T;
                DontDestroyOnLoad(instance.gameObject);
                AwakeInitialize();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            if (instance != null)
            {
                StartInitialize();
            }
        }

        /* <summary>
        * AwakeInitialize is called in the Awake Unity Life Cycle
        * </summary>
        **/
        public virtual void AwakeInitialize()
        {
            Debug.Log($"{typeof(T).Name} awake initialized.");
        }

        /* <summary>
         * StartInitialize is called in the Start Unity Life Cycle
         * </summary>
         **/
        public virtual void StartInitialize()
        {
            Debug.Log($"{typeof(T).Name} start initialized.");
        }

    }
}
