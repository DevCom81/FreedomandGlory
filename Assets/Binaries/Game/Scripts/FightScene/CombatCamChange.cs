using Cinemachine;
using ScriptableObjects;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace CameraTransition
{
    public class CombatCamChange : MonoBehaviour
    {
        #region Fields

        [Header("UI")]
        [SerializeField] private GameObject cannons;
        [SerializeField] private ProgressBar playerHealth;

        [Header("Cameras GameObjects")]
        [SerializeField] private CinemachineVirtualCamera playerCamera;
        [SerializeField] private GameObject enemyCamera;

        private Fight currentState;
        private Button btn;
        private ColorBlock thisColor;
        private CinemachineVirtualCamera vCam;
        [SerializeField] private ProgressBar enemyHealth;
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
            vCam = enemyCamera.GetComponentInChildren<CinemachineVirtualCamera>();
            /*var tag = enemyCamera.GetComponentInChildren<HealthTag>();
            if (tag != null)
            {
                enemyHealth = tag.gameObject;
                enemyHealth.SetActive(false);
            }
            */
            click = false;
            cannons.SetActive(false);
            playerHealth.gameObject.SetActive(true);
            enemyHealth.gameObject.SetActive(false);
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
                    playerHealth.gameObject.SetActive(true);
                    enemyHealth.gameObject.SetActive(false);
                    break;
                case Fight.ATTACK:
                    playerCamera.enabled = false;
                    playerHealth.gameObject.SetActive(false);
                    vCam.enabled = true;
                    enemyHealth.gameObject.SetActive(true);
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
