using System;
using UnityEngine;

public class SelectableComponent : MonoBehaviour, IInputMouseLeftClick, IMouseOver
{
    public event Action<SelectableComponent> MouseEntered;
    public event Action<SelectableComponent> MouseExited;
    public event Action<SelectableComponent> MouseClicked;
    public event Action Selected;
    public event Action Unselected;
    
    [field: SerializeField] public bool CanBeSelected { get; private set; } = true;
    public bool IsSelected { get; private set; }
    

    [SerializeField] private GameObject _overGameObjectFeedback;
    [SerializeField] private GameObject _selectedGameObjectFeedback;
    
    public void SetCanBeSelected(bool canBeSelected)
    {
        CanBeSelected = canBeSelected;
    }

    public void OnSelect()
    {
        if (!CanBeSelected)
        {
            return;
        }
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
        if (!CanBeSelected)
        {
            return;
        }
        
        MouseClicked?.Invoke(this);
    }

    public void OnMouseEnter()
    {
        if (!CanBeSelected)
        {
            return;
        }
        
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