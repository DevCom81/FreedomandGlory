using NaughtyAttributes;
using UnityEngine;
using BattleShip;

public class CrewsManager : SystemManager
{
    [field: SerializeField] public CrewComponent[] Crews { get; private set; }

    public CrewComponent GetCurrentCrewSelected()
    {
        return GameManager.GetManager<SelectionManager>().CurrentlySelected.GetComponentInParent<CrewComponent>();;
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
