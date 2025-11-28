using System.Resources;
using UnityEngine;
using Fight;

[RequireComponent(typeof(TaskClickableObject))]
public class Pump : MonoBehaviour
{
    [Header("Pompe")]
    [SerializeField] private BoatSide side = BoatSide.Player;
    [SerializeField] private float pumpedAmount = 15f;

    [Header("Reward")]
    [SerializeField] private int waterBucketsReward = 1;

    private TaskClickableObject task;

    public BoatSide Side => side;
    public float PumpedAmount => pumpedAmount;
    
    // Convert BoatSide to TeamAffiliation
    private TeamAffiliation GetTeamAffiliation()
    {
        return side == BoatSide.Player ? TeamAffiliation.Player : TeamAffiliation.Enemy;
    }

    private void Awake()
    {
        task = GetComponent<TaskClickableObject>();
        task.OnTaskEnd += HandleTaskEnd;
    }

    private void OnDestroy()
    {
        if (task != null)
            task.OnTaskEnd -= HandleTaskEnd;
    }

    private void HandleTaskEnd()
    {
        if (BoatStateManager.Instance != null)
        {
            BoatStateManager.Instance.PumpWater(side, pumpedAmount);
        }

        if (ResourceManager.Instance != null && waterBucketsReward > 0)
        {
            ResourceManager.Instance.AddWaterBuckets(waterBucketsReward, GetTeamAffiliation());
        }

    }
}
