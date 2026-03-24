using Codice.Client.BaseCommands.BranchExplorer;
using UnityEngine;

public class CrewSpawner : MonoBehaviour
{
    public CrewPositionSpawn[] crewPositionSpawns;

    void OnEnable()
    {
        CrewManagerSelection.Instance.OnCrewChanged += Refresh;
        Refresh();
    }

    void OnDisable()
    {
        if (CrewManagerSelection.Instance != null)
            CrewManagerSelection.Instance.OnCrewChanged -= Refresh;
    }

    void Refresh()
    {
        foreach (var slot in crewPositionSpawns)
        {
            foreach (Transform child in slot.transform)
                Destroy(child.gameObject);
        }

        var crew = CrewManagerSelection.Instance.selectedCrew;

        for (int i = 0; i < crewPositionSpawns.Length; i++)
        {
            if (crew[i] == null || crew[i].prefab == null)
                continue;

            crewPositionSpawns[i].Spawn(crew[i].prefab);
            if (crew[i].characterID == "Twin") crewPositionSpawns[i].Spawn(crew[i].secondTwinPrefab, true);
        }
    }
}
