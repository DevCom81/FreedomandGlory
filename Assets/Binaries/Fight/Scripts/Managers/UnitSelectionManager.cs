using System.Collections.Generic;
using UnityEngine;
using Player;
using UnityEngine.UI;
using ETouch = UnityEngine.InputSystem.EnhancedTouch;
using Stat;
using CrewManagement;
using StateMachine;
//using UnityEngine.InputSystem;

namespace Managers
{
    public class UnitSelectionManager : MonoBehaviour
    {
        #region Champs
        //INSPECTOR
        [Header("Color Selectors")]
        [SerializeField] Color _unselectedColor;
        [SerializeField] Color _selectedColor;
        [SerializeField] Color _unUsableColor;
        [Header("Layers")]
        [SerializeField] LayerMask _clickable;
        [SerializeField] LayerMask _ground;
        [SerializeField] LayerMask _task;
        [Header("Components")]
        [SerializeField] GameObject _groundMarker;
        [SerializeField] List<GameObject> _allUnitsList = new List<GameObject>();
        [SerializeField] List<GameObject> _unitsSelected = new List<GameObject>();
        [Header("Touch Input")]
        [SerializeField] float _lastTapTime;
        [SerializeField] float _doubleTapThreshold;
        //PRIVATES
        Camera _camera;
        bool _inTask;
        bool _isSelected;
        Vector3 lastMovePosition;
        //PUBLICS
        public static UnitSelectionManager Instance { get; set; }
        public List<GameObject> AllUnitsList { get => _allUnitsList; set => _allUnitsList = value; }
        public List<GameObject> UnitsSelected { get => _unitsSelected; set => _unitsSelected = value; }
        public Color UnselectedColor { get => _unselectedColor; set => _unselectedColor = value; }
        public Color UnUsableColor { get => _unUsableColor; set => _unUsableColor = value; }
        public bool IsSelected { get => _isSelected; set => _isSelected = value; }
        #endregion

        #region Default Informations
        void Reset()
        {
            _lastTapTime = 0f;
            _doubleTapThreshold = 0.3f;
        }
        #endregion

        #region Unity LifeCycle
        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
            }
            else
            {
                Instance = this;
            }
        }

        void Start()
        {
            _camera = Camera.main;
            ETouch.EnhancedTouchSupport.Enable();
        }

        void Update()
        {
            #if UNITY_ANDROID || UNITY_IOS
            HandleTouchInput();
            #endif

            if (Input.GetMouseButtonDown(0))
            {
                RaycastHit hit;
                Ray ray = _camera.ScreenPointToRay(Input.mousePosition);

                // If we hit a clickable object
                if (Physics.Raycast(ray, out hit, Mathf.Infinity, _clickable))
                {
                    if (Input.GetKey(KeyCode.LeftShift))
                    {
                        MultiSelect(hit.collider.gameObject);
                    }
                    SelectBYClicking(hit.collider.gameObject);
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
                    ScriptableTasks taskable = hit.collider.gameObject.GetComponent<Tools.Task>().ScriptableTasks;
                    foreach (var selectedUnit in _unitsSelected)
                    {
                        CrewMemberComponent scriptableCharacter  = selectedUnit.GetComponentInChildren<CrewMemberComponent>();

                        if (scriptableCharacter)
                        {
                            Second crewMember = scriptableCharacter._crewMemberScriptable as Second;
                            crewMember.Task = taskable.TagTask;
                        }
                    }
                }
            }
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
