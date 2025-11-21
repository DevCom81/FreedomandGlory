using UnityEngine;

[DisallowMultipleComponent]
public class LeakZone : MonoBehaviour
{
    [SerializeField] private BoatSide side = BoatSide.Player;
    public BoatSide Side => side;
}