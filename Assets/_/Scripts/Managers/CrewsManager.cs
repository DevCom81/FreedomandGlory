using NaughtyAttributes;
using UnityEngine;
using BattleShip;

public class CrewsManager : SystemManager
{
    [field: SerializeField] public CrewComponent[] Crews { get; private set; }
    [field: SerializeField, ReadOnly] public CrewComponent CurrentCrewSelect { get; private set; }
    [field: SerializeField, ReadOnly] public CrewComponent CurrentCrewOver { get; private set; }

    public override void Initialize(SystemGameManager gameManager)
    {
        base.Initialize(gameManager);

        foreach (var crew in Crews)
        {
            gameManager.GetManager<TriggersManager>().Register(crew.Collider);

            crew.CrewSelected += CrewSelected;
            crew.CrewOvered += CrewOvered;
        }
    }

    private void CrewOvered(CrewComponent crew, bool over)
    {
        //if (CurrentCrewOver) CurrentCrewOver.Selected.SetOver(false);
        CurrentCrewOver = over ? crew : null;
        //crew.Selected.SetOver(over);
    }

    private void CrewSelected(CrewComponent crew, bool select)
    {
        //if (CurrentCrewSelect) CurrentCrewSelect.Selected.SetSelected(false);

        if (CurrentCrewSelect == crew) return;

        CurrentCrewSelect = crew;
        //CurrentCrewSelect.Selected.SetSelected(select);
    }
}
