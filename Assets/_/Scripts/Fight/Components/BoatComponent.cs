using System;
using System.Collections.Generic;
using Fight;
using UnityEngine;

public class BoatComponent : MonoBehaviour
{
    [field: SerializeField] public ZoneComponent[] ZoneComponents { get; private set; }
    [field: SerializeField] public AiBoatComponent AiBoatComponent { get; private set; }
    [field: SerializeField] public MeshRenderer[] MeshRenderersToHide { get; private set; }
    public Dictionary<SelectableComponent, TaskComponent> TaskComponents { get; private set; } = new();
    public Dictionary<Incident, IncidentComponent> IncidentsComponents { get; private set; } = new();
    
    private bool _initialized = false;

    public void Initialize()
    {
        if (_initialized)
        {
            Debug.LogWarning($"[BoatComponent] Initialize() déjà appelé pour {gameObject.name}. Ignoré.");
            return;
        }
        
        _initialized = true;
        
        foreach (var zoneComponent in ZoneComponents)
        {
            foreach (var taskComponent in zoneComponent.TaskComponent)
            {
                TaskComponents.Add(taskComponent.SelectableComponent, taskComponent);
            }
        }

        foreach (var zoneComponent in ZoneComponents)
        {
            foreach (var incidentComponent in zoneComponent.IncidentComponent)
            {
                IncidentsComponents.Add(incidentComponent.Incident, incidentComponent);
            }
        }

        foreach (var meshRenderer in MeshRenderersToHide)
        {
            if (meshRenderer != null)
                meshRenderer.enabled = false;   
            else
                throw new Exception($"{GetType()} - One of the MeshRenderer to hide is null in field {nameof(MeshRenderersToHide)}");
        }

        foreach (var zone in ZoneComponents)
        {
            zone.Zone.Striked += incident =>
            {
                if (IncidentsComponents.TryGetValue(incident, out var incidentComponent))
                {
                    incidentComponent.VFXImpact.PlayVFX();
                }
                else
                {
                    throw new Exception($"{GetType()} - The Incident Component is missing, " +
                    "you should reference all {nameof(ZoneComponent)} in field {nameof(ZoneComponents)} by the inspector");
                }
            };
        }
    }
}
