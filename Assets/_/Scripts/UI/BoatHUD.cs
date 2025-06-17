using System.Linq;
using Fight;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BoatHUD : MonoBehaviour
{
    [field: SerializeField] public Slider HitPointsSlider { get; private set; }
    [field: SerializeField] public Slider FloodPointsSlider { get; private set; }
    
    [field: SerializeField] public TextMeshProUGUI TaskIncidentsQuantity { get; private set; }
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

        UpdateTaskCounts();

        foreach (var zone in boat.Zones)
        {
            zone.TaskAdded += OnTaskAdded;
            foreach (var task in zone.Tasks)
            {
                OnTaskAdded(task);
            }
        }

        boat.HitPointsChanged += SetHitPoints;
        boat.HitPointsChanged += SetHitPoints;

        boat.FloodPointsChanged += SetFloodPoints;
        boat.FloodPointsChanged += SetFloodPoints;
    }

    public void OnTaskAdded(Task task)
    {
        if (task.Incident != null)
        {
            OnIncidentTaskAdded(task);
            return;
        }
        
        GameObject instance = Instantiate(TaskPrefab, TaskList.transform);
        instance.GetComponentInChildren<TextMeshProUGUI>().text = $"{task.DataTask.Name}";
        task.OnTaskProgressed += task =>
        {
            instance.GetComponentInChildren<Slider>().value = task.Progress;
        };
    }

    private void OnIncidentTaskAdded(Task task)
    {
        Incident incident = task.Incident;
        
        GameObject taskTextInstance = Instantiate(TaskPrefab, IncidentTaskList.transform);
        taskTextInstance.GetComponentInChildren<TextMeshProUGUI>().text = $"{task.DataTask.Name}";
        task.OnTaskProgressed += task =>
        {
            taskTextInstance.GetComponentInChildren<Slider>().value = task.Progress;
        };
        
        GameObject incidentTextInstance = Instantiate(TaskPrefab, IncidentList.transform);
        SetIncidentText(incidentTextInstance, incident);
        incident.IncidentPerformed += incident =>
        {
            incidentTextInstance.GetComponentInChildren<Slider>().value = incident.TimerEffect.GetProgress();
        };
        incident.IntensityChanged += incident => SetIncidentText(incidentTextInstance, incident);
        
        incident.IncidentCompleted += incident =>
        {
            Destroy(incidentTextInstance);
            Destroy(taskTextInstance);
            UpdateTaskCounts();
        };

        UpdateTaskCounts();
    }

    private void SetIncidentText(GameObject incidentTextInstance, Incident incident)
    {
        incidentTextInstance.GetComponentInChildren<TextMeshProUGUI>().text = $"{incident.DataIncident.Name} level {incident.Intensity}";
    }

    private void UpdateTaskCounts()
    {
        TaskIncidentsQuantity.text = Boat.Tasks.Count(t => t.Incident != null).ToString();
        Incidents.text = Boat.Incidents.Length.ToString();
        Tasks.text = Boat.Tasks.Count(t => t.Incident == null).ToString();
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
