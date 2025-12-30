using UnityEngine;
using System;

public class CrewManagerSelection : MonoBehaviour
{
    public static CrewManagerSelection Instance;

    [SerializeField] private int crewSize = 4;
    public StatsSO[] selectedCrew { get; private set; }

    public event Action OnCrewChanged;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance) return;

        var existing = FindFirstObjectByType<CrewManagerSelection>();
        if (existing)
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
        if (Instance && Instance != this)
        {
            Debug.LogError("Already in scene");
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        selectedCrew = new StatsSO[crewSize];
    }

    public bool IsCharacterSelected(StatsSO character)
    {
        foreach (var c in selectedCrew)
        {
            if (c == character)
                return true;
        }
        return false;
    }

    public void AssignCharacter(int slotIndex, StatsSO character)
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