using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CrewKeybindingRowUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text crewLabel;
    [SerializeField] private TMP_Text keyText;
    [SerializeField] private Button keyButton;

    private int _crewIndex;
    private Action<int> _onRebindRequested;

    public void Initialize(int crewIndex, KeyCode initialKey, Action<int> onRebindRequested)
    {
        _crewIndex = crewIndex;
        _onRebindRequested = onRebindRequested;

        if (crewLabel != null)
            crewLabel.text = $"Crew {_crewIndex + 1}";

        SetKeyDisplay(initialKey);

        if (keyButton != null)
        {
            keyButton.onClick.RemoveListener(OnButtonClicked);
            keyButton.onClick.AddListener(OnButtonClicked);
        }
    }

    private void OnDestroy()
    {
        if (keyButton != null)
            keyButton.onClick.RemoveListener(OnButtonClicked);
    }

    private void OnButtonClicked()
    {
        _onRebindRequested?.Invoke(_crewIndex);
    }

    public void SetKeyDisplay(KeyCode key)
    {
        if (keyText == null)
            return;

        keyText.text = KeyCodeToFriendlyString(key);
    }

    public void SetListeningDisplay()
    {
        if (keyText == null)
            return;

        keyText.text = "Press a key...";
    }

    private string KeyCodeToFriendlyString(KeyCode key)
    {
        switch (key)
        {
            case KeyCode.Alpha0: return "0";
            case KeyCode.Alpha1: return "1";
            case KeyCode.Alpha2: return "2";
            case KeyCode.Alpha3: return "3";
            case KeyCode.Alpha4: return "4";
            case KeyCode.Alpha5: return "5";
            case KeyCode.Alpha6: return "6";
            case KeyCode.Alpha7: return "7";
            case KeyCode.Alpha8: return "8";
            case KeyCode.Alpha9: return "9";
        }

        return key.ToString();
    }

    public void SetKeyDisplayLabel(string label, KeyCode fallbackKey)
    {
        if (keyText == null)
            return;

        if (!string.IsNullOrEmpty(label))
        {
            keyText.text = label.ToUpperInvariant();
        }
        else
        {
            keyText.text = KeyCodeToFriendlyString(fallbackKey);
        }
    }
}
