using UnityEngine;

public class InputManager : SystemManager
{
    [field: SerializeField] public MonoBehaviour[] InputInterractions { get; private set; }
    [SerializeField] private LayerMask _leftClickIgnoreMask = (1 << 2);
    [SerializeField] private LayerMask _rightClickIgnoreMask = (1 << 2) | (1 << 24);

private IMouseOver _currentMouseOver;

    void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, Mathf.Infinity, ~_leftClickIgnoreMask))
        {
            if (hit.collider.TryGetComponent<IMouseOver>(out var mouseOver))
            {
                if (_currentMouseOver != mouseOver)
                {
                    _currentMouseOver?.OnMouseExit();
                    _currentMouseOver = mouseOver;
                    _currentMouseOver.OnMouseEnter();
                }
            }
            else
            {
                _currentMouseOver?.OnMouseExit();
                _currentMouseOver = null;
            }

            if (Input.GetMouseButtonDown(0))
            {
                if (hit.collider.TryGetComponent<IInputMouseLeftClick>(out var inputMouse))
                {
                    inputMouse.OnLeftClick(hit.point);
                }
                else if (hit.collider.TryGetComponent<IInputInterraction>(out var interraction))
                {
                    interraction.InterractionPressed();
                }
            }
        }

        if (Physics.Raycast(ray, out hit, Mathf.Infinity, ~_rightClickIgnoreMask))
        {
            if (Input.GetMouseButtonDown(1))
            {
                if (hit.collider.TryGetComponent<IInputMouseRightClick>(out var inputMouse))
                {
                    // TODO : Should be to FIX, errors when click on enemy boat
                    inputMouse.OnRightClick(hit.point);
                }
            }
        }
    }
}
