using UnityEngine;

[RequireComponent(typeof(TaskClickableObject))]
public class RudderStation : MonoBehaviour
{
    [SerializeField] private BoatSide side = BoatSide.Player;

    private TaskClickableObject _task;
    private bool _lastOccupied;

    private void Awake()
    {
        _task = GetComponent<TaskClickableObject>();
        _lastOccupied = _task.isOccupied;
    }

    private void Update()
    {
        if (BoatStateManager.Instance == null) return;

        bool occupied = _task.isOccupied;
        if (occupied != _lastOccupied)
        {
            BoatStateManager.Instance.SetRudderManned(side, occupied);

            // ✅ Tutorial trigger when someone gets on the rudder
            if (occupied && side == BoatSide.Player && StepTriggers.Instance != null)
            {
                TutorialManager tm = FindAnyObjectByType<TutorialManager>();
                if (tm != null && tm.TutorialActive && !tm.ShouldBlockAction("UseRudder"))
                {
                    StepTriggers.Instance.OnRudderManned();
                }
            }

            _lastOccupied = occupied;
        }
    }

    private void OnDisable()
    {
        if (BoatStateManager.Instance != null)
            BoatStateManager.Instance.SetRudderManned(side, false);
    }
}
