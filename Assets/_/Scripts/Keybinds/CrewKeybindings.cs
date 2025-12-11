using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "CrewKeybindings",
    menuName = "Input/Crew Keybindings",
    order = 0)]
public class CrewKeybindings : ScriptableObject
{
    [Header("Shorcut Keys")]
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

    [Header("Forbidden Keys")]
    [Tooltip("Key that are forbidden to select a crew slot.")]
    [SerializeField]
    private List<KeyCode> _forbiddenKeys = new List<KeyCode>()
    {
        KeyCode.Escape,
        KeyCode.Return,
        KeyCode.KeypadEnter,
        KeyCode.Backspace,
        KeyCode.Tab,
        KeyCode.LeftShift,
        KeyCode.RightShift,
        KeyCode.LeftControl,
        KeyCode.RightControl,
        KeyCode.LeftAlt,
        KeyCode.RightAlt,
        KeyCode.Mouse0,
        KeyCode.Mouse1,
        KeyCode.Mouse2,
        KeyCode.Mouse3,
        KeyCode.Mouse4,
        KeyCode.Mouse5,
        KeyCode.Mouse6,
        KeyCode.LeftArrow,
        KeyCode.RightArrow,
        KeyCode.UpArrow,
        KeyCode.DownArrow,
        KeyCode.CapsLock,
        KeyCode.ScrollLock,
        KeyCode.Numlock,
    };

    public IReadOnlyList<KeyCode> ForbiddenKeys => _forbiddenKeys;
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
