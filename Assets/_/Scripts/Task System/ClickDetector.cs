using UnityEngine;

public class ClickDetector : MonoBehaviour
{
    private ClickableObject _hovered;

    void Update()
    {
        // Raycast from the mouse position
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        bool hasHit = Physics.Raycast(ray, out RaycastHit hit);

        // Get the ClickableObject component from the hit collider
        ClickableObject clickable = hasHit ? hit.collider.GetComponentInParent<ClickableObject>() : null;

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
                SelectionAIManager.Instance.SendOrder(hit.point, ObjectAction.None, null);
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
