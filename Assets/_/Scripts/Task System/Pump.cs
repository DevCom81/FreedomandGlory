using System.Resources;
using UnityEngine;
using Fight;

[RequireComponent(typeof(TaskClickableObject))]
public class Pump : MonoBehaviour
{
    [Header("Pompe")]
    [SerializeField] private BoatSide side = BoatSide.Player;
    [SerializeField] private float pumpedAmount = 15f;
    [field : SerializeField] public float minPumpRestart { get; private set; } = 10f;

    [Header("Reward")]
    [field : SerializeField] public int waterBucketsReward { get; private set; } = 1;

    public BoatSide Side => side;
    public float PumpedAmount => pumpedAmount;
    }
