using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Script à attacher à un bouton UI pour revenir à la carte principale.
/// </summary>
[RequireComponent(typeof(Button))]
public class ReturnToMainMapButton : MonoBehaviour
{
    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(OnButtonClicked);
        }
    }

    private void OnDestroy()
    {
        if (button != null)
        {
            button.onClick.RemoveListener(OnButtonClicked);
        }
    }

    private void OnButtonClicked()
    {
        if (PortMapManager.Instance != null)
        {
            PortMapManager.Instance.ReturnToMainMap();
        }
        else
        {
            Debug.LogWarning("PortMapManager.Instance not found! Cannot return to main map.");
        }
    }
}


