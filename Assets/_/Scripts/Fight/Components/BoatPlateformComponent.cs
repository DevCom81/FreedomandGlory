using UnityEngine;

public class BoatPlateformComponent : MonoBehaviour, IInputMouseRightClick
{
    [field: SerializeField] public CrewsManager CrewsManager { get; private set; }

    public void OnRightClick(Vector3 position, IInputInterraction interraction = null)
    {
        if (!CrewsManager)
        {
            throw new System.NullReferenceException("CrewsManager is not assigned in BoatPlateformComponent.");
        }
        
        var currentCrewSelected = CrewsManager.GetCurrentCrewSelected();
        CrewsManager.MoveCrewToPosition(position, currentCrewSelected, interraction);
    }
}