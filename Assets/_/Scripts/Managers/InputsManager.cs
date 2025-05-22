using UnityEngine;

public class InputManager : SystemManager
{
    [field: SerializeField] public MonoBehaviour[] InputInterractions { get; private set; }

    void Update()
    {
        if (Input.GetMouseButton(0) || Input.GetMouseButton(1))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.collider.TryGetComponent<IInputInterraction>(out var interraction))
                {
                    interraction.InterractionPressed();
                }
                else if (hit.collider.TryGetComponent<IInputMouseLeftClick>(out var inputMouse))
                {
                    if (Input.GetMouseButton(0))
                    {
                        inputMouse.OnLeftClick(hit.point);
                    }

                    if (Input.GetMouseButton(1))
                    {
                        
                    }
                }
            }
        }
    }
}
