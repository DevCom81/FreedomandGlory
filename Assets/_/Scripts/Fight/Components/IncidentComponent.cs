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
        SetIncident(incident);
    }

    public void SetIncident(Incident incident)
    {
        if (Incident != null)
        {
            Incident.IntensityChanged -= OnIntensityChanged;
            Incident.IncidentEnabled -= Activate;
            Incident.IncidentCompleted -= Deactivate;
        }
        
        if (incident == null)
        {
            return;
        }

        Incident = incident;

        Incident.IntensityChanged += OnIntensityChanged;
        Incident.IncidentEnabled += Activate;
        Incident.IncidentCompleted += Deactivate;
    }

    protected virtual void OnIntensityChanged()
    {
        SetIncidentIntensityStep(Incident.Intensity);
    }

    public abstract void SetIncidentIntensityStep(int _incidentIntensity);
}
