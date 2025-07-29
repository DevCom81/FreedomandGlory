using Fight;
using UnityEngine;

public abstract class IncidentComponent : MonoBehaviour
{
    public Incident Incident { get; private set; }
    [field: SerializeField] public TaskComponent TaskFixComponent { get; private set; }
    [field: SerializeField] public IncidentData DataIncident { get; private set; }

    public virtual void Activate()
    {
        TaskFixComponent.Task.SetEnable(true);
        TaskFixComponent.gameObject.SetActive(true);
    }

    public virtual void Deactivate()
    {
        TaskFixComponent.Task.SetEnable(false);
        TaskFixComponent.gameObject.SetActive(false);
    }

    public virtual void Initialize(Incident incident)
    {
        Incident = incident;
        Incident.IntensityChanged += OnIntensityChanged;
        Incident.IncidentEnabled += incident => Activate();
        Incident.IncidentCompleted += incident => Deactivate();
        if (Incident.Enable)
            throw new PillowException("Incident should not be enabled at initialization");
        
        Deactivate();
    }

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

    public abstract void SetIncidentIntensityStep(int _incidentIntensity);
}
