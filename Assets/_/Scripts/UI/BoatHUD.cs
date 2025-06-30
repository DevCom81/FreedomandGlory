using System.Linq;
using Fight;
using TMPro;
using UnityEngine;
using UnityEngine.Pool;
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

    private ObjectPool<TaskProgressUI> _taskProgressPool;
    [SerializeField] private int _poolSize = 10;

    public Boat Boat { get; private set; }

    public void Initialize(Boat boat)
    {
        Boat = boat;

        _taskProgressPool = new ObjectPool<TaskProgressUI>(
            createFunc: () => Instantiate(TaskPrefab),
            actionOnGet: (ui) => ui.gameObject.SetActive(true),
            actionOnRelease: (ui) => ui.gameObject.SetActive(false),
            collectionCheck: false,
            defaultCapacity: _poolSize
        );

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
            
            zone.IncidentAdded += OnIncidentAdded;
        }

        boat.HitPointsChanged += SetHitPoints;
        boat.HitPointsChanged += SetHitPoints;

        boat.FloodPointsChanged += SetFloodPoints;
        boat.FloodPointsChanged += SetFloodPoints;
    }

    private TaskProgressUI GetPooledTaskProgressUI(Transform parent)
    {
        var instance = _taskProgressPool.Get();
        instance.transform.SetParent(parent, false);
        return instance;
    }

    public void OnTaskAdded(Task task)
    {
        Transform instanceParent = TaskList.transform;
        if (task.Incident != null)
        {
            instanceParent = IncidentTaskList.transform;
        }
        
        TaskProgressUI instance = GetPooledTaskProgressUI(instanceParent);
        instance.TaskNameText.text = $"{task.DataTask.Name}";
        task.OnTaskProgressed += task =>
        {
            instance.TaskProgressSlider.value = task.Progress;
        };
        
        if (task.Incident != null)
        {
            OnIncidentTaskAdded(task, instance);
        }
        
        UpdateTaskCounts();
    }
    
    private void OnIncidentTaskAdded(Task task, TaskProgressUI taskUI)
    {
        Incident incident = task.Incident;
        
        incident.IncidentCompleted += incident =>
        {
            _taskProgressPool.Release(taskUI);
            UpdateTaskCounts();
        };
    }
    
    private void OnIncidentAdded(Incident incident)
    {
        TaskProgressUI incidentTextInstance = GetPooledTaskProgressUI(IncidentList.transform);
        incidentTextInstance.SetIncidentText(incidentTextInstance, incident);
        incident.IncidentProgressed += incident =>
        {
            incidentTextInstance.TaskProgressSlider.value = incident.TimerEffect.NormalizedProgress();
        };
        incident.IntensityChanged += incident => incidentTextInstance.SetIncidentText(incidentTextInstance, incident);
        
        incident.IncidentCompleted += incident =>
        {
            _taskProgressPool.Release(incidentTextInstance);
            UpdateTaskCounts();
        };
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
