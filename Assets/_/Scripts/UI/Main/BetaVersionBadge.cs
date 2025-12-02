using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Badge "Beta Version" affiché en bas à droite de l'écran
/// </summary>
public class BetaVersionBadge : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI badgeText;
    [SerializeField] private Image backgroundImage;
    
    [Header("Settings")]
    [SerializeField] private string badgeLabel = "Beta Version";
    [SerializeField] private Color backgroundColor = new Color(0.2f, 0.2f, 0.2f, 0.8f);
    [SerializeField] private Color textColor = Color.white;
    [SerializeField] private int fontSize = 14;
    
    private void Start()
    {
        SetupBadge();
    }
    
    private void SetupBadge()
    {
        // Configurer le texte
        if (badgeText != null)
        {
            badgeText.text = badgeLabel;
            badgeText.color = textColor;
            badgeText.fontSize = fontSize;
            badgeText.alignment = TextAlignmentOptions.Center;
        }
        
        // Configurer le fond
        if (backgroundImage != null)
        {
            backgroundImage.color = backgroundColor;
        }
        
        // Positionner en bas à droite
        RectTransform rectTransform = GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            // Ancrage en bas à droite
            rectTransform.anchorMin = new Vector2(1f, 0f);
            rectTransform.anchorMax = new Vector2(1f, 0f);
            rectTransform.pivot = new Vector2(1f, 0f);
            
            // Position avec offset depuis le coin
            rectTransform.anchoredPosition = new Vector2(-10f, 10f);
            
            // Taille du badge
            rectTransform.sizeDelta = new Vector2(120f, 30f);
        }
    }
    
    /// <summary>
    /// Permet de changer le texte du badge depuis l'inspecteur ou le code
    /// </summary>
    public void SetBadgeText(string text)
    {
        badgeLabel = text;
        if (badgeText != null)
        {
            badgeText.text = text;
        }
    }
}

