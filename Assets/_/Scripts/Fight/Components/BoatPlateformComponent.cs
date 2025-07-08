using UnityEngine;
using UnityEngine.Assertions;


public class BoatPlateformComponent : MonoBehaviour, IInputMouseRightClick
{
    [field: SerializeField] public CrewsManager CrewsManager { get; private set; }

    public void OnRightClick(Vector3 position)
    {
        Assert.IsNotNull(CrewsManager, "CrewsManager is not assigned in BoatPlateformComponent.");
        
        var currentCrewSelected = CrewsManager.GetCurrentCrewSelected();
        CrewsManager.MoveCrewToPosition(position, currentCrewSelected);
    }
}