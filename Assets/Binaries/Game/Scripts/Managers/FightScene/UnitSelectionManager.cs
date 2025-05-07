using System.Collections.Generic;
using UnityEngine;
using Player;
using UnityEngine.UI;
using ETouch = UnityEngine.InputSystem.EnhancedTouch;
using CrewManagement;
using StateMachine;
using Tasks;
using System.Linq;
//using UnityEngine.InputSystem;

namespace Managers
{
    public class UnitSelectionManager : Manager<UnitSelectionManager>
    {
        #region Champs
        //INSPECTOR
        [Header("Color Selectors")]

        [SerializeField] private Color _unselectedColor;
        [SerializeField] private Color _selectedColor;
        [SerializeField] private Color _unUsableColor;

        [Header("Layers")]

        [SerializeField] private LayerMask _clickable;
        [SerializeField] private  LayerMask _ground;
        [SerializeField] private LayerMask _task;

        [Header("Components")]

        [SerializeField] private GameObject _groundMarker;
        [SerializeField] private  List<GameObject> _allUnitsList = new List<GameObject>();
        [SerializeField] private List<GameObject> _unitsSelected = new List<GameObject>();

        [Header("Touch Input")]

        //[SerializeField] private float _lastTapTime;Not used atm
        //[SerializeField] private float _doubleTapThreshold;Not used atm

        //PRIVATES
        Camera _camera;
        bool _inTask;
        bool _isSelected;
        Vector3 lastMovePosition;

        #endregion

        #region Properties

        //PUBLICS
        public List<GameObject> AllUnitsList { get => _allUnitsList; set => _allUnitsList = value; }
        public List<GameObject> UnitsSelected { get => _unitsSelected; set => _unitsSelected = value; }
        public Color UnselectedColor { get => _unselectedColor; set => _unselectedColor = value; }
        public Color UnUsableColor { get => _unUsableColor; set => _unUsableColor = value; }
        public bool IsSelected { get => _isSelected; set => _isSelected = value; }

        #endregion

        #region Default Informations

        void Reset()
        {
            // These variables aren't used anywhere, uncomment when needed
            //_lastTapTime = 0f;
            //_doubleTapThreshold = 0.3f;
        }

        #endregion

        #region Unity LifeCycle

        protected override void StartInitialize()
        {
            base.StartInitialize();
            _camera = Camera.main;
            ETouch.EnhancedTouchSupport.Enable();
        }

        void Update()
        {
            #if UNITY_ANDROID || UNITY_IOS
            HandleTouchInput();
            #else

            if (Input.GetMouseButtonDown(0))
            {
                RaycastHit hit;
                if (!_camera)
                    _camera = Camera.main;
                Ray ray = _camera.ScreenPointToRay(Input.mousePosition);

                // If we hit a clickable object
                if (Physics.Raycast(ray, out hit, Mathf.Infinity, _clickable))
                {
                    if (Input.GetKey(KeyCode.LeftShift))
                    {
                        MultiSelect(hit.collider.gameObject);
                    }
                    else
                    {
                        SelectBYClicking(hit.collider.gameObject);
                    }

                }
                else
                {
                    if (!Input.GetKey(KeyCode.LeftShift))
                    {
                        DeselectAll();
                    }
                }
            }

            // Déplacement au double tap pour le touchscreen et clic droit pour le PC
            if (Input.GetMouseButtonDown(1))
            {
                RaycastHit hit;
                Ray ray = _camera.ScreenPointToRay(Input.mousePosition);

                // If we hit the ground
                if (Physics.Raycast(ray, out hit, Mathf.Infinity, _ground))
                {
                    _groundMarker.transform.position = hit.point;

                    // Déplacement de toutes les unités sélectionnées vers le point de contact
                    foreach (var unit in _unitsSelected)
                    {
                        unit.GetComponentInChildren<RTSPlayerController>().MoveTo(hit.point);
                    }
                }
                if (Physics.Raycast(ray, out hit, Mathf.Infinity, _task))
                {
                    Task[] tasks = hit.collider.gameObject.GetComponents<Task>();
                    foreach (var selectedUnit in _unitsSelected)
                    {
                        CrewMemberComponent scriptableCharacter  = selectedUnit.GetComponentInChildren<CrewMemberComponent>();

                        if (scriptableCharacter)
                        {
                            Second crewMember = scriptableCharacter._crewMemberScriptable as Second;
                            crewMember.NewTasksToDo(tasks.ToList());
                        }
                    }
                }
            }
        #endif
        }

        #endregion

        #region Methods
#if UNITY_ANDROID || UNITY_IOS
        //void HandleTouchInput()
        //{
        //    if (Input.touchCount == 1)
        //    {
        //        Touch touch = Input.GetTouch(0);

        //        // Raycast basé sur la position du toucher, pas le delta
        //        Ray ray = _camera.ScreenPointToRay(touch.position);
        //        RaycastHit hit;

        //        if (Physics.Raycast(ray, out hit, Mathf.Infinity, _clickable))
        //        {
        //            // Gestion du début de l'interaction
        //            if (touch.phase == TouchPhase.Began)
        //            {
        //                // Vérification du double tap
        //                if (Time.time - _lastTapTime <= _doubleTapThreshold)
        //                {
        //                    _lastTapTime = 0f; // Reset le temps après double tap
        //                    _groundMarker.transform.position = hit.point;

        //                    // Déplacement des unités sélectionnées
        //                    foreach (var unit in _unitsSelected)
        //                    {
        //                        unit.GetComponentInChildren<RTSPlayerController>().MoveTo(hit.point);
        //                    }
        //                }
        //                else
        //                {
        //                    _lastTapTime = Time.time; // Met à jour le temps pour le prochain tap
        //                }
        //            }
        //            else if (touch.phase == TouchPhase.Ended)
        //            {
        //                // Sélection de l'unité lorsque le toucher se termine
        //                SelectBYClicking(hit.collider.gameObject);
        //            }
        //        }
        //    }

        //    // Désélectionner uniquement si le toucher est levé sans interaction sur un objet cliquable
        //    if (Input.touchCount == 1 && Input.GetTouch(0).phase == TouchPhase.Ended)
        //    {
        //        DeselectAll();
        //    }
        //}

        void HandleTouchInput()
        {
            if (Input.touchCount == 1)
            {
                Touch touch = Input.GetTouch(0);

                Ray ray = _camera.ScreenPointToRay(touch.position);
                RaycastHit hit;

                if (Physics.Raycast(ray, out hit, Mathf.Infinity, _clickable))
                {
                    if (touch.phase == TouchPhase.Began)
                    {
                        if (Time.time - _lastTapTime <= _doubleTapThreshold)
                        {
                            _lastTapTime = 0f;
                            _groundMarker.transform.position = hit.point;
                            lastMovePosition = hit.point;

                            foreach (var unit in _unitsSelected)
                            {
                                unit.GetComponentInChildren<RTSPlayerController>().MoveTo(hit.point);
                            }
                        }
                        else
                        {
                            _lastTapTime = Time.time;
                        }
                    }
                    else if (touch.phase == TouchPhase.Moved)
                    {
                        // N'effectuer le mouvement que si la position a significativement changé
                        if (Vector3.Distance(lastMovePosition, hit.point) > 0.1f)
                        {
                            lastMovePosition = hit.point;
                            _groundMarker.transform.position = hit.point;
                            foreach (var unit in _unitsSelected)
                            {
                                unit.GetComponentInChildren<RTSPlayerController>().MoveTo(hit.point);
                            }
                        }
                    }
                    else if (touch.phase == TouchPhase.Ended)
                    {
                        SelectBYClicking(hit.collider.gameObject);
                    }
                }
            }

            if (Input.touchCount == 1 && Input.GetTouch(0).phase == TouchPhase.Ended)
            {
                DeselectAll();
            }
        }
#endif

        public void DeselectAll()
        {
            foreach (var unit in _unitsSelected)
            {
                SelectUnit(unit, false);
            }
            _unitsSelected.Clear();
        }

        private void SelectBYClicking(GameObject unit)
        {
            DeselectAll();
            _unitsSelected.Add(unit);
            SelectUnit(unit, true);
        }

        void SelectUnit(GameObject unit, bool isSelected)
        {
            _isSelected = isSelected;
            EnableUnitMovement(unit, isSelected);
            TriggerSelectionIndicator(unit, isSelected, _inTask);
        }

        private void MultiSelect(GameObject unit)
        {
            if (_unitsSelected.Contains(unit) == false)
            {
                UnitsSelected.Add(unit);
                SelectUnit(unit, true);
            }
            else
            {
                SelectUnit(unit, false);
                UnitsSelected.Remove(unit);
            }
        }

        public void EnableUnitMovement(GameObject unit, bool shouldMove)
        {
            unit.GetComponentInChildren<RTSPlayerController>().enabled = shouldMove;
        }

        public void TriggerSelectionIndicator(GameObject unit, bool isSelected, bool inTask)
        {
            var unitImage = unit.GetComponentInChildren<Image>();
            if (inTask == false)
            {
                if (isSelected == true)
                {
                    unitImage.color = _selectedColor;
                }
                else
                {
                    unitImage.color = _unselectedColor;
                }
            }
            else
            {
                if (isSelected == true)
                {
                    //unitImage.color = _selectedColor;
                    unitImage.color = _unUsableColor;
                }
                else
                {
                    unitImage.color = _unUsableColor;
                } 
            }
        }

        internal void DragSelect(GameObject unit)
        {
            if (UnitsSelected.Contains(unit) == false)
            {
                UnitsSelected.Add(unit);
                SelectUnit(unit, true);
            }
        }
        #endregion

        #region Coroutines
        #endregion
    }
}
