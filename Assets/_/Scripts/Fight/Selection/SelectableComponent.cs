using System;
using UnityEngine;

public class SelectableComponent : MonoBehaviour, IInputMouseLeftClick, IMouseOver
{
    [field: SerializeField] public bool CanBeSelected { get; private set; } = true;
    public bool IsSelected { get; private set; }
    
    public Action<SelectableComponent> MouseEntered;
    public Action<SelectableComponent> MouseExited;
    public Action<SelectableComponent> MouseClicked;
    public Action Selected;
    public Action Unselected;

    [SerializeField] private GameObject _overGameObjectFeedback;
    [SerializeField] private GameObject _selectedGameObjectFeedback;
    
    public void SetCanBeSelected(bool canBeSelected)
    {
        CanBeSelected = canBeSelected;
    }

    public void OnSelect()
    {
        Selected?.Invoke();
        IsSelected = true;
        
        _overGameObjectFeedback.SetActive(false);
        _selectedGameObjectFeedback.SetActive(true);
    }
    
    public void OnUnselect()
    {
        Unselected?.Invoke();
        IsSelected = false;
        
        _selectedGameObjectFeedback.SetActive(false);
    }

    public void OnLeftClick(Vector3 position)
    {
        MouseClicked?.Invoke(this);
    }

    public void OnMouseEnter()
    {
        MouseEntered?.Invoke(this);
        if (!IsSelected)
        {
            _overGameObjectFeedback.SetActive(true);
        }
    }

    public void OnMouseExit()
    {
        MouseExited?.Invoke(this);
        if (!IsSelected)
        {
            _overGameObjectFeedback.SetActive(false);
        }
    }
}