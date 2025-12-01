using System;
using UnityEngine;
using Fight;

public class CharacterInventory
{
    public ResourceType heldType = ResourceType.None;
    public ResourceType HeldType => heldType;
    public bool IsHolding => heldType != ResourceType.None;
    public bool Has(ResourceType type) => heldType == type;

    public event Action<ResourceType> OnResourceChanged;

    // Path to the character resource UI prefab
    private const string RESOURCE_UI_PATH = "UI/CharacterResourceUI";

    // Team affiliation for this inventory (determines which resource pool to use)
    private TeamAffiliation teamAffiliation = TeamAffiliation.Player;

    // Initializes the character's resource UI
    public void Initialize(Transform transform, TeamAffiliation team = TeamAffiliation.Player)
    {
        teamAffiliation = team;
        CharacterResourceUI ui = GameObject.Instantiate(Resources.Load<CharacterResourceUI>(RESOURCE_UI_PATH), transform);
        ui.Initialize(this);
    }
    
    /// <summary>
    /// Met à jour le TeamAffiliation de l'inventaire.
    /// Utile lorsque le TeamAffiliation est configuré après l'initialisation.
    /// </summary>
    public void UpdateTeamAffiliation(TeamAffiliation newTeam)
    {
        // Si on change d'équipe et qu'on a une ressource en main, la retourner à la bonne pool
        if (heldType != ResourceType.None && teamAffiliation != newTeam)
        {
            ResourceManager.Instance.Return(heldType, teamAffiliation);
            heldType = ResourceType.None;
            OnResourceChanged?.Invoke(heldType);
        }
        
        teamAffiliation = newTeam;
    }

    // Attempts to acquire the specified resource type
    public bool Acquire(ResourceType type)
    {
        if (type == ResourceType.None) return false;
        if (heldType == type) return true;

        if (heldType != ResourceType.None)
        {
            ResourceManager.Instance.Return(heldType, teamAffiliation);
            heldType = ResourceType.None;
            OnResourceChanged?.Invoke(heldType);
        }

        if (ResourceManager.Instance.TryTake(type, teamAffiliation))
        {
            heldType = type;
            OnResourceChanged?.Invoke(heldType);
            return true;
        }
        return false;
    }

    // Attempts to use the held resource of the specified type
    public bool Use(ResourceType type)
    {
        if (heldType != type) return false;
        heldType = ResourceType.None;
        OnResourceChanged?.Invoke(heldType);
        return true;
    }

    // Drops the held resource back to the resource manager
    public void DropToBoat()
    {
        if (heldType == ResourceType.None) return;
        ResourceManager.Instance.Return(heldType, teamAffiliation);
        heldType = ResourceType.None;
        OnResourceChanged?.Invoke(heldType);
    }
}