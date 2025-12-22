using UnityEngine;
using Fight;

[RequireComponent(typeof(TaskClickableObject))]
public class Pump : MonoBehaviour
{
    [Header("Pompe")]
    [SerializeField] private BoatSide side = BoatSide.Player;
    [SerializeField] private float pumpedAmount = 15f;
    [field: SerializeField] public float minPumpRestart { get; private set; } = 10f;

    [Header("Reward")]
    [field: SerializeField] public int waterBucketsReward { get; private set; } = 1;

    [Header("Continuous")]
    [SerializeField] private float pumpInterval = 0.5f;

    public BoatSide Side => side;
    public float PumpedAmount => pumpedAmount;

    private TaskClickableObject _task;
    private float _timer;

    private void Awake()
    {
        _task = GetComponent<TaskClickableObject>();
    }

    private void Update()
    {
        if (BoatStateManager.Instance == null) return;
        if (!_task.isOccupied) { _timer = 0f; return; }

        if (BoatStateManager.Instance.GetBoat(side).waterAmount <= minPumpRestart) return;

        _timer += Time.deltaTime;
        if (_timer < pumpInterval) return;
        _timer = 0f;

        float removed = BoatStateManager.Instance.PumpWater(side, pumpedAmount);

        if (removed > 0f)
        {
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
        _timer = 0f;
    }
}
