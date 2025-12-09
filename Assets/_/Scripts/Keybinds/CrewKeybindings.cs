using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "CrewKeybindings",
    menuName = "Input/Crew Keybindings",
    order = 0)]
public class CrewKeybindings : ScriptableObject
{
    [Tooltip("Key used to select each crew slot. Index 0 = first crew slot, etc.")]
    [SerializeField]
    private List<KeyCode> _crewSelectionKeys = new List<KeyCode>()
    {
        KeyCode.Alpha1,
        KeyCode.Alpha2,
        KeyCode.Alpha3,
        KeyCode.Alpha4,
        KeyCode.Alpha5,
        KeyCode.Alpha6,
        KeyCode.Alpha7,
        KeyCode.Alpha8,
        KeyCode.Alpha9,
        KeyCode.Alpha0,
    };

    public IReadOnlyList<KeyCode> CrewSelectionKeys => _crewSelectionKeys;

    public KeyCode GetKeyForCrewIndex(int index)
    {
        if (index < 0 || index >= _crewSelectionKeys.Count)
            return KeyCode.None;

        return _crewSelectionKeys[index];
    }

    public void SetKeyForCrewIndex(int index, KeyCode newKey)
    {
        if (index < 0)
            return;

        while (index >= _crewSelectionKeys.Count)
        {
            _crewSelectionKeys.Add(KeyCode.None);
        }

        _crewSelectionKeys[index] = newKey;
    }
}
