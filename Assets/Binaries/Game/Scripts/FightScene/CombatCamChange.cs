using Cinemachine;
using Managers;
using UI;
using UnityEngine;

namespace CameraTransition
{
    public class CombatCameraManager : Manager<CombatCameraManager>
    {
        #region Fields

        [Header("Managers")]
        [SerializeField] private FightManager fightManager;

        [Header("Cameras GameObjects")]
        [SerializeField] private CinemachineVirtualCamera playerCamera;
        [SerializeField] private GameObject enemyCamera;

        private Fight currentState;
        private CinemachineVirtualCamera vCam;
        private bool click;

        #endregion

        #region Enumerator

        public enum Fight
        {
            MANAGEMENT,
            ATTACK
        }

        #endregion

        #region Methods

        #region Unity LifeCycle

        private void Start()
        {
            fightManager = FightManager.Instance;
            vCam = enemyCamera.GetComponentInChildren<CinemachineVirtualCamera>();
            click = false;
            fightManager.PlayerBoat.BoatUIManager.ShowHealth();
            fightManager.EnemyBoat.BoatUIManager.HideHealth();
        }

        #endregion

        public void OnClick(bool _click)
        {
            click = _click;
            if (click)
            {
                TransitionToState(Fight.ATTACK);

            }
            else
            {
                TransitionToState(Fight.MANAGEMENT);
            }
        }

        #region StatesMachine

        void OnStateEnter()
        {
            switch (currentState)
            {
                case Fight.MANAGEMENT:
                    playerCamera.enabled = true;
                    fightManager.PlayerBoat.BoatUIManager.ShowHealth();
                    fightManager.EnemyBoat.BoatUIManager.HideHealth();
                    break;
                case Fight.ATTACK:
                    playerCamera.enabled = false;
                    fightManager.PlayerBoat.BoatUIManager.HideHealth();
                    vCam.enabled = true;
                    fightManager.EnemyBoat.BoatUIManager.ShowHealth();
                    break;
                default:
                    break;
            }
        }

        void OnStateUpdate()
        {
            switch (currentState)
            {
                case Fight.MANAGEMENT: //Base statement 
                    break;
                case Fight.ATTACK: // State Start to move and make interactions
                    break;
                default:
                    break;
            }
        }

        void OnStateExit()
        {
            switch (currentState)
            {
                case Fight.MANAGEMENT:
                    //playerCamera.SetActive(false);
                    break;
                case Fight.ATTACK:
                    vCam.enabled = false;
                    break;
                default:
                    break;
            }
        }

        public void TransitionToState(Fight nextState)
        {
            OnStateExit();
            currentState = nextState;
            OnStateEnter();
        }

        #endregion

        #endregion
    }

}
