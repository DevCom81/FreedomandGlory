using System;
using System.Collections.Generic;
using Fight;
using UnityEngine;

public class FireIncidentComponent : MonoBehaviour
{
    public Incident Incident { get; private set; }
    
    [SerializeField] private List<GameObject> _fires = new();

    private void Awake()
    {
        SetupFires();
    }

    public void SetupFires()
    {
        _fires.ForEach(f => f.SetActive(false));
    }

    public void SetIncident(Incident incident)
    {
        if (incident != null)
        {
            incident.OnIntensityChanged -= OnIntensityChanged;
        }

        if (incident == null)
        {
            return;
        }
        
        Incident = incident;

        Incident.OnIntensityChanged += OnIntensityChanged;
    }

    private void OnIntensityChanged(Incident incident)
    {
        SetIncidentIntensityStep(incident.Intensity);
    }

    public void SetIncidentIntensityStep(int intensity)
    {
        for (int i = 0; i < _fires.Count; i++)
        {
            _fires[i].SetActive(i < intensity);
        }
    }
}
