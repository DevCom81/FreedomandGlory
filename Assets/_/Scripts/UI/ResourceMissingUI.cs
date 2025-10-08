using BattleShip;
using Fight;
using TMPro;
using UnityEngine;

public class ResourceMissingUI : MonoBehaviour
{
    [field: SerializeField] public TextMeshProUGUI MissingResourceText { get; private set; }
    [field: SerializeField] public float DurationVisible { get; set; } = 3f;
    public float CurrentTime { get; set; } = 0f;

    public void Initialize(Zone[] zones, TimeManager timeManager, CrewComponent [] crews)
    {
        MissingResourceText.gameObject.SetActive(false);

        foreach (var zone in zones)
        {
            foreach (var task in zone.Tasks)
            {
                task.TaskStartFailed += () => OnTaskStartFailed(task);
            }
        }

        foreach (var crew in crews)
        {
            crew.TaskAssignFailed += tc => OnTaskStartFailed(tc.Task);
        }

        // TODO : The animation should be replace by a real animation system
        timeManager.TimeUpdated += deltaTime =>
        {
            CurrentTime += deltaTime;
            MissingResourceText.gameObject.SetActive(CurrentTime < DurationVisible);
        };
        MissingResourceText.text = "";
    }

    public void OnTaskStartFailed(Task task)
    {
        if (task.Requirement != null)
        {
            MissingResourceText.text = $"Resource <u>{task.Requirement.Name}</u> is missing to assign at the task <u>{task.Name}</u>";
            MissingResourceText.gameObject.SetActive(true);
        }
        else
        {
            MissingResourceText.gameObject.SetActive(false);
        }
        CurrentTime = 0f;
    }
}