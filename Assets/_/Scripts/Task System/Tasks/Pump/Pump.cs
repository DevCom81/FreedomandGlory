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
    [SerializeField] private float pumpedAmountPerSecond = 15f;
    [SerializeField] private float bucketTickSeconds = 0.25f;
    [field: SerializeField] public int waterBucketsReward { get; private set; } = 1;

    public BoatSide Side => side;

    private TaskClickableObject _task;
    private float _bucketTimer;
    private bool activate = false;

    private void Awake()
    {
        _task = GetComponent<TaskClickableObject>();
        SetUseIcon(false);
    }

    private void Update()
    {
        if (!activate && _task.isOccupied)
            Activate();

        if (activate && !_task.isOccupied)
            Deactivate();

        if (!activate)
            return;

        PumpWater();
        HandleBucketReward();
    }

    private void PumpWater()
    {
        BoatStateManager.Instance.PumpWater(side, pumpedAmountPerSecond * Time.deltaTime);
    }

    private void HandleBucketReward()
    {
        _bucketTimer += Time.deltaTime;
        int bucketsToAdd = Mathf.FloorToInt(_bucketTimer / bucketTickSeconds);

        if (bucketsToAdd > 0)
        {
            _bucketTimer -= bucketsToAdd * bucketTickSeconds;
            ResourceManager.Instance.AddResource(ResourceType.WaterBucket, bucketsToAdd * waterBucketsReward, side);
        }
    }

    private void SetUseIcon(bool active)
    {
        if (useIcon) useIcon.SetActive(active);
    }

    private void Activate()
    {
        activate = true;
        StepTriggers.Instance?.OnPumpUsed();
        SetUseIcon(true);
    }

    private void Deactivate()
    {
        activate = false;
        _bucketTimer = 0;
        SetUseIcon(false);
    }

    private void OnDisable()
    {
        Deactivate();
    }
}
