using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

/// <summary>
/// Popup UI qui s'affiche quand un trésor est looté.
/// Affiche l'icône, le nom et un message de félicitation.
/// </summary>
public class LootPopupUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject popupPanel;
    [SerializeField] private Image treasureIcon;
    [SerializeField] private TextMeshProUGUI treasureNameText;
    [SerializeField] private TextMeshProUGUI messageText;
    
    [Header("Settings")]
    [SerializeField] private string messagePrefix = "Bravo vous avez trouvé :";
    [SerializeField] private float displayDuration = 2f;
    [SerializeField] private float fadeInDuration = 0.3f;
    [SerializeField] private float fadeOutDuration = 0.3f;
    
    [Header("Animation")]
    [SerializeField] private bool useScaleAnimation = true;
    [SerializeField] private AnimationCurve scaleCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    
    private CanvasGroup canvasGroup;
    private RectTransform rectTransform;
    private Coroutine currentAnimation;
    private MonoBehaviour coroutineRunner;
    
    private void Awake()
    {
        if (popupPanel == null)
            popupPanel = gameObject;
        
        canvasGroup = popupPanel.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = popupPanel.AddComponent<CanvasGroup>();
        
        rectTransform = popupPanel.GetComponent<RectTransform>();
        
        // IMPORTANT: Le GameObject avec ce script doit être ACTIF pour démarrer les coroutines
        // Seul le popupPanel (enfant) peut être inactif
        if (!gameObject.activeInHierarchy)
        {
            Debug.LogWarning("[LootPopupUI] Le GameObject doit être actif pour démarrer les coroutines. Activation automatique...");
            gameObject.SetActive(true);
        }
        
        // Trouver un GameObject actif pour démarrer les coroutines
        // Chercher le Canvas parent (toujours actif) ou utiliser ce GameObject
        Canvas parentCanvas = GetComponentInParent<Canvas>();
        if (parentCanvas != null && parentCanvas.gameObject.activeInHierarchy)
        {
            coroutineRunner = parentCanvas.GetComponent<MonoBehaviour>();
            if (coroutineRunner == null)
                coroutineRunner = parentCanvas.gameObject.AddComponent<LootPopupCoroutineRunner>();
        }
        else
        {
            // Utiliser ce GameObject (qui doit être actif)
            coroutineRunner = this;
        }
        
        // Cacher le popup au démarrage (mais garder le GameObject parent actif)
        if (popupPanel != null && popupPanel != gameObject)
        {
            popupPanel.SetActive(false);
        }
    }
    
    /// <summary>
    /// Affiche le popup avec les informations du trésor looté.
    /// </summary>
    public void ShowLoot(SO_Treasure treasure)
    {
        if (treasure == null)
        {
            Debug.LogWarning("[LootPopupUI] Tentative d'afficher un trésor null");
            return;
        }
        
        ShowMessage(treasure, null);
    }
    
    /// <summary>
    /// Affiche un message personnalisé (pour les erreurs, messages d'info, etc.).
    /// </summary>
    public void ShowMessage(string customMessage, Sprite iconSprite = null, Color? iconColor = null)
    {
        ShowMessage(null, customMessage, iconSprite, iconColor);
    }
    
    /// <summary>
    /// Affiche le popup avec un trésor ou un message personnalisé.
    /// </summary>
    private void ShowMessage(SO_Treasure treasure, string customMessage = null, Sprite iconSprite = null, Color? iconColor = null)
    {
        // Arrêter l'animation en cours si elle existe
        if (currentAnimation != null && coroutineRunner != null)
        {
            coroutineRunner.StopCoroutine(currentAnimation);
        }
        
        // S'assurer que le coroutineRunner est actif
        if (coroutineRunner == null)
        {
            Canvas parentCanvas = GetComponentInParent<Canvas>();
            if (parentCanvas != null)
            {
                coroutineRunner = parentCanvas.GetComponent<MonoBehaviour>();
                if (coroutineRunner == null)
                    coroutineRunner = parentCanvas.gameObject.AddComponent<LootPopupCoroutineRunner>();
            }
            else
            {
                coroutineRunner = this;
                if (!gameObject.activeInHierarchy)
                {
                    gameObject.SetActive(true);
                }
            }
        }
        
        // Configurer l'UI
        if (treasure != null)
        {
            SetupUI(treasure);
        }
        else if (!string.IsNullOrEmpty(customMessage))
        {
            SetupCustomMessage(customMessage, iconSprite, iconColor);
        }
        else
        {
            Debug.LogWarning("[LootPopupUI] Aucun trésor ni message personnalisé fourni");
            return;
        }
        
        // Démarrer l'animation depuis le coroutineRunner actif
        if (coroutineRunner != null)
        {
            currentAnimation = coroutineRunner.StartCoroutine(ShowAndHideCoroutine());
        }
        else
        {
            Debug.LogError("[LootPopupUI] Impossible de démarrer la coroutine : aucun coroutineRunner disponible");
        }
    }
    
    private void SetupUI(SO_Treasure treasure)
    {
        // Configurer l'icône
        if (treasureIcon != null)
        {
            if (treasure.icon != null)
            {
                treasureIcon.sprite = treasure.icon;
                treasureIcon.gameObject.SetActive(true);
                treasureIcon.color = Color.white;
            }
            else
            {
                // Si pas d'icône, utiliser la couleur de fallback
                treasureIcon.sprite = null;
                treasureIcon.color = treasure.fallbackColor;
                treasureIcon.gameObject.SetActive(true);
            }
        }
        
        // Configurer le nom
        if (treasureNameText != null)
        {
            treasureNameText.text = treasure.displayName;
        }
        
        // Configurer le message
        if (messageText != null)
        {
            messageText.text = $"{messagePrefix} {treasure.displayName}";
        }
    }
    
    private void SetupCustomMessage(string customMessage, Sprite iconSprite = null, Color? iconColor = null)
    {
        // Configurer l'icône (optionnel pour les messages personnalisés)
        if (treasureIcon != null)
        {
            if (iconSprite != null)
            {
                treasureIcon.sprite = iconSprite;
                treasureIcon.gameObject.SetActive(true);
                treasureIcon.color = iconColor ?? Color.white;
            }
            else
            {
                // Cacher l'icône si pas fournie
                treasureIcon.gameObject.SetActive(false);
            }
        }
        
        // Cacher le nom du trésor pour les messages personnalisés
        if (treasureNameText != null)
        {
            treasureNameText.text = "";
            treasureNameText.gameObject.SetActive(false);
        }
        
        // Configurer le message personnalisé
        if (messageText != null)
        {
            messageText.text = customMessage;
        }
    }
    
    private IEnumerator ShowAndHideCoroutine()
    {
        // Activer le panel
        popupPanel.SetActive(true);
        
        // Réinitialiser les valeurs
        canvasGroup.alpha = 0f;
        if (useScaleAnimation && rectTransform != null)
        {
            rectTransform.localScale = Vector3.zero;
        }
        
        // Animation d'entrée (fade in + scale)
        float elapsed = 0f;
        while (elapsed < fadeInDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeInDuration;
            
            canvasGroup.alpha = t;
            
            if (useScaleAnimation && rectTransform != null)
            {
                float scale = scaleCurve.Evaluate(t);
                rectTransform.localScale = Vector3.one * scale;
            }
            
            yield return null;
        }
        
        // État final de l'entrée
        canvasGroup.alpha = 1f;
        if (useScaleAnimation && rectTransform != null)
        {
            rectTransform.localScale = Vector3.one;
        }
        
        // Attendre la durée d'affichage
        yield return new WaitForSeconds(displayDuration);
        
        // Animation de sortie (fade out + scale)
        elapsed = 0f;
        Vector3 startScale = rectTransform != null ? rectTransform.localScale : Vector3.one;
        
        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeOutDuration;
            
            canvasGroup.alpha = 1f - t;
            
            if (useScaleAnimation && rectTransform != null)
            {
                float scale = Mathf.Lerp(1f, 0f, t);
                rectTransform.localScale = startScale * scale;
            }
            
            yield return null;
        }
        
        // État final de la sortie
        canvasGroup.alpha = 0f;
        if (useScaleAnimation && rectTransform != null)
        {
            rectTransform.localScale = Vector3.zero;
        }
        
        // Désactiver le panel
        popupPanel.SetActive(false);
        
        currentAnimation = null;
    }
    
    /// <summary>
    /// Force la fermeture du popup (utile pour fermer manuellement).
    /// </summary>
    public void Hide()
    {
        if (currentAnimation != null && coroutineRunner != null)
        {
            coroutineRunner.StopCoroutine(currentAnimation);
            currentAnimation = null;
        }
        
        if (popupPanel != null)
        {
            popupPanel.SetActive(false);
        }
    }
}

/// <summary>
/// Helper class pour démarrer les coroutines depuis le Canvas.
/// </summary>
public class LootPopupCoroutineRunner : MonoBehaviour
{
    // Classe vide, utilisée uniquement pour démarrer des coroutines
}
