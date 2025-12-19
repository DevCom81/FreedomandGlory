using UnityEngine;

public class CrewSpawner : MonoBehaviour
{
    public CrewPositionSpawn[] crewPositionSpawns;

    void Start()
    {
        var crew = CrewManagerSelection.Instance.selectedCrew;

        for (int i = 0; i < crewPositionSpawns.Length; i++)
        {
            if (crew[i] == null)
                continue;

            crewPositionSpawns[i].Spawn(crew[i].prefab);
        }
    }
}