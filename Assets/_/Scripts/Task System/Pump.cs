using UnityEngine;

[RequireComponent(typeof(TaskClickableObject))]
public class Pump : MonoBehaviour
{
    [Header("Pompe")]
    [SerializeField] private BoatSide side = BoatSide.Player;
    [SerializeField] private float pumpedAmount = 15f;

    public BoatSide Side => side;
    public float PumpedAmount => pumpedAmount;
}