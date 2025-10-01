using Fight;
using UnityEngine;

public abstract class IncidentComponent : MonoBehaviour
{
    public Incident Incident { get; private set; }
    [field: SerializeField] public TaskComponent TaskFixComponent { get; private set; }
    [field: SerializeField] public IncidentData DataIncident { get; private set; }
    [field: SerializeField] public VFXImpact VFXImpact { get; private set; }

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
        SetIncident(incident);

        if (Incident.Enable)
            throw new PillowException("Incident should not be enabled at initialization");

        Deactivate();
        VFXImpact.StopVFX();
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
