using UnityEngine;
using UnityEngine.EventSystems;

public class ClickDetector : MonoBehaviour
{
    private TaskClickableObject _hovered;

    void Update()
    {
        if (EventSystem.current.IsPointerOverGameObject())
            return;
        // Raycast from the mouse position
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        bool hasHit = Physics.Raycast(ray, out RaycastHit hit);

        // Get the ClickableObject component from the hit collider
        TaskClickableObject clickable = hasHit ? hit.collider.GetComponentInParent<TaskClickableObject>() : null;

        if (clickable != _hovered)
        {
            if (_hovered != null) _hovered.OnHoverExit();
            _hovered = clickable;
            if (_hovered != null) _hovered.OnHoverEnter();
        }

        if (Input.GetMouseButtonDown(1))
        {
            if (_hovered)
                _hovered.OnClick();
            else
                SelectionAIManager.Instance.SendOrder(hit.point);
        }
    }

    // Clean up on disable
    void OnDisable()
    {
        if (_hovered != null)
        {
            _hovered.OnHoverExit();
            _hovered = null;
        }
    }
}
