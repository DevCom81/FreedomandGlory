using UnityEngine;



public class BoatPlateformComponent : MonoBehaviour, IInputMouseRightClick
{
    [field: SerializeField] public CrewsManager CrewsManager { get; private set; }

    public void OnRightClick(Vector3 position)
    {
        if (!CrewsManager)
        {
            return;
        }
        
        var currentCrewSelected = CrewsManager.GetCurrentCrewSelected();
        CrewsManager.MoveCrewToPosition(position, currentCrewSelected);
    }
}