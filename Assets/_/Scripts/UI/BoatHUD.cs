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
    [field: SerializeField] public GameObject TaskPrefab { get; private set; }

    public void AddTask(Task task)
    {
        task.OnTaskCompleted += _ => Destroy(Instantiate(TaskPrefab, TaskList.transform));
    }

    public void SetHitPoints(float value)
    {
        HitPointsSlider.value = value;
    }

    public void SetFloodPoints(float value)
    {
        FloodPointsSlider.value = value;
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
