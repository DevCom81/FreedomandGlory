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
            foreach (var incident in zone.Incidents)
            {
                OnIncidentAdded(incident);
            }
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
    
    private void OnTaskEnabled(Task task)
    {
        Transform instanceParent = TaskList.transform;
        if (task.Incident != null)
        {
            instanceParent = IncidentTaskList.transform;
        }

        TaskProgressUI instance = GetPooledTaskProgressUI(instanceParent);
        instance.TaskNameText.text = $"{task.DataTask.Name}";
        
        System.Action<Task> progressHandler = t =>
        {
            instance.TaskProgressSlider.value = t.Progress;
        };
        task.TaskProgressed += progressHandler;

        System.Action<Task> disabledHandler = null;
        disabledHandler = t =>
        {
            task.TaskProgressed -= progressHandler;
            //TODO: task.TaskDisabled -= disabledHandler;
            _taskProgressPool.Release(instance);
            UpdateTaskCounts();
        };
        //TODO: task.TaskDisabled += disabledHandler;

        UpdateTaskCounts();
    }

    public void OnTaskAdded(Task task)
    {
        OnTaskEnabled(task);
        //TODO: Remove previous line and uncomment the following lines
        /*if (task.Enabled)
        {
            OnTaskEnabled(task);
        }
        task.TaskEnabled += OnTaskEnabled;*/
    }
    
    private void OnIncidentEnabled(Incident incident)
    {
        TaskProgressUI incidentTextInstance = GetPooledTaskProgressUI(IncidentList.transform);
        incidentTextInstance.SetIncidentText(incidentTextInstance, incident);

        System.Action<Incident> progressedHandler = i =>
        {
            incidentTextInstance.TaskProgressSlider.value = i.TimerEffect.NormalizedProgress();
        };
        incident.IncidentProgressed += progressedHandler;

         System.Action<Incident> intensityHandler = i =>
        {
            incidentTextInstance.SetIncidentText(incidentTextInstance, i);
        };
        incident.IntensityChanged += intensityHandler;

        System.Action<Incident> completedHandler = null;
        completedHandler = i =>
        {
            incident.IncidentProgressed -= progressedHandler;
            incident.IntensityChanged -= intensityHandler;
            incident.IncidentCompleted -= completedHandler;
            _taskProgressPool.Release(incidentTextInstance);
            UpdateTaskCounts();
        };
        incident.IncidentCompleted += completedHandler;

        UpdateTaskCounts();
    }
    
    private void OnIncidentAdded(Incident incident)
    {
        if (incident.Enable)
        {
            OnIncidentEnabled(incident);
        }
        incident.IncidentEnabled += OnIncidentEnabled;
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
