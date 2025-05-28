using UnityEngine;

public class InputManager : SystemManager
{
    [field: SerializeField] public MonoBehaviour[] InputInterractions { get; private set; }

    void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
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
            else if (Input.GetMouseButtonDown(1))
            {
                if (hit.collider.TryGetComponent<IInputMouseRightClick>(out var inputMouse))
                {
                    inputMouse.OnRightClick(hit.point);
                }
            }
        }
    }
}
