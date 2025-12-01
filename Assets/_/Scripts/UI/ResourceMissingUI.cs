using BattleShip;
using Fight;
using System.Security.AccessControl;
using TMPro;
using UnityEngine;

public class ResourceMissingUI : MonoBehaviour
{
    [field: SerializeField] public TextMeshProUGUI MissingResourceText { get; private set; }
    [field: SerializeField] public float DurationVisible { get; set; } = 3f;
    public float CurrentTime { get; set; } = 0f;

    private void Start()
    {
        if (MissingResourceText != null)
            MissingResourceText.gameObject.SetActive(false);

        CurrentTime = DurationVisible;
    }

    private void Update()
    {
        if (!MissingResourceText.gameObject.activeSelf)
            return;

        CurrentTime += Time.deltaTime;

        if (CurrentTime >= DurationVisible)
        {
            MissingResourceText.gameObject.SetActive(false);
        }
    }

    public void Initialize(Zone[] zones, TimeManager timeManager, CrewComponent[] crews)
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
            MissingResourceText.text = $"Besoin de <u>{task.Requirement.Name}</u> pour la tache <u>{task.Name}</u>";
            MissingResourceText.gameObject.SetActive(true);
        }
        else
        {
            MissingResourceText.gameObject.SetActive(false);
        }
        CurrentTime = 0f;
    }

    public void OnTaskStartFailed(TaskClickableObject clickable)
    {
        if (clickable == null)
        {
            MissingResourceText.gameObject.SetActive(false);
            return;
        }

        if (clickable.resourceNeeded != ResourceType.None)
        {
            MissingResourceText.text =
                $"Besoin de <u>{clickable.resourceNeeded}</u> pour la tache <u>{clickable.action}</u>";
            MissingResourceText.gameObject.SetActive(true);
        }
        else
        {
            MissingResourceText.gameObject.SetActive(false);
        }

        CurrentTime = 0f;
    }
}