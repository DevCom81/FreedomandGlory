using UnityEngine;

[DisallowMultipleComponent]
public class SideZone : MonoBehaviour
{
    [SerializeField] private BoatSide side = BoatSide.Player;
    public BoatSide Side => side;
}