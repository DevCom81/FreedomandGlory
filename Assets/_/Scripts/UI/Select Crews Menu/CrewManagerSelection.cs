using UnityEngine;
using System;

public class CrewManagerSelection : MonoBehaviour
{
    public static CrewManagerSelection Instance;

    [SerializeField] private int crewSize = 4;
    public CharacterData[] selectedCrew;

    public event Action OnCrewChanged;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null) return;

        var existing = FindFirstObjectByType<CrewManagerSelection>();
        if (existing != null)
        {
            Instance = existing;
            DontDestroyOnLoad(existing.gameObject);
            return;
        }

        var go = new GameObject("CrewManager");
        Instance = go.AddComponent<CrewManagerSelection>();
        DontDestroyOnLoad(go);
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        selectedCrew = new CharacterData[crewSize];
    }


    public bool IsCharacterSelected(CharacterData character)
    {
        foreach (var c in selectedCrew)
        {
            if (c == character)
                return true;
        }
        return false;
    }

    public void AssignCharacter(int slotIndex, CharacterData character)
    {
        if (slotIndex < 0 || slotIndex >= selectedCrew.Length) return;

        selectedCrew[slotIndex] = character;
        OnCrewChanged?.Invoke();
    }
    public void RemoveCharacter(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= selectedCrew.Length) return;

        selectedCrew[slotIndex] = null;
        OnCrewChanged?.Invoke();
    }
}