using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Assets.SimpleLocalization.Scripts;

/// <summary>
/// Affiche un disclaimer bêta au démarrage de la scène MainMenu.
/// Le disclaimer disparaît quand l'utilisateur clique n'importe où.
/// </summary>
public class BetaDisclaimer : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject disclaimerPanel;
    [SerializeField] private TextMeshProUGUI disclaimerText;
    [SerializeField] private Image backgroundImage;
    
    [Header("Settings")]
    [SerializeField] private bool showOnStart = true;
    [SerializeField] private float fadeInDuration = 0.5f;
    [SerializeField] private float fadeOutDuration = 0.3f;
    
    [Header("Localization")]
    [SerializeField] private string disclaimerLocalizationKey = "BetaDisclaimer_Text";
    
    [Header("Main Menu Reference")]
    [SerializeField] private GameObject mainMenuContent;
    [SerializeField] private bool hideMainMenuDuringDisclaimer = true;
    
    private CanvasGroup canvasGroup;
    private bool isShowing = false;
    
    private void Awake()
    {
        // Créer le CanvasGroup si nécessaire
        if (disclaimerPanel != null)
        {
            canvasGroup = disclaimerPanel.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = disclaimerPanel.AddComponent<CanvasGroup>();
            }
        }
        
        // S'abonner aux changements de langue
        LocalizationManager.OnLocalizationChanged += UpdateDisclaimerText;
    }
    
    private void OnDestroy()
    {
        // Se désabonner des changements de langue
        LocalizationManager.OnLocalizationChanged -= UpdateDisclaimerText;
    }
    
    private void Start()
    {
        // S'assurer que le panel est actif avant de démarrer les coroutines
        if (disclaimerPanel != null)
        {
            disclaimerPanel.SetActive(true);
        }
        
        if (showOnStart)
        {
            ShowDisclaimer();
        }
        else
        {
            HideDisclaimerImmediate();
        }
    }
    
    private void Update()
    {
        // Détecter un clic n'importe où pour fermer le disclaimer
        if (isShowing && Input.GetMouseButtonDown(0))
        {
            HideDisclaimer();
        }
    }
    
    /// <summary>
    /// Affiche le disclaimer avec une animation de fondu
    /// </summary>
    public void ShowDisclaimer()
    {
        if (disclaimerPanel == null)
        {
            Debug.LogWarning("[BetaDisclaimer] DisclaimerPanel n'est pas assigné !");
            return;
        }
        
        // Masquer le menu principal si nécessaire
        if (hideMainMenuDuringDisclaimer && mainMenuContent != null)
        {
            mainMenuContent.SetActive(false);
        }
        
        // S'assurer que le panel est actif avant de démarrer les coroutines
        disclaimerPanel.SetActive(true);
        isShowing = true;
        
        // Configurer le texte traduit
        UpdateDisclaimerText();
        
        // Attendre une frame pour s'assurer que le GameObject est complètement actif
        StartCoroutine(DelayedFadeIn());
    }
    
    private IEnumerator DelayedFadeIn()
    {
        // Attendre une frame pour s'assurer que le GameObject est actif
        yield return null;
        StartCoroutine(FadeIn());
    }
    
    /// <summary>
    /// Cache le disclaimer avec une animation de fondu
    /// </summary>
    public void HideDisclaimer()
    {
        if (!isShowing) return;
        
        StartCoroutine(FadeOut());
    }
    
    /// <summary>
    /// Cache le disclaimer immédiatement sans animation
    /// </summary>
    private void HideDisclaimerImmediate()
    {
        if (disclaimerPanel != null)
        {
            disclaimerPanel.SetActive(false);
        }
        
        // Réafficher le menu principal si nécessaire
        if (hideMainMenuDuringDisclaimer && mainMenuContent != null)
        {
            mainMenuContent.SetActive(true);
        }
        
        isShowing = false;
    }
    
    private IEnumerator FadeIn()
    {
        if (canvasGroup == null) yield break;
        
        canvasGroup.alpha = 0f;
        float elapsed = 0f;
        
        while (elapsed < fadeInDuration)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsed / fadeInDuration);
            yield return null;
        }
        
        canvasGroup.alpha = 1f;
    }
    
    private IEnumerator FadeOut()
    {
        if (canvasGroup == null)
        {
            HideDisclaimerImmediate();
            yield break;
        }
        
        float elapsed = 0f;
        float startAlpha = canvasGroup.alpha;
        
        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, elapsed / fadeOutDuration);
            yield return null;
        }
        
        canvasGroup.alpha = 0f;
        HideDisclaimerImmediate();
    }
    
    /// <summary>
    /// Met à jour le texte du disclaimer avec la traduction actuelle
    /// </summary>
    private void UpdateDisclaimerText()
    {
        if (disclaimerText != null)
        {
            try
            {
                // Utiliser le système de traduction
                string translatedText = LocalizationManager.Localize(disclaimerLocalizationKey);
                disclaimerText.text = translatedText;
            }
            catch (System.Exception e)
            {
                // Si la clé n'existe pas, utiliser le texte par défaut
                Debug.LogWarning($"[BetaDisclaimer] Clé de traduction '{disclaimerLocalizationKey}' introuvable. Utilisation du texte par défaut. Erreur: {e.Message}");
                disclaimerText.text = "Ce jeu est une démo et une bêta, le développement est toujours en cours.\n\n" +
                                      "Vos retours sont super importants pour nous ! Rejoignez notre Discord pour partager bugs et idées.\n\n" +
                                      "Pour la note Steam, soyez indulgents : on est encore en dev et on améliore le jeu grâce à vous";
            }
        }
    }
}

