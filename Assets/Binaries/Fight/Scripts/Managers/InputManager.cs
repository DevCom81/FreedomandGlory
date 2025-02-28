using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using EnhancedTouch = UnityEngine.InputSystem.EnhancedTouch;

namespace Managers_Legacy
{
    public class InputManager : MonoBehaviour
    {
        #region Champs
        //INSPECTOR
        //PRIVATES
        static InputManager _instance;
        PlayerInputs _playerInputs;
        int _pref;
        float _lastTapTime;
        float _doubleTapThreshold = 0.5f; // Adjust as needed
        float _holdThreshold = 0.2f; // Adjust as needed
        bool _isHolding;
        Vector2 _lastTouchPosition;
        Camera _mainCamera;
        //PUBLICS
        // ReadOnly Static Input Manager
        public static InputManager Instance { get => _instance; }
        #endregion

        #region Default Informations
        void Reset()
        {

        }
        #endregion

        #region Unity LifeCycle
        void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
            }
            else
            {
                _instance = this;
            }
            _playerInputs = new PlayerInputs();
            EnhancedTouch.EnhancedTouchSupport.Enable();
            _mainCamera = Camera.main;
        }

        void Start()
        {
            //Call PlayerPref to InputAction and Override mouse Look Vector2.y true or false
            _pref = PlayerPrefs.GetInt("Inverted");
            if (_pref == 1)
            {
                _playerInputs.Player.Look.ApplyBindingOverride(new InputBinding { overrideProcessors = "invertVector2(invertX=false,invertY=false)" });
            }
            else
            {
                _playerInputs.Player.Look.ApplyBindingOverride(new InputBinding { overrideProcessors = "invertVector2(invertX=false,invertY=true)" });
            }
        }

        void Update()
        {
            HandleTouchInput();
        }
        #endregion

        #region PlayerInputs
        private void OnEnable()
        {
            _playerInputs.Enable();
        }

        private void OnDisable()
        {
            _playerInputs.Disable();
            EnhancedTouch.EnhancedTouchSupport.Disable();
        }
        #endregion

        #region MovementInput Methods
        public Vector2 GetPlayerMovement()
        {
            return _playerInputs.Player.Move.ReadValue<Vector2>();
        }
        #endregion

        #region MouseInput Methods
        public Vector2 GetMouseDelta()
        {
            return _playerInputs.Player.Look.ReadValue<Vector2>();
        }
        #endregion

        #region Actions Methods
        public bool GetClickLeft()
        {
            return _playerInputs.Player.RTS.IsPressed();
        }

        public bool GetMultipleSelection()
        {
            return _playerInputs.Player.Multiple.IsPressed();
        }

        public bool DragAndDrop()
        {
            return _playerInputs.Player.DragDrop.IsPressed();
        }

        public bool GetFire()
        {
            return _playerInputs.Player.Fire.IsPressed();
        }
        #endregion

        #region TouchInput Methods
        void HandleTouchInput()
        {
            foreach (var touch in EnhancedTouch.Touch.activeTouches)
            {
                if (touch.phase == UnityEngine.InputSystem.TouchPhase.Began)
                {
                    _lastTouchPosition = touch.screenPosition;
                    _isHolding = false;

                    if (Time.time - _lastTapTime < _doubleTapThreshold)
                    {
                        // Double-tap detected
                        OnDoubleTap();
                    }
                    else
                    {
                        // Single tap detected
                        OnSingleTap();
                    }
                    _lastTapTime = Time.time;
                }
                else if (touch.phase == UnityEngine.InputSystem.TouchPhase.Moved)
                {
                    if (touch.delta.magnitude > _holdThreshold)
                    {
                        _isHolding = true;
                        OnHold(touch.screenPosition);
                    }
                }
                else if (touch.phase == UnityEngine.InputSystem.TouchPhase.Ended)
                {
                    if (_isHolding)
                    {
                        _isHolding = false;
                    }
                }
            }
        }

        void OnSingleTap()
        {
            // Simulate mouse left click
            InputSystem.QueueStateEvent(Mouse.current, new MouseState { buttons = 1 });
        }

        void OnDoubleTap()
        {
            // Simulate mouse right click
            InputSystem.QueueStateEvent(Mouse.current, new MouseState { buttons = 2 });
        }

        void OnHold(Vector2 touchPosition)
        {
            Vector2 delta = touchPosition - _lastTouchPosition;
            _lastTouchPosition = touchPosition;
            MoveCamera(delta);
        }

        void MoveCamera(Vector2 delta)
        {
            Vector3 move = new Vector3(-delta.x, 0, -delta.y) * Time.deltaTime;
            _mainCamera.transform.Translate(move, Space.World);
        }
        #endregion
    }
}
