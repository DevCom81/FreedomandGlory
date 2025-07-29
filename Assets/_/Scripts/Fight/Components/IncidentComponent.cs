using Fight;
using UnityEngine;
using UnityEngine.Serialization;

public abstract class IncidentComponent : MonoBehaviour
{
    public Incident Incident { get; private set; }
    [field: SerializeField] public TaskComponent TaskFixComponent { get; private set; }
    [field: SerializeField] public IncidentData DataIncident { get; private set; }
    public abstract void Activate();
    public abstract void Deactivate();

    public virtual void Initialize(Incident incident)
    {
        Incident = incident;
        Incident.IntensityChanged += () => OnIntensityChanged(Incident);
        Incident.IncidentEnabled += Activate;
        Incident.IncidentCompleted += Deactivate;
    }

    public void SetIncident(Incident incident)
    {
        if (incident == null)
        {
            return;
        }

        Incident = incident;

        Incident.IntensityChanged += () => OnIntensityChanged(Incident);
    }

    protected virtual void OnIntensityChanged(Incident incident)
    {
        SetIncidentIntensityStep(incident.Intensity);
    }

    public abstract void SetIncidentIntensityStep(int _incidentIntensity);
}
