using UnityEngine;

public class BoatPlateform : MonoBehaviour, IInputMouseLeftClick
{
    [SerializeField] public CrewsManager CrewsManager { get; private set; }

    public void OnLeftClick(Vector3 position)
    {
        
    }

    public void MouseRightClick(Vector3 position)
    {
        
    }
}
