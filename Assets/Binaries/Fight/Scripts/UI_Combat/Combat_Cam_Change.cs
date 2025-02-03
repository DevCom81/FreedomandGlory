using TMPro;
using Cinemachine;
using UnityEngine;
using UnityEngine.UI;
using ScriptableObjects;


namespace Managers
{
    public class Combat_Cam_Change : MonoBehaviour
    {
        #region Champs
        //INSPECTOR
        [Header("Cannons Buttons")]
        [SerializeField] GameObject _cannons;
        [SerializeField] GameObject _playerHealth;
        [Header("Cameras GameObjects")]
        [SerializeField] CinemachineVirtualCamera _playerCamera;
        [SerializeField] GameObject _enemyCamera;
        [Header("Change Camera Button")]
        //[SerializeField] GameObject _target;
        //[SerializeField] Button _fightButton;
        //[SerializeField] TextMeshProUGUI _buttonText;
        //[SerializeField] Color _normalButton;
        //[SerializeField] Color _pressedButton;
        //[SerializeField] string _managementText;
        //[SerializeField] string _attackText;
        //PRIVATES
        Fight _currentState;
        Button _btn;
        ColorBlock _thisColor;
        CinemachineVirtualCamera _vCam;
        GameObject _enemyHealth;
        bool _click;
	    //PUBLICS
        #endregion
        #region Enumerator
        public enum Fight
        {
            MANAGEMENT,
            ATTACK
        }
        #endregion
        #region Unity LifeCycle
        private void Start()
        {
            _vCam = _enemyCamera.GetComponentInChildren<CinemachineVirtualCamera>();
            var tag = _enemyCamera.GetComponentInChildren<HealthTag>();
            if(tag != null)
            {
                _enemyHealth = tag.gameObject;
                _enemyHealth.SetActive(false);
            }

            _click = false;
            _cannons.SetActive(false);
            //_target.SetActive(false);
            _playerHealth.SetActive(true);
            //_thisColor = _fightButton.colors;
            //_thisColor.normalColor = _normalButton;
            //_fightButton.colors = _thisColor;
        }
        // FixUpdate Is called for Physic
        void Update()
        {
            //OnStateUpdate();
        }
        #endregion
        #region Methods
        public void OnClick(bool click)
        {
            _click = click;
            if (_click == true)
            {
                TransitionToState(Fight.ATTACK);
                
            }
            else
            {
                TransitionToState(Fight.MANAGEMENT);
                //_thisColor.normalColor = _normalButton;
            }
        }
        #endregion
        #region StatesMachine
        void OnStateEnter()
        {
            switch (_currentState)
            {
                case Fight.MANAGEMENT:
                    _playerCamera.enabled = true;
                    _playerHealth.SetActive(true);
                    _enemyHealth.SetActive(false);
                    //_thisColor.pressedColor = _normalButton;
                    //_thisColor.selectedColor = _normalButton;
                    //_fightButton.colors = _thisColor;
                    //_buttonText.text = _attackText;
                    //_cannons.SetActive(false);
                    //_target.SetActive(false);
                    break;
                case Fight.ATTACK:
                    _playerCamera.enabled = false;
                    _playerHealth.SetActive(false);
                    _vCam.enabled = true;
                    _enemyHealth.SetActive(true);
                    //_thisColor.pressedColor = _pressedButton;
                    //_thisColor.selectedColor = _pressedButton;
                    //_fightButton.colors = _thisColor;
                    //_buttonText.text = _managementText;
                    //_cannons.SetActive(true);
                    //_target.SetActive(true);
                    break;
                default:
                    break;
            }
        }
        void OnStateUpdate()
        {
            switch (_currentState)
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
            switch (_currentState)
            {
                case Fight.MANAGEMENT:
                    //_playerCamera.SetActive(false);
                    break;
                case Fight.ATTACK:
                    _vCam.enabled = false;
                    break;
                default:
                    break;
            }
        }
        public void TransitionToState(Fight nextState)
        {
            OnStateExit();
            _currentState = nextState;
            OnStateEnter();
        }
        #endregion
    }
}