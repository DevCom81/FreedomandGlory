using NaughtyAttributes;
using UnityEngine;
using BattleShip;

public class CrewsManager : SystemManager
{
    [field: SerializeField] public CrewComponent[] Crews { get; private set; }

    public CrewComponent GetCurrentCrewSelected()
    {
        var currentlySelected = GameManager.GetManager<SelectionManager>().CurrentlySelected;
        if (!currentlySelected)
        {
            return null;
        }
        
        currentlySelected.transform.parent.TryGetComponent<CrewComponent>(out var crew);
        return crew;
    }

    public override void Initialize(SystemGameManager gameManager)
    {
        base.Initialize(gameManager);

        foreach (var crew in Crews)
        {
            gameManager.GetManager<TriggersManager>().Register(crew.Collider);
        }
    }
}
