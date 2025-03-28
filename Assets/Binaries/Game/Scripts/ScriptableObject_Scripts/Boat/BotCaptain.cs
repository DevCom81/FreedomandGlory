using UnityEngine;
using UnityEngine.Events;

namespace Boat
{
    [CreateAssetMenu(fileName = "BotCaptain", menuName = "ScriptableObjects/Boat/Bot")]
    public class BotCaptain : ScriptableObject
    {
        #region Fields

        [Header("Timers")]
        [SerializeField] private bool shootTimerEnabled = false;
        [SerializeField] private float minShootTimer = 10f;
        [SerializeField] private float maxShootTimer = 15f;
        private float shootTimerStep = 0f;
        private float currentShootTimer = 0f;

        [SerializeField] private bool reloadTimerEnabled = false;
        [SerializeField] private float minReloadTimer = 10f;
        [SerializeField] private float maxReloadTimer = 15f;
        private float reloadTimerStep = 0f;
        private float currentReloadTimer = 0f;

        #endregion

        #region Properties

        public float MinShootTimer { get { return minShootTimer; } set { minShootTimer = value; } }
        public float MaxShootTimer { get { return maxShootTimer; } set { maxShootTimer = value; } }
        public float CurrentShootTimer { get { return currentShootTimer; } set { currentShootTimer = value; } }

        public float MinReloadTimer { get { return minReloadTimer; } set { minReloadTimer = value; } }
        public float MaxReloadTimer { get { return maxReloadTimer; } set { maxReloadTimer = value; } }
        public float CurrentReloadTimer { get { return currentReloadTimer; } set { currentReloadTimer = value; } }


        #endregion

        #region Events

        public UnityEvent OnShoot = new UnityEvent();
        public UnityEvent OnReload = new UnityEvent();

        #endregion

        #region Methods

        #region Unity Life Cycle

        public void Awake()
        {
            ResetData();
        }

        #endregion

        #region Update

        public void PlayUpdate(float _deltaTime)
        {
            NextFrame(_deltaTime);
        }

        private void NextFrame(float _deltaTime)
        {
            if (reloadTimerEnabled)
            {
                if (currentReloadTimer > reloadTimerStep)
                {
                    currentReloadTimer = 0f;
                    OnReload?.Invoke();
                }
                else
                {
                    currentReloadTimer += _deltaTime;
                }
                reloadTimerEnabled = false;

                shootTimerEnabled = true;
            }

            if (shootTimerEnabled)
            {
                if (currentShootTimer > shootTimerStep)
                {
                    currentShootTimer = 0f;
                    OnShoot?.Invoke();
                }
                else
                {
                    currentShootTimer += _deltaTime;
                }

                shootTimerEnabled = false;

                reloadTimerEnabled = true;
            }

        }

        #endregion

        #region Data

        public void ResetData()
        {
            shootTimerEnabled = false;
            reloadTimerEnabled = false;

            currentShootTimer = 0f;
            currentReloadTimer = 0f;

            shootTimerStep = Random.Range(minShootTimer, maxShootTimer);
            reloadTimerStep = Random.Range(minReloadTimer, maxReloadTimer);
        }

        #endregion

        #region Action

        public void StopShooting()
        {
            ResetData();
        }

        public void StartShooting()
        {
            reloadTimerEnabled = true;
        }

        #endregion

        #endregion
    }
}
