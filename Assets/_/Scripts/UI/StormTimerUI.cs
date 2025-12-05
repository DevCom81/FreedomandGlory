using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// UI simple et fiable pour afficher le timer de la tempête.
/// Se remplit au début, se vide automatiquement au fil du temps.
/// </summary>
public class StormTimerUI : MonoBehaviour
{
    [Header("UI Components")]
    [SerializeField] private Slider timerSlider;
    [SerializeField] private Image fillImage;
    [SerializeField] private TextMeshProUGUI timeText;

    [Header("Colors")]
    [SerializeField] private Color normalColor = Color.green;
    [SerializeField] private Color warningColor = Color.yellow;
    [SerializeField] private Color criticalColor = new Color(0.99f, 0.24f, 0.24f, 1f);

    [Header("Thresholds")]
    [SerializeField] private float warningThreshold = 30f;
    [SerializeField] private float criticalThreshold = 10f;

    private BattleStormTimerManager timerManager;

    private void Awake()
    {
        // Auto assign si pas configuré
        if (timerSlider == null)
            timerSlider = GetComponentInChildren<Slider>();

        if (timeText == null && timerSlider != null)
            timeText = timerSlider.GetComponentInChildren<TextMeshProUGUI>();

        if (fillImage == null && timerSlider != null)
        {
            Transform fill = timerSlider.transform.Find("Fill Area/Fill");
            if (fill != null)
                fillImage = fill.GetComponent<Image>();
        }
    }

    private void Start()
    {
        timerManager = FindObjectOfType<BattleStormTimerManager>();

        if (timerManager == null)
        {
            Debug.LogError("[StormTimerUI] Aucun BattleStormTimerManager trouvé dans la scène !");
            enabled = false;
            return;
        }

        // Config slider
        timerSlider.minValue = 0f;
        timerSlider.maxValue = timerManager.TimerDuration;
        timerSlider.value = timerManager.TimerDuration; // Full au début
        timerSlider.interactable = false;

        // Assigner FillRect au slider
        if (fillImage != null)
            timerSlider.fillRect = fillImage.rectTransform;

        // Couleur initiale
        if (fillImage != null)
            fillImage.color = normalColor;

        // S'abonner aux événements
        BattleStormTimerManager.OnTimeRemainingChanged += OnTimeRemainingChanged;

        // Mise à jour initiale
        UpdateTimerDisplay(timerManager.TimeRemaining);
    }

    private void OnDestroy()
    {
        BattleStormTimerManager.OnTimeRemainingChanged -= OnTimeRemainingChanged;
    }

    private void OnTimeRemainingChanged(float timeRemaining)
    {
        UpdateTimerDisplay(timeRemaining);
    }

    /// <summary>
    /// Met à jour la barre + texte + couleur.
    /// </summary>
    private void UpdateTimerDisplay(float timeRemaining)
    {
        // Slider = temps restant (Unity calcule automatiquement le remplissage)
        timerSlider.value = timeRemaining;

        // Affichage texte
        if (timeText != null)
        {
            int m = Mathf.FloorToInt(timeRemaining / 60);
            int s = Mathf.FloorToInt(timeRemaining % 60);
            timeText.text = $"{m:00}:{s:00}";
        }

        // Gestion couleur
        if (fillImage != null)
        {
            if (timeRemaining <= criticalThreshold)
                fillImage.color = criticalColor;
            else if (timeRemaining <= warningThreshold)
                fillImage.color = warningColor;
            else
                fillImage.color = normalColor;
        }
    }
}
