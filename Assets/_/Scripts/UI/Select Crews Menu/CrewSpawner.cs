using UnityEngine;

public class CrewSpawner : MonoBehaviour
{
    public CrewPositionSpawn[] crewPositionSpawns;

    void Start()
    {
        var manager = CrewManager.Instance;
        if (manager == null || crewPositionSpawns == null) return;

        var crew = manager.selectedCrew;
        if (crew == null) return;

        int count = Mathf.Min(crew.Length, crewPositionSpawns.Length);
        for (int i = 0; i < count; i++)
        {
            var data = crew[i];
            if (data != null && data.prefab != null)
            {
                crewPositionSpawns[i].Spawn(data.prefab);
            }
        }
    }
}