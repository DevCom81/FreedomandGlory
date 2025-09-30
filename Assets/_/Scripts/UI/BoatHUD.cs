using System.Collections.Generic;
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
    [field: SerializeField] public TaskProgressUI TaskPrefab { get; private set; }
    [field: SerializeField] public LayoutGroup ResourceLayout { get; private set; }
    private readonly List<(TextMeshProUGUI, Resource)> _resourceValues = new();
    [field: SerializeField] public TaskProgressUI TaskUI { get; private set; }
    [field: SerializeField] public TaskProgressUI TaskUI2 { get; private set; }
    [field: SerializeField] public TaskProgressUI TaskUI3 { get; private set; }

    public Fight.Boat Boat { get; private set; }

    public void Initialize(Fight.Boat boat)
    {
        Boat = boat;

        HitPointsSlider.maxValue = boat.HitPoints.Max;
        FloodPointsSlider.maxValue = boat.FloodPoints.Max;

        HitPointsSlider.value = boat.HitPoints.Value;
        FloodPointsSlider.value = boat.FloodPoints.Value;

        InitializeResourceUI();

        UpdateTaskCounts();

        if(TaskUI != null)
        {
            TaskUI.GetComponent<Canvas>().enabled = false;
        }   

        foreach (var zone in boat.Zones)
        {
            zone.TaskAdded += OnTaskAdded;
            foreach (var task in zone.Tasks)
            {
                // OnTaskAdded(task);
                OnConnectTask(task);
            }

            zone.IncidentAdded += OnIncidentAdded;
            foreach (var incident in zone.Incidents)
            {
                // OnIncidentAdded(incident);
            }
        }

        boat.HitPointsChanged += SetHitPoints;
        boat.HitPointsChanged += SetHitPoints;

        

        boat.FloodPointsChanged += SetFloodPoints;
        boat.FloodPointsChanged += SetFloodPoints;
    }

    public void OnConnectTask(Task task)
    {
        if(TaskUI == null) return;
        task.TaskProgressed += () =>
        {
            // TaskUI.GetComponent<Canvas>().enabled = true;
            TaskUI.TaskProgressSlider.value = task.TimerTask.NormalizedProgress();
        };

        task.TaskCompleted += () =>
        {
            TaskUI.GetComponent<Canvas>().enabled = false;
        };
    }

    public void InitializeResourceUI()
    {
        foreach (var resource in Boat.DataBoat.Resources)
        {
            TextMeshProUGUI instance = new GameObject().AddComponent<TextMeshProUGUI>();
            instance.transform.SetParent(ResourceLayout.transform);
            instance.transform.localScale = Vector3.one;
            instance.text = $"{resource.Name}: {Boat.GetResourceAmount(resource)}";
            instance.fontSize = 14;
            _resourceValues.Add((instance, resource));
        }
    }

    private TaskProgressUI InstantiateTaskProgressUI(Transform parent)
    {
        return Instantiate(TaskPrefab, parent, false);
    }

    public void OnTaskAdded(Task task)
    {
        Transform taskListTransform = TaskList.transform;
        if (task.Incident != null)
        {
            taskListTransform = IncidentTaskList.transform;
        }

        TaskProgressUI instance = InstantiateTaskProgressUI(taskListTransform);
        instance.TaskNameText.text = $"{task.DataTask.Name}";

        task.TaskProgressed += () => instance.TaskProgressSlider.value = 1 - task.TimerTask.NormalizedProgress();
        task.TaskCompleted += UpdateResourceCounts;

        instance.gameObject.SetActive(task.Enabled);

        task.TaskEnabled += () =>
        {
          instance.gameObject.SetActive(true);
          UpdateTaskCounts();
        };
        task.TaskDisabled += () =>
        {
          instance.gameObject.SetActive(false);
          UpdateTaskCounts();
        };
        
        
        UpdateTaskCounts();
    }

    private void OnIncidentAdded(Incident incident)
    {
        TaskProgressUI incidentTextInstance = InstantiateTaskProgressUI(IncidentList.transform);
        incidentTextInstance.SetIncidentText(incidentTextInstance, incident);

        incidentTextInstance.gameObject.SetActive(incident.Enable);
        
        incident.IncidentProgressed += () => incidentTextInstance.TaskProgressSlider.value = incident.TimerEffect.NormalizedProgress();
        incident.IntensityChanged += () => incidentTextInstance.SetIncidentText(incidentTextInstance, incident);
        incident.IncidentCompleted += () =>
        {
            incidentTextInstance.gameObject.SetActive(false);
            UpdateTaskCounts();
        };
        incident.IncidentEnabled += () =>
        {
            incidentTextInstance.gameObject.SetActive(true);
            UpdateTaskCounts();
        };

        UpdateTaskCounts();
    }

    private void UpdateTaskCounts()
    {
        TaskIncidentsQuantity.text = Boat.Tasks.Count(t => t.Incident != null).ToString();
        Incidents.text = Boat.Incidents.Length.ToString();
        Tasks.text = Boat.Tasks.Count(t => t.Incident == null).ToString();
    }

    private void UpdateResourceCounts()
    {
        foreach (var entry in _resourceValues)
        {
            entry.Item1.text = $"{entry.Item2.Name}: {Boat.GetResourceAmount(entry.Item2)}";
        }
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
