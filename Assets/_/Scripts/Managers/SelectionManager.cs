
using System;
using UnityEngine;

public class SelectionManager : SystemManager
{
    public SelectableComponent[] Selectables;
    public SelectableComponent CurrentlySelected { get; private set; }
    public Action<SelectableComponent> Selected;
    public Action<SelectableComponent> Unselected;
    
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