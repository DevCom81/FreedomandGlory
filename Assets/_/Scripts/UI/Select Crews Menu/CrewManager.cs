using UnityEngine;
using System.Collections.Generic;

public class CrewManager : MonoBehaviour
{
    public static CrewManager Instance;

    public List<CharacterData> selectedCrew = new List<CharacterData>();

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SetCrew(List<CharacterData> crew)
    {
        selectedCrew = crew;
    }
}