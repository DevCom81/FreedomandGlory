using UnityEngine;
using Fight;

[RequireComponent(typeof(TaskClickableObject))]
public class Pump : MonoBehaviour
{
    [Header("Pump Settings")]
    [SerializeField] private BoatSide side = BoatSide.Player;

    [Header("UI")]
    [SerializeField] private GameObject useIcon;

    [Header("Pump Values")]
    [SerializeField] private float pumpedAmount = 15f;

    [SerializeField] private float pumpTickSeconds = 0.25f;

    [field: SerializeField] public float minPumpRestart { get; private set; } = 10f;
    [field: SerializeField] public int waterBucketsReward { get; private set; } = 1;

    public BoatSide Side => side;
    public float PumpedAmount => pumpedAmount;

    private TaskClickableObject _task;
    private float _accumulated;

    private void Awake()
    {
        _task = GetComponent<TaskClickableObject>();
        if (pumpTickSeconds <= 0f) pumpTickSeconds = 0.1f;
    }

    private void Update()
    {
        if (BoatStateManager.Instance == null) return;

        bool occupied = _task.isOccupied;

        if (useIcon) useIcon.SetActive(occupied);

        if (!occupied)
        {
            _accumulated = 0f;
            return;
        }

        if (BoatStateManager.Instance.GetBoat(side).waterAmount <= minPumpRestart)
            return;

        _accumulated += Time.deltaTime;

        while (_accumulated >= pumpTickSeconds)
        {
            _accumulated -= pumpTickSeconds;

            float removed = BoatStateManager.Instance.PumpWater(side, pumpedAmount);
            if (removed <= 0f)
                break;

            ResourceManager.Instance.AddResource(ResourceType.WaterBucket, waterBucketsReward, side);

            if (side == BoatSide.Player && StepTriggers.Instance != null)
            {
                TutorialManager tm = FindAnyObjectByType<TutorialManager>();
                if (tm != null && tm.TutorialActive && !tm.ShouldBlockAction("PumpWater"))
                {
                    StepTriggers.Instance.OnPumpUsed();
                }
            }
        }
    }

    private void OnDisable()
    {
        _accumulated = 0f;
        if (useIcon) useIcon.SetActive(false);
    }
}
