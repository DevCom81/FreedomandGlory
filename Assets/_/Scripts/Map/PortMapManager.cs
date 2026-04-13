using Narration;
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

    [Header("Cursor")]
    [SerializeField] private Texture2D defaultCursor;
    [SerializeField] private Texture2D hoverCursor;
    [SerializeField] private Vector2 hoverCursorHotspot = Vector2.zero;
    [SerializeField] private CursorMode cursorMode = CursorMode.Auto;

    [Header("Locked Zone Feedback")]
    [SerializeField] private AudioSource uiAudioSource;
    [SerializeField] private AudioClip lockedClickSfx;
    [SerializeField] private float lockedShakeDuration = 0.15f;
    [SerializeField] private float lockedShakeStrength = 8f;

    [Header("Hotspots")]
    [SerializeField] private bool disableHotspotsWhenInsideLocation = true;

    [Header("Link to Narration")]
    [SerializeField] private SO_NarrationData sO_NarrationData;

    private PortLocationClickable[] allHotspots;
    private bool isHoverCursorActive = false;
    private PortLocationClickable currentHovered;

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

        allHotspots = FindObjectsByType<PortLocationClickable>(FindObjectsSortMode.None);
    }

    private void Update()
    {
        HandleClick();
        HandleHover();
        HandleReturnToMainMap();
    }


    private void HandleClick()
    {
        if (!Input.GetMouseButtonDown(0))
            return;

        if (graphicRaycaster != null && eventSystem != null)
        {
            PointerEventData pointerData = new PointerEventData(eventSystem)
            {
                position = Input.mousePosition
            };

            var results = new System.Collections.Generic.List<RaycastResult>();
            graphicRaycaster.Raycast(pointerData, results);

            if (results.Count > 0)
            {
                foreach (var result in results)
                {
                    var location = result.gameObject.GetComponentInParent<PortLocationClickable>();
                    if (location != null)
                    {
                        OnLocationClicked(location);
                        return;
                    }
                }

                return;
            }
        }

        if (Camera.main == null)
            return;

        Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        Collider2D col = Physics2D.OverlapPoint(mouseWorldPos);
        if (col == null)
            return;
        var loc = col.GetComponentInParent<PortLocationClickable>();
        if (loc != null)
            OnLocationClicked(loc);
    }

    private void HandleHover()
    {
        if (SceneTransitionFX.Instance != null && SceneTransitionFX.Instance.IsTransitioning)
        {
            if (currentHovered != null)
            {
                currentHovered.SetHovered(false);
                currentHovered = null;
            }

            SetHoverCursor(false);
            return;
        }

        if (graphicRaycaster == null || eventSystem == null)
            return;

        PointerEventData pointerData = new PointerEventData(eventSystem)
        {
            position = Input.mousePosition
        };

        var results = new System.Collections.Generic.List<RaycastResult>();
        graphicRaycaster.Raycast(pointerData, results);

        PortLocationClickable hovered = null;

        foreach (var r in results)
        {
            hovered = r.gameObject.GetComponentInParent<PortLocationClickable>();
            if (hovered != null)
                break;
        }

        if (hovered == currentHovered)
            return;

        if (currentHovered != null)
            currentHovered.SetHovered(false);

        currentHovered = hovered;

        if (currentHovered != null)
            currentHovered.SetHovered(true);

        SetHoverCursor(currentHovered != null);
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
        if (currentHovered != null)
        {
            currentHovered.SetHovered(false);
            currentHovered = null;
        }
        SetHoverCursor(false);

        if (location.IsLocked)
        {
            if (uiAudioSource != null && lockedClickSfx != null)
                uiAudioSource.PlayOneShot(lockedClickSfx);

            if (SceneTransitionFX.Instance != null)
                SceneTransitionFX.Instance.Shake(lockedShakeDuration, lockedShakeStrength);

            return;
        }

        // Ouvrir le background correspondant
        if (BackgroundManager.Instance != null)
        {
            if (SceneTransitionFX.Instance != null)
            {
                Vector2 clickPos = Input.mousePosition;

                SceneTransitionFX.Instance.PlayToBlackThen(
                    clickPos,
                    onBlack: () =>
                    {
                        BackgroundManager.Instance.OpenLocation(location.LocationId);
                        if (disableHotspotsWhenInsideLocation)
                            SetHotspotsActive(false);
                    }
                );
            }
            else
            {
                BackgroundManager.Instance.OpenLocation(location.LocationId);
                if (disableHotspotsWhenInsideLocation)
                    SetHotspotsActive(false);
            }
        }
        // In case location is shop, load the shop scene
        if (location.LocationId.Equals("Shop01"))
        {
            SceneLoader.Load(SceneLoader.Scene.Shop);
        }
        else
        {
            // If location is linked to a passage, load narration scene on that passage
            sO_NarrationData.CurrentPassageID = location.Passage;
            SceneLoader.Load(SceneLoader.Scene.Narration);
        }
    }

    /// <summary>
    /// Revient à la carte principale. Peut être appelé depuis un bouton UI.
    /// </summary>
    public void ReturnToMainMap()
    {
        if (SceneTransitionFX.Instance != null)
        {
            SceneTransitionFX.Instance.PlayToBlackThen(
                Vector2.zero,
                onBlack: () => BackgroundManager.Instance.ReturnToMainMap(),
                onDone: null,
                doZoom: false
            );
        }
        else
        {
            BackgroundManager.Instance.ReturnToMainMap();
        }

        if (disableHotspotsWhenInsideLocation)
            SetHotspotsActive(true);
    }

    private void SetHoverCursor(bool active)
    {
        if (isHoverCursorActive == active)
            return;

        isHoverCursorActive = active;

        if (active)
        {
            if (hoverCursor != null)
                Cursor.SetCursor(hoverCursor, hoverCursorHotspot, cursorMode);
        }
        else
        {
            Cursor.SetCursor(defaultCursor, Vector2.zero, cursorMode);
        }
    }

    private void SetHotspotsActive(bool active)
    {
        if (allHotspots == null) return;

        foreach (var h in allHotspots)
        {
            if (h == null) continue;

            h.gameObject.SetActive(active);
        }
    }

}