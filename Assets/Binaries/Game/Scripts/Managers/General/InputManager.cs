using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using EnhancedTouch = UnityEngine.InputSystem.EnhancedTouch;

namespace Managers
{
    public class InputManager : Manager<InputManager>   
    {
        #region Fields

        private PlayerInputs playerInputs;
        private int pref;
        private float lastTapTime;
        private float doubleTapThreshold = 0.5f; // Adjust as needed
        private float holdThreshold = 0.2f; // Adjust as needed
        private bool isHolding;
        private Vector2 lastTouchPosition;
        private Camera mainCamera;

        #endregion

        #region Methods

        #region Unity LifeCycle
        protected override void AwakeInitialize()
        {
            base.AwakeInitialize();
            playerInputs = new PlayerInputs();
            EnhancedTouch.EnhancedTouchSupport.Enable();
            mainCamera = Camera.main;
        }

        protected override void StartInitialize()
        {
            base.StartInitialize();
            //Call PlayerPref to InputAction and Override mouse Look Vector2.y true or false
            pref = PlayerPrefs.GetInt("Inverted");
            if (pref == 1)
            {
                playerInputs.Player.Look.ApplyBindingOverride(new InputBinding { overrideProcessors = "invertVector2(invertX=false,invertY=false)" });
            }
            else
            {
                playerInputs.Player.Look.ApplyBindingOverride(new InputBinding { overrideProcessors = "invertVector2(invertX=false,invertY=true)" });
            }
        }

        private void Update()
        {
            HandleTouchInput();
        }

        #region PlayerInputs
        private void OnEnable()
        {
            playerInputs.Enable();
        }

        private void OnDisable()
        {
            playerInputs.Disable();
            EnhancedTouch.EnhancedTouchSupport.Disable();
        }
        #endregion

        #endregion

        #region MovementInput Methods
        public Vector2 GetPlayerMovement()
        {
            return playerInputs.Player.Move.ReadValue<Vector2>();
        }
        #endregion

        #region MouseInput Methods
        public Vector2 GetMouseDelta()
        {
            return playerInputs.Player.Look.ReadValue<Vector2>();
        }
        #endregion

        #region Actions Methods
        public bool GetClickLeft()
        {
            return playerInputs.Player.RTS.IsPressed();
        }

        public bool GetMultipleSelection()
        {
            return playerInputs.Player.Multiple.IsPressed();
        }

        public bool DragAndDrop()
        {
            return playerInputs.Player.DragDrop.IsPressed();
        }

        public bool GetFire()
        {
            return playerInputs.Player.Fire.IsPressed();
        }
        #endregion

        #region TouchInput Methods
        private void HandleTouchInput()
        {
            foreach (var touch in EnhancedTouch.Touch.activeTouches)
            {
                if (touch.phase == UnityEngine.InputSystem.TouchPhase.Began)
                {
                    lastTouchPosition = touch.screenPosition;
                    isHolding = false;

                    if (Time.time - lastTapTime < doubleTapThreshold)
                    {
                        // Double-tap detected
                        OnDoubleTap();
                    }
                    else
                    {
                        // Single tap detected
                        OnSingleTap();
                    }
                    lastTapTime = Time.time;
                }
                else if (touch.phase == UnityEngine.InputSystem.TouchPhase.Moved)
                {
                    if (touch.delta.magnitude > holdThreshold)
                    {
                        isHolding = true;
                        OnHold(touch.screenPosition);
                    }
                }
                else if (touch.phase == UnityEngine.InputSystem.TouchPhase.Ended)
                {
                    if (isHolding)
                    {
                        isHolding = false;
                    }
                }
            }
        }

        private void OnSingleTap()
        {
            // Simulate mouse left click
            InputSystem.QueueStateEvent(Mouse.current, new MouseState { buttons = 1 });
        }

        private void OnDoubleTap()
        {
            // Simulate mouse right click
            InputSystem.QueueStateEvent(Mouse.current, new MouseState { buttons = 2 });
        }

        private void OnHold(Vector2 touchPosition)
        {
            Vector2 delta = touchPosition - lastTouchPosition;
            lastTouchPosition = touchPosition;
            MoveCamera(delta);
        }

        private void MoveCamera(Vector2 delta)
        {
            Vector3 move = new Vector3(-delta.x, 0, -delta.y) * Time.deltaTime;
            mainCamera.transform.Translate(move, Space.World);
        }
        #endregion

        #endregion
    }
}
