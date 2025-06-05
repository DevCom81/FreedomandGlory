using System.Collections;
using System.Collections.Generic;
using Fight;
using UnityEngine;

public abstract class IncidentComponent : MonoBehaviour
{
    public Incident Incident { get; private set; }

    public abstract void Setup();

    public void SetIncident(Incident incident)
    {
        if (Incident != null)
        {
            Incident.IntensityChanged -= OnIntensityChanged;
        }

        if (incident == null)
        {
            return;
        }

        Incident = incident;

        Incident.IntensityChanged += OnIntensityChanged;
    }

    protected virtual void OnIntensityChanged(Incident incident)
    {
        SetIncidentIntensityStep(incident.Intensity);
    }

    protected abstract void SetIncidentIntensityStep(int _incidentIntensity);
}
