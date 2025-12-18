using UnityEngine;

public class CrewSpawner : MonoBehaviour
{
    public CrewPositionSpawn[] crewPositionSpawns;

    void Start()
    {
        var crew = CrewManager.Instance.selectedCrew;

        for (int i = 0; i < crew.Count && i < crewPositionSpawns.Length; i++)
        {
            crewPositionSpawns[i].Spawn(crew[i].prefab);
        }
    }
}