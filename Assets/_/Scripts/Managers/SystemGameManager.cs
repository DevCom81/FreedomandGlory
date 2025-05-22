using System;
using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;

public class SystemGameManager : BaseManager<GameData>
{
    [field: SerializeField] public GameData GameData { get; private set; }
    [field: SerializeField, ReadOnly] public GameState GameState { get; private set; }
    [field: SerializeField] public SystemManager[] Managers { get; private set; }
    public Dictionary<Type, SystemManager> ManagersInstances { get; private set; } = new();

    public override void Initialize(GameData gameData)
    {
        if (gameData)
            GameData = gameData;

        if (!GameData)
            throw new PillowException($"{nameof(SystemGameManager)} No {nameof(GameData)} refered. The {nameof(SystemGameManager)} need a {nameof(GameData)}");

        ManagersInstances = GetInstanceManagers();

        GameState = new GameState(this);

        foreach (var manager in Managers)
        {
            manager.Initialize(this);
        }
    }

    void Awake()
    {
        Initialize(null);
    }

    protected Dictionary<Type, SystemManager> GetInstanceManagers()
    {
        Dictionary<Type, SystemManager> instances = new();
        foreach (var manager in Managers)
        {
            if (!instances.TryAdd(manager.GetType(), manager))
            {
                throw new PillowException($"[ {nameof(SystemGameManager)} ] The {manager.GetType()} is referenced multiple times in {Managers} when it should only be referenced once");
            }
        }
        return instances;
    }

    public T GetManager<T>() where T : SystemManager
    {
        if (ManagersInstances.TryGetValue(typeof(T), out var manager))
        {
            return manager is T bgsManager ? bgsManager : default;
        }
        return default;
    }
}