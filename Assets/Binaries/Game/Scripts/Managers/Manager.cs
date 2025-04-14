using UnityEngine;
using UnityEngine.Events;

namespace Managers
{
    public abstract class Manager<T> : MonoBehaviour where T : MonoBehaviour
    {
        #region Fields
        // Singleton
        private static T instance;

        [Header("Settings")]
        [SerializeField] protected bool needDontDestroyOnLoad = true;
        [SerializeField] protected static bool allowAutoCreation = true;

        #endregion

        #region Properties

        public static T Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindFirstObjectByType<T>();
                    if (instance == null && allowAutoCreation && Application.isPlaying)
                    {
                        GameObject obj = new GameObject(typeof(T).Name);
                        instance = obj.AddComponent<T>();
                        Instantiate(instance); 
                    }
                }
                return instance;
            }
        }

        #endregion

        #region Methods

        #region Unity LifeCycle

        private void Awake()
        {
            if (instance == null)
            {
                instance = this as T;

                AwakeInitialize();
                if (needDontDestroyOnLoad) DontDestroyOnLoad(gameObject);
            }
            else if(instance != this)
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

        private void OnDestroy()
        {
            instance = null;
        }

        #endregion

        /* <summary>
        * AwakeInitialize is called in the Awake Unity Life Cycle
        * </summary>
        **/
        protected virtual void AwakeInitialize()
        {
            //Debug.Log($"{typeof(T).Name} awake initialized.");
        }

        /* <summary>
         * StartInitialize is called in the Start Unity Life Cycle
         * </summary>
         **/
        protected virtual void StartInitialize()
        {
            //Debug.Log($"{typeof(T).Name} start initialized.");
        }


        #endregion
    }
}
