using System;
using NaughtyAttributes;
using UnityEngine;
using BattleShip;

public class CrewsManager : SystemManager
{
    [field: SerializeField] public Crew[] Crews { get; private set; }
    [field: SerializeField, ReadOnly] public Crew CrewSelect { get; private set; }

    public override void Initialize(SystemGameManager gameManager)
    {
        base.Initialize(gameManager);

        foreach (var crew in Crews)
        {
            gameManager.GetManager<TriggersManager>().Register(crew.Collider);

            crew.CrewSelected += CrewSelected;
        }
    }

    private void CrewSelected(Crew crew)
    {
        CrewSelect = crew;
    }
}
