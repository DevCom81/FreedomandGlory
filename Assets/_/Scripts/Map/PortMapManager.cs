using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PortMapManager : MonoBehaviour
{
    public static PortMapManager Instance { get; private set; }

    [Header("References")]
    [SerializeField] private GraphicRaycaster graphicRaycaster;
    [SerializeField] private EventSystem eventSystem;

    [Header("Navigation")]
    [Tooltip("Touche pour revenir à la carte principale")]
    [SerializeField] private KeyCode returnToMainMapKey = KeyCode.Escape;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Trouver automatiquement les composants si non assignés
        if (graphicRaycaster == null)
            graphicRaycaster = FindFirstObjectByType<GraphicRaycaster>();

        if (eventSystem == null)
            eventSystem = FindFirstObjectByType<EventSystem>();
    }

    private void Update()
    {
        HandleClick();
        HandleReturnToMainMap();
    }

    private void HandleClick()
    {
        if (!Input.GetMouseButtonDown(0))
            return;

        // Utiliser le système de raycast UI pour détecter les clics sur les UI elements
        PointerEventData pointerData = new PointerEventData(eventSystem);
        pointerData.position = Input.mousePosition;

        var results = new System.Collections.Generic.List<RaycastResult>();
        graphicRaycaster.Raycast(pointerData, results);

        // Chercher un PortLocationClickable dans les résultats
        foreach (var result in results)
        {
            PortLocationClickable location = result.gameObject.GetComponent<PortLocationClickable>();
            if (location != null)
            {
                OnLocationClicked(location);
                return;
            }
        }

        // Fallback : essayer aussi avec Physics2D pour les colliders non-UI
        Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(mouseWorldPos, Vector2.zero);

        if (hit.collider != null)
        {
            PortLocationClickable location = hit.collider.GetComponent<PortLocationClickable>();
            if (location != null)
            {
                OnLocationClicked(location);
            }
        }
    }

    private void HandleReturnToMainMap()
    {
        // Vérifier si la touche de retour est pressée
        if (Input.GetKeyDown(returnToMainMapKey))
        {
            ReturnToMainMap();
        }
    }

    private void OnLocationClicked(PortLocationClickable location)
    {
        if (location.IsLocked)
        {
            Debug.Log($"Location locked: {location.DisplayName}");
            return;
        }

        Debug.Log($"Location selected: {location.DisplayName} ({location.LocationId})");

        // Ouvrir le background correspondant
        if (BackgroundManager.Instance != null)
        {
            BackgroundManager.Instance.OpenLocation(location.LocationId);
        }
        else
        {
            Debug.LogWarning("BackgroundManager.Instance not found! Cannot open location background.");
        }
    }

    /// <summary>
    /// Revient à la carte principale. Peut être appelé depuis un bouton UI.
    /// </summary>
    public void ReturnToMainMap()
    {
        if (BackgroundManager.Instance != null)
        {
            BackgroundManager.Instance.ReturnToMainMap();
        }
        else
        {
            Debug.LogWarning("BackgroundManager.Instance not found! Cannot return to main map.");
        }
    }
}

