using Fight;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BoatHUD : MonoBehaviour
{
    [field: SerializeField] public Slider HitPointsSlider { get; private set; }
    [field: SerializeField] public Slider FloodPointsSlider { get; private set; }
    [field: SerializeField] public TextMeshProUGUI Incidents { get; private set; }
    [field: SerializeField] public TextMeshProUGUI Tasks { get; private set; }
    [field: SerializeField] public GameObject TaskList { get; private set; }
    [field: SerializeField] public GameObject IncidentTaskList { get; private set; }
    [field: SerializeField] public GameObject IncidentList { get; private set; }
    [field: SerializeField] public GameObject TaskPrefab { get; private set; }

    public Boat Boat { get; private set; }

    public void Initialize(Boat boat)
    {
        Boat = boat;

        HitPointsSlider.maxValue = boat.HitPoints.Max;
        FloodPointsSlider.maxValue = boat.FloodPoints.Max;

        HitPointsSlider.value = boat.HitPoints.Value;
        FloodPointsSlider.value = boat.FloodPoints.Value;

        Incidents.text = boat.Incidents.Length.ToString();
        Tasks.text = boat.Tasks.Length.ToString();

        foreach (var zone in boat.Zones)
        {
            zone.TaskAdded += OnTaskAdded;
            foreach (var task in zone.Tasks)
            {
                OnTaskAdded(task);
            }

            zone.IncidentAdded += OnIncidentAdded;
        }

        boat.HitPointsChanged += SetHitPoints;
        boat.HitPointsChanged += SetHitPoints;

        boat.FloodPointsChanged += SetFloodPoints;
        boat.FloodPointsChanged += SetFloodPoints;
    }

    private void OnIncidentAdded(Incident incident)
    {
        Incidents.text = Boat.Incidents.Length.ToString();
    }

    public void OnTaskAdded(Task task)
    {
        if (task.Incident != null)
        {
            OnIncidentTaskAdded(task);
            return;
        }
        
        GameObject instance = Instantiate(TaskPrefab, TaskList.transform);
        task.OnTaskProgressed += task =>
        {
            instance.GetComponentInChildren<Slider>().value = task.Progress;
        };
    }

    private void OnIncidentTaskAdded(Task task)
    {
        Incident incident = task.Incident;
        
        GameObject taskInstance = Instantiate(TaskPrefab, IncidentTaskList.transform);
        task.OnTaskProgressed += task =>
        {
            taskInstance.GetComponentInChildren<Slider>().value = task.Progress;
        };
        
        GameObject incidentInstance = Instantiate(TaskPrefab, IncidentList.transform);
        SetIncidentText(incidentInstance, incident);
        incident.IncidentPerformed += incident =>
        {
            incidentInstance.GetComponentInChildren<Slider>().value = incident.TimerEffect.GetProgress();
        };
        incident.IntensityChanged += incident => SetIncidentText(incidentInstance, incident);
        
        incident.IncidentCompleted += incident =>
        {
            Destroy(incidentInstance);
            Destroy(taskInstance);
            Incidents.text = Boat.Incidents.Length.ToString();
        };
    }

    public void SetIncidentText(GameObject incidentInstance, Incident incident)
    {
        incidentInstance.GetComponentInChildren<TextMeshProUGUI>().text = $"{incident.DataIncident.Name} level {incident.Intensity}";
    }

    public void SetMaxHitPoints(float value)
    {
        HitPointsSlider.maxValue = value;
    }

    public void SetMaxFloodPoints(float value)
    {
        FloodPointsSlider.maxValue = value;
    }

    public void SetHitPoints(float _)
    {
        HitPointsSlider.value = Boat.HitPoints.Value;
    }

    public void SetFloodPoints(float _)
    {
        FloodPointsSlider.value = Boat.FloodPoints.Value;
    }

    public void SetIncidents(string incidents)
    {
        Incidents.text = incidents;
    }

    public void SetTasks(string tasks)
    {
        Tasks.text = tasks;
    }
}
