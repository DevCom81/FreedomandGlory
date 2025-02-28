using System;
using System.Collections;
using UnityEngine;

// TODO : Check For Suppress

namespace Managers
{
    public class UnitSelectionBox : MonoBehaviour
    {
        #region Champs
        //INSPECTOR
        [SerializeField] RectTransform _boxVisual;
        //PRIVATES
        Camera _myCam;
        Rect _selectionBox;
        Vector2 _startPosition;
        Vector2 _endPosition;
        //PUBLICS

        #endregion
        #region Default Informations
        void Reset()
        {
        
        }
        #endregion
        #region Unity LifeCycle
        // Start is called before the first frame update
        void Start()
        {
            _myCam = Camera.main;
            _startPosition = Vector2.zero;
            _endPosition = Vector2.zero;
            DrawVisual();
        }

        // Update is called once per frame
        void Update()
        {
            // When Clicked
            if (Input.GetMouseButtonDown(0))
            {
                _startPosition = Input.mousePosition;

                // For selection the Units
                _selectionBox = new Rect();
            }

            // When Dragging
            if (Input.GetMouseButton(0))
            {
                if (_boxVisual.rect.width > 0 || _boxVisual.rect.height > 0)
                {
                    UnitSelectionManager.Instance.DeselectAll();
                    SelectUnits();
                }

                _endPosition = Input.mousePosition;
                DrawVisual();
                DrawSelection();
            }

            // When Releasing
            if (Input.GetMouseButtonUp(0))
            {
                SelectUnits();

                _startPosition = Vector2.zero;
                _endPosition = Vector2.zero;
                DrawVisual();
            }
        }
        #endregion
        #region Methods
        void DrawVisual()
        {
            // Calculate the starting and ending positions of the selection box.
            Vector2 boxStart = _startPosition;
            Vector2 boxEnd = _endPosition;

            // Calculate the center of the selection box.
            Vector2 boxCenter = (boxStart + boxEnd) / 2;

            // Set the position of the visual selection box based on its center.
            _boxVisual.position = boxCenter;

            // Calculate the size of the selection box in both width and height.
            Vector2 boxSize = new Vector2(Mathf.Abs(boxStart.x - boxEnd.x), Mathf.Abs(boxStart.y - boxEnd.y));

            // Set the size of the visual selection box based on its calculated size.
            _boxVisual.sizeDelta = boxSize;
        }

        void DrawSelection()
        {
            if (Input.mousePosition.x < _startPosition.x)
            {
                _selectionBox.xMin = Input.mousePosition.x;
                _selectionBox.xMax = _startPosition.x;
            }
            else
            {
                _selectionBox.xMin = _startPosition.x;
                _selectionBox.xMax = Input.mousePosition.x;
            }


            if (Input.mousePosition.y < _startPosition.y)
            {
                _selectionBox.yMin = Input.mousePosition.y;
                _selectionBox.yMax = _startPosition.y;
            }
            else
            {
                _selectionBox.yMin = _startPosition.y;
                _selectionBox.yMax = Input.mousePosition.y;
            }
        }

        void SelectUnits()
        {
            foreach (var unit in UnitSelectionManager.Instance.AllUnitsList)
            {
                if (_selectionBox.Contains(_myCam.WorldToScreenPoint(unit.transform.position)))
                {
                    UnitSelectionManager.Instance.DragSelect(unit);
                }
            }
        }
        #endregion
        #region Coroutines
        #endregion
    }
}