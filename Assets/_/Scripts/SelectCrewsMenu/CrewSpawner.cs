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

            bool isDefaultCrew = crew[i].character == Character.Matelot1 || crew[i].character == Character.Matelot2 || crew[i].character == Character.Matelot3;

            if (!CrewHelper.IsUnlocked(crew[i].character) && !isDefaultCrew)
            {
                Debug.Log($"Perso non debloque ignore: {crew[i].character}");
                continue;
            }

            GameObject instance = crewPositionSpawns[i].Spawn(crew[i].prefab);
            if (crew[i].characterID == "Twin") crewPositionSpawns[i].Spawn(crew[i].secondTwinPrefab, true);

            if (instance == null) continue;

            // Bind spawned runtime crew to its stats identity for task speed scaling.
            var ai = instance.GetComponentInChildren<AIController>();
            if (ai != null)
                ai.SetStatsCharacter(crew[i].character);
        }
    }
}
