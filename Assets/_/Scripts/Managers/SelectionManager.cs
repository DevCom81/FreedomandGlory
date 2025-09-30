
using System;
using UnityEngine;

public class SelectionManager : SystemManager
{
    public event Action<SelectableComponent> Selected;
    public event Action<SelectableComponent> Unselected;
    
    public SelectableComponent[] Selectables;
    public SelectableComponent CurrentlySelected { get; private set; }
    
    public override void Initialize(SystemGameManager gameManager)
    {
        Selectables = FindObjectsByType<SelectableComponent>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var selectableComponent in Selectables)
        {
            selectableComponent.MouseClicked += Select;
        }
    }

    public void Select(SelectableComponent selectableComponent)
    {
        if (CurrentlySelected)
        {
            if (CurrentlySelected == selectableComponent)
            {
                return;
            }
            
            CurrentlySelected.OnUnselect();
            Unselected?.Invoke(CurrentlySelected);
        }
        
        selectableComponent.OnSelect();
        CurrentlySelected = selectableComponent;
        Selected?.Invoke(CurrentlySelected);
    }
}