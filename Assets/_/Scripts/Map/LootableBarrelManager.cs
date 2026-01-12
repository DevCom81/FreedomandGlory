using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Gestionnaire pour détecter les clics sur les zones lootables (LootableBarrel).
/// Fonctionne de manière similaire à PortMapManager.
/// </summary>
public class LootableBarrelManager : MonoBehaviour
{
    public static LootableBarrelManager Instance { get; private set; }
    
    [Header("References")]
    [SerializeField] private GraphicRaycaster graphicRaycaster;
    [SerializeField] private EventSystem eventSystem;
    
    [Header("Cursor")]
    [SerializeField] private Texture2D hoverCursor;
    [SerializeField] private Vector2 hoverCursorHotspot = Vector2.zero;
    [SerializeField] private CursorMode cursorMode = CursorMode.Auto;
    
    private LootableBarrel currentHovered;
    private LootableBarrelUI currentHoveredUI;
    private bool isHoverCursorActive = false;
    private Texture2D defaultCursor;
    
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
        
        // Sauvegarder le curseur par défaut
        defaultCursor = null; // Unity utilise null pour le curseur par défaut
    }
    
    private void Update()
    {
        HandleClick();
        HandleHover();
    }
    
    private void HandleClick()
    {
        if (!Input.GetMouseButtonDown(0))
            return;
        
        // Vérifier d'abord les UI (GraphicRaycaster)
        if (graphicRaycaster != null && eventSystem != null)
        {
            
            PointerEventData pointerData = new PointerEventData(eventSystem)
            {
                position = Input.mousePosition
            };
            
            var results = new System.Collections.Generic.List<RaycastResult>();
            graphicRaycaster.Raycast(pointerData, results);
            
            // Si on clique sur de l'UI, ne pas traiter le clic sur le monde
            if (results.Count > 0)
            {
                // Vérifier si on clique sur un LootableBarrel ou LootableBarrelUI dans l'UI
                foreach (var result in results)
                {
                    // Essayer d'abord la version UI (pour Canvas)
                    var lootableUI = result.gameObject.GetComponentInParent<LootableBarrelUI>();
                    if (lootableUI != null)
                    {
                        OnBarrelUIClicked(lootableUI);
                        return;
                    }
                    
                    // Ensuite la version normale (pour monde 2D)
                    var lootable = result.gameObject.GetComponent<LootableBarrel>();
                    if (lootable == null)
                        lootable = result.gameObject.GetComponentInParent<LootableBarrel>();
                    if (lootable == null)
                        lootable = result.gameObject.GetComponentInChildren<LootableBarrel>();
                    
                    if (lootable != null)
                    {
                        OnBarrelClicked(lootable);
                        return;
                    }
                }
            }
        }
        
        // Détection 2D avec Physics2D (pour les SpriteRenderer avec Collider2D)
        if (Camera.main == null)
            return;
        
        Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Collider2D col = Physics2D.OverlapPoint(mouseWorldPos);
        
        if (col == null)
            return;
        
        var barrel = col.GetComponent<LootableBarrel>();
        if (barrel == null)
            barrel = col.GetComponentInParent<LootableBarrel>();
        if (barrel == null)
            barrel = col.GetComponentInChildren<LootableBarrel>();
        
        if (barrel != null)
        {
            OnBarrelClicked(barrel);
        }
    }
    
    private void HandleHover()
    {
        LootableBarrel hovered = null;
        LootableBarrelUI hoveredUI = null;
        
        // Vérifier d'abord les UI
        if (graphicRaycaster != null && eventSystem != null)
        {
            PointerEventData pointerData = new PointerEventData(eventSystem)
            {
                position = Input.mousePosition
            };
            
            var results = new System.Collections.Generic.List<RaycastResult>();
            graphicRaycaster.Raycast(pointerData, results);
            
            foreach (var r in results)
            {
                // Essayer d'abord la version UI
                hoveredUI = r.gameObject.GetComponentInParent<LootableBarrelUI>();
                if (hoveredUI != null)
                    break;
                
                // Ensuite la version normale
                hovered = r.gameObject.GetComponentInParent<LootableBarrel>();
                if (hovered != null)
                    break;
            }
        }
        
        // Si rien trouvé dans l'UI, vérifier le monde 2D
        if (hovered == null && hoveredUI == null && Camera.main != null)
        {
            Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Collider2D col = Physics2D.OverlapPoint(mouseWorldPos);
            
            if (col != null)
            {
                hovered = col.GetComponentInParent<LootableBarrel>();
            }
        }
        
        // Mettre à jour le hover (gérer les deux types)
        bool hasHover = hovered != null || hoveredUI != null;
        bool sameHover = (hovered == currentHovered) || (hoveredUI != null && hoveredUI == currentHoveredUI);
        
        if (sameHover)
            return;
        
        if (currentHovered != null)
        {
            currentHovered.SetHovered(false);
        }
        if (currentHoveredUI != null)
        {
            currentHoveredUI.SetHovered(false);
        }
        
        currentHovered = hovered;
        currentHoveredUI = hoveredUI;
        
        if (currentHovered != null)
        {
            currentHovered.SetHovered(true);
        }
        if (currentHoveredUI != null)
        {
            currentHoveredUI.SetHovered(true);
        }
        
        // Mettre à jour le curseur
        SetHoverCursor(hasHover);
    }
    
    private void OnBarrelClicked(LootableBarrel barrel)
    {
        if (barrel == null)
            return;
        
        barrel.OnLoot();
    }
    
    private void OnBarrelUIClicked(LootableBarrelUI barrel)
    {
        if (barrel == null)
            return;
        
        barrel.OnLoot();
    }
    
    private void SetHoverCursor(bool active)
    {
        if (isHoverCursorActive == active)
            return;
        
        isHoverCursorActive = active;
        
        if (active && hoverCursor != null)
        {
            Cursor.SetCursor(hoverCursor, hoverCursorHotspot, cursorMode);
        }
        else
        {
            Cursor.SetCursor(defaultCursor, Vector2.zero, cursorMode);
        }
    }
    
    private void OnDisable()
    {
        if (currentHovered != null)
        {
            currentHovered.SetHovered(false);
            currentHovered = null;
        }
        if (currentHoveredUI != null)
        {
            currentHoveredUI.SetHovered(false);
            currentHoveredUI = null;
        }
        SetHoverCursor(false);
    }
}
