using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;
using Assets.SimpleLocalization.Scripts;
using UnityEngine.Localization;

public class TutorialManager : MonoBehaviour
{
    [System.Serializable]
    public class TutorialStep
    {
        [Header("Step Info")]
        public string stepName;
        [Tooltip("Texte d'instruction direct (utilisé si Localization Key est vide)")]
        public string instruction;
        [Tooltip("Clé de localisation (prioritaire sur Instruction si remplie)")]
        public string localizationKey;
        public bool autoValidate = false;
        public float autoValidateDelay = 0f;

        [Header("Events")]
        public UnityEvent onStart;
        public UnityEvent onValidation;

        [Header("Highlight")]
        public GameObject highlightTarget;
        public bool highlightOnStart = true;
    }

    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI instructionText;
    [SerializeField] private GameObject tutorialPanel;
    [SerializeField] private Canvas tutorialCanvas;
    
    [Header("Final Step UI")]
    [SerializeField] private GameObject finalStepPanel;
    [SerializeField] private TextMeshProUGUI finalStepText;
    [SerializeField] private UnityEngine.UI.Button goToPlaceSceneButton;
    
    [Header("Skip Tutorial UI")]
    [SerializeField] private UnityEngine.UI.Button skipTutorialButton;
    [SerializeField] private TextMeshProUGUI skipTutorialButtonText;
    
    [Header("UI Auto-Hide Settings")]
    [SerializeField] private bool autoHideTextDuringAction = true;
    [SerializeField] private float hideTextDelay = 0.5f; // Delay before hiding text when action starts
    [SerializeField] private float showTextDelay = 2f; // Delay before showing text again after action

    [Header("Tutorial Steps")]
    [SerializeField] private List<TutorialStep> steps = new List<TutorialStep>();

    [Header("Krabouille Reaction")]
    [SerializeField] private TextMeshProUGUI krabouilleReactionText;
    [SerializeField] private float krabouilleReactionDuration = 2.5f;
    [SerializeField] private float krabouilleReactionCooldown = 1.5f;

    [Header("Settings")]
    [SerializeField] private bool startTutorialOnAwake = true;
    [SerializeField] private float panelFadeOutDuration = 2f;
    
    [Header("Incident Helper")]
    [SerializeField] private TutorialIncidentHelper incidentHelper;

    private int currentStepIndex = -1;
    private bool tutorialActive = false;
    private Dictionary<string, int> stepNameToIndex = new Dictionary<string, int>();

    private float nextKrabouilleReactionTime = 0f;
    private Coroutine krabouilleRoutine;

    public bool TutorialActive => tutorialActive;
    public int GetCurrentStepIndex() => currentStepIndex;
    public string GetCurrentStepName() => (currentStepIndex >= 0 && currentStepIndex < steps.Count) ? steps[currentStepIndex].stepName : "None";

    private void Awake()
    {
        InitializeStepDictionary();
        
        // S'abonner aux changements de langue
        LocalizationManager.OnLocalizationChanged += OnLanguageChanged;
    }
    
    private void OnDestroy()
    {
        // Se désabonner des changements de langue
        LocalizationManager.OnLocalizationChanged -= OnLanguageChanged;
    }
    
    /// <summary>
    /// Appelé quand la langue change - met à jour le texte de l'étape courante et du bouton skip
    /// </summary>
    private void OnLanguageChanged()
    {
        if (tutorialActive && currentStepIndex >= 0 && currentStepIndex < steps.Count)
        {
            UpdateInstructionText(currentStepIndex);
        }
        UpdateSkipButtonText();
    }
    
    /// <summary>
    /// Met à jour le texte du bouton Skip avec la traduction
    /// </summary>
    private void UpdateSkipButtonText()
    {
        if (skipTutorialButtonText != null)
        {
            LocalizedString s = new LocalizedString("Tutorial","Tutorial.SkipTutorial");
            string displayText = s.GetLocalizedString();
            if (!string.IsNullOrEmpty(displayText) && displayText != "Tutorial.SkipTutorial")
            {
                skipTutorialButtonText.text = displayText;
            }
            else
            {
                // Fallback si la clé n'est pas trouvée
                skipTutorialButtonText.text = "Skip Tutorial";
            }
        }
    }

    private void Start()
    {
        if (startTutorialOnAwake)
        {
            StartTutorial();
        }
    }

    private void InitializeStepDictionary()
    {
        stepNameToIndex.Clear();
        for (int i = 0; i < steps.Count; i++)
        {
            if (!string.IsNullOrEmpty(steps[i].stepName))
            {
                stepNameToIndex[steps[i].stepName] = i;
                Debug.Log($"[TutorialManager] Registered step '{steps[i].stepName}' at index {i}");
            }
            else
            {
                Debug.LogWarning($"[TutorialManager] Step at index {i} has no name!");
            }
        }
        Debug.Log($"[TutorialManager] Step dictionary initialized with {stepNameToIndex.Count} steps. Available step names: {string.Join(", ", stepNameToIndex.Keys)}");
    }

    public void StartTutorial()
    {
        if (tutorialActive)
        {
            Debug.LogWarning("[TutorialManager] Tutorial already active!");
            return;
        }

        // Validate steps list
        if (steps == null || steps.Count == 0)
        {
            Debug.LogError("[TutorialManager] No tutorial steps configured! Please add steps in the inspector.");
            return;
        }

        // Validate that all steps are not null
        for (int i = 0; i < steps.Count; i++)
        {
            if (steps[i] == null)
            {
                Debug.LogError($"[TutorialManager] Step at index {i} is null! Please configure all steps in the inspector.");
                return;
            }
        }

        tutorialActive = true;
        currentStepIndex = -1;
        
        // Ensure final step panel is hidden at start
        if (finalStepPanel != null)
        {
            finalStepPanel.SetActive(false);
        }
        
        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(true);
            
            // Configure CanvasGroup to not block raycasts (allow clicking through)
            CanvasGroup canvasGroup = tutorialPanel.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = tutorialPanel.AddComponent<CanvasGroup>();
            }
            canvasGroup.blocksRaycasts = false; // Allow clicks to pass through
            canvasGroup.interactable = false; // Disable interaction with UI elements
        }
        else
        {
            Debug.LogWarning("[TutorialManager] tutorialPanel is null! UI may not display correctly.");
        }

        if (tutorialCanvas != null)
            tutorialCanvas.gameObject.SetActive(true);
        else
        {
            Debug.LogWarning("[TutorialManager] tutorialCanvas is null! UI may not display correctly.");
        }

        // Ensure instruction text is visible and active
        if (instructionText != null)
        {
            instructionText.gameObject.SetActive(true);
        }

        // Setup skip tutorial button
        if (skipTutorialButton != null)
        {
            skipTutorialButton.onClick.RemoveAllListeners();
            skipTutorialButton.onClick.AddListener(SkipTutorial);
            skipTutorialButton.gameObject.SetActive(true);
            
            // Trouver le TextMeshProUGUI du bouton si non assigné
            if (skipTutorialButtonText == null)
            {
                skipTutorialButtonText = skipTutorialButton.GetComponentInChildren<TextMeshProUGUI>();
            }
            
            // Mettre à jour le texte du bouton avec la traduction
            UpdateSkipButtonText();
            
            // If button is inside TutorialPanel, we need to ensure it can receive clicks
            // Since TutorialPanel has blocksRaycasts = false, we need to either:
            // 1. Move button outside TutorialPanel, or
            // 2. Create a separate CanvasGroup for the button's parent container
            // For now, we'll ensure the button itself has proper settings
            // If the button is a child of TutorialPanel, it won't receive clicks
            // The user should place the button outside TutorialPanel or in a separate container
            
            // Check if button is inside TutorialPanel
            Transform buttonParent = skipTutorialButton.transform.parent;
            if (buttonParent != null && buttonParent.gameObject == tutorialPanel)
            {
                Debug.LogWarning("[TutorialManager] Skip button is inside TutorialPanel. Since TutorialPanel blocks raycasts, the button may not be clickable. Consider moving the button outside TutorialPanel or to a separate container.");
            }
            
            // Ensure button has a CanvasGroup that allows interaction
            CanvasGroup buttonCanvasGroup = skipTutorialButton.GetComponent<CanvasGroup>();
            if (buttonCanvasGroup == null)
            {
                buttonCanvasGroup = skipTutorialButton.gameObject.AddComponent<CanvasGroup>();
            }
            buttonCanvasGroup.blocksRaycasts = true; // Allow button to receive clicks
            buttonCanvasGroup.interactable = true; // Allow button interaction
            
            // Ensure button is on top (higher sorting order or later in hierarchy)
            // Move button to end of parent's children to render on top
            if (skipTutorialButton.transform.parent != null)
            {
                skipTutorialButton.transform.SetAsLastSibling();
            }
        }

        Debug.Log($"[TutorialManager] Tutorial started with {steps.Count} steps!");
        NextStep();
    }

    public void NextStep()
    {
        currentStepIndex++;
        Debug.Log($"[TutorialManager] NextStep called. Current index: {currentStepIndex}, Total steps: {steps.Count}");

        if (currentStepIndex >= steps.Count)
        {
            Debug.Log($"[TutorialManager] All steps completed! Showing final step. (currentStepIndex: {currentStepIndex}, steps.Count: {steps.Count})");
            ShowFinalStep();
            return;
        }

        StartStep(currentStepIndex);
    }

    public void StartStep(int index)
    {
        if (index < 0 || index >= steps.Count)
        {
            Debug.LogWarning($"[TutorialManager] Invalid step index: {index}");
            return;
        }

        TutorialStep step = steps[index];
        if (step == null)
        {
            Debug.LogError($"[TutorialManager] Step at index {index} is null!");
            return;
        }

        string stepName = step.stepName ?? "Unnamed";
        Debug.Log($"[TutorialManager] Starting step {index + 1}/{steps.Count}: {stepName}");

        // Update UI with localized text
        UpdateInstructionText(index);

        // Disable previous highlights
        DisableAllHighlights();

        // Enable highlight for this step
        if (step.highlightOnStart)
        {
            // Try to find highlight target if not assigned (for dynamically created objects)
            if (step.highlightTarget == null && !string.IsNullOrEmpty(stepName))
            {
                step.highlightTarget = FindHighlightTargetForStep(stepName);
            }
            
            // Safely check and use highlight target
            GameObject highlightTargetObj = step.highlightTarget != null ? step.highlightTarget.gameObject : null;
            
            if (highlightTargetObj != null)
            {
                // Verify the GameObject is still valid and active
                if (!highlightTargetObj.activeInHierarchy)
                {
                    Debug.LogWarning($"[TutorialManager] Highlight target {highlightTargetObj.name} is not active. Skipping highlight.");
                }
                else
                {
                    try
                    {
                        HighlightTarget highlight = highlightTargetObj.GetComponent<HighlightTarget>();
                        if (highlight == null)
                        {
                            highlight = highlightTargetObj.AddComponent<HighlightTarget>();
                        }
                        
                        if (highlight != null)
                        {
                            highlight.EnableHighlight();
                        }
                        else
                        {
                            Debug.LogWarning($"[TutorialManager] Failed to create HighlightTarget component on {highlightTargetObj.name}");
                        }
                    }
                    catch (System.Exception e)
                    {
                        Debug.LogError($"[TutorialManager] Exception while setting up highlight on {highlightTargetObj.name}: {e.Message}\n{e.StackTrace}");
                    }
                }
            }
            else if (step.highlightOnStart)
            {
                // Only warn if highlight was expected
                Debug.Log($"[TutorialManager] No highlight target assigned for step '{stepName}'. Highlight will be skipped.");
            }
        }

        // Invoke onStart event
        step.onStart?.Invoke();

        // Auto-validate if needed
        if (step.autoValidate)
        {
            StartCoroutine(AutoValidateStep(step.autoValidateDelay, index));
        }
    }

    private IEnumerator AutoValidateStep(float delay, int stepIndex)
    {
        yield return new WaitForSeconds(delay);
        
        // Only validate if we're still on this step
        if (currentStepIndex == stepIndex)
        {
            ValidateCurrentStep();
        }
    }

    public bool TryValidateStep(string stepName)
    {
        Debug.Log($"[TutorialManager] TryValidateStep called with stepName: '{stepName}', tutorialActive: {tutorialActive}, currentStepIndex: {currentStepIndex}, steps.Count: {steps.Count}");
        
        if (!tutorialActive)
        {
            Debug.LogWarning($"[TutorialManager] Tutorial is not active! Cannot validate step '{stepName}'.");
            return false;
        }

        if (stepNameToIndex.TryGetValue(stepName, out int stepIndex))
        {
            Debug.Log($"[TutorialManager] Step '{stepName}' found in dictionary at index {stepIndex}. Current step index: {currentStepIndex}");
            
            if (stepIndex == currentStepIndex)
            {
                Debug.Log($"[TutorialManager] Step '{stepName}' matches current step! Validating...");
                ValidateCurrentStep();
                return true;
            }
            else if (stepIndex < currentStepIndex)
            {
                // Step already completed, ignore
                Debug.Log($"[TutorialManager] Step '{stepName}' validation attempted, but this step (index {stepIndex}) was already completed. Current step is {currentStepIndex}");
                return false;
            }
            else
            {
                // Trying to validate a future step - this shouldn't happen, but log it
                string currentStepName = currentStepIndex >= 0 && currentStepIndex < steps.Count ? steps[currentStepIndex].stepName : "Unknown";
                Debug.LogWarning($"[TutorialManager] Step '{stepName}' (index {stepIndex}) validation attempted, but current step is {currentStepIndex} (step name: '{currentStepName}'). Player may be skipping steps or triggers are being called incorrectly. Make sure to complete the current step first!");
                return false;
            }
        }
        else
        {
            Debug.LogError($"[TutorialManager] Step name '{stepName}' not found in dictionary! Available steps: {string.Join(", ", stepNameToIndex.Keys)}");
            return false;
        }
    }

    public void ValidateCurrentStep()
    {
        if (currentStepIndex < 0 || currentStepIndex >= steps.Count)
        {
            Debug.LogWarning($"[TutorialManager] ValidateCurrentStep called with invalid index: {currentStepIndex} (steps.Count: {steps.Count})");
            return;
        }

        TutorialStep step = steps[currentStepIndex];
        Debug.Log($"[TutorialManager] Validating step {currentStepIndex + 1}/{steps.Count}: {step.stepName}");

        // Disable highlight
        if (step.highlightTarget != null)
        {
            HighlightTarget highlight = step.highlightTarget.GetComponent<HighlightTarget>();
            if (highlight != null)
            {
                highlight.DisableHighlight();
            }
        }

        // Invoke onValidation event
        step.onValidation?.Invoke();

        // Move to next step
        Debug.Log($"[TutorialManager] Moving to next step after validating step {currentStepIndex} ({step.stepName})");
        NextStep();
    }
    
    // Hide instruction text temporarily during actions
    public void HideInstructionTextTemporarily()
    {
        if (!autoHideTextDuringAction || instructionText == null)
            return;
            
        StartCoroutine(HideTextTemporarilyCoroutine());
    }
    
    private IEnumerator HideTextTemporarilyCoroutine()
    {
        if (instructionText == null) yield break;
        
        // Wait a bit before hiding
        yield return new WaitForSeconds(hideTextDelay);
        
        // Hide text
        if (instructionText != null)
        {
            instructionText.gameObject.SetActive(false);
        }
        
        // Wait before showing again
        yield return new WaitForSeconds(showTextDelay);
        
        // Show text again
        ShowInstructionText();
    }
    
    // Show instruction text
    public void ShowInstructionText()
    {
        if (instructionText != null)
        {
            instructionText.gameObject.SetActive(true);
        }
    }
    
    /// <summary>
    /// Met à jour le texte d'instruction avec la traduction si disponible
    /// </summary>
    private void UpdateInstructionText(int stepIndex)
    {
        if (stepIndex < 0 || stepIndex >= steps.Count)
        {
            Debug.LogWarning($"[TutorialManager] Invalid step index for UpdateInstructionText: {stepIndex}");
            return;
        }
        
        TutorialStep step = steps[stepIndex];
        if (step == null)
        {
            Debug.LogWarning($"[TutorialManager] Step at index {stepIndex} is null!");
            return;
        }
        
        if (instructionText == null)
        {
            Debug.LogWarning("[TutorialManager] instructionText is null! Cannot update UI.");
            return;
        }
        
        string displayText = "";
        
        // Priorité à la clé de localisation si elle est définie
        if (!string.IsNullOrEmpty(step.localizationKey))
        {
            try
            {
                LocalizedString s = new LocalizedString("Tutorial",step.localizationKey);
                displayText = s.GetLocalizedString();
                Debug.Log($"[TutorialManager] Using localized text for step '{step.stepName}' with key '{step.localizationKey}'");
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[TutorialManager] Localization key '{step.localizationKey}' not found for step '{step.stepName}'. Using instruction text. Error: {e.Message}");
                // Fallback sur le texte d'instruction
                displayText = step.instruction ?? "";
            }
        }
        else
        {
            // Utiliser le texte d'instruction direct
            displayText = step.instruction ?? "";
            Debug.Log($"[TutorialManager] Using direct instruction text for step '{step.stepName}'");
        }
        
        instructionText.text = displayText;
        instructionText.gameObject.SetActive(true);
        ShowInstructionText();
        
        string stepName = step.stepName ?? "Unnamed";
        Debug.Log($"[TutorialManager] Updated instruction text for step '{stepName}': {displayText}");
    }

    private void DisableAllHighlights()
    {
        HighlightTarget[] allHighlights = FindObjectsByType<HighlightTarget>(FindObjectsSortMode.None);
        foreach (var highlight in allHighlights)
        {
            highlight.DisableHighlight();
        }
    }

    private void ShowFinalStep()
    {
        Debug.Log("[TutorialManager] ===== ShowFinalStep() called! ===== ");
        Debug.Log($"[TutorialManager] Tutorial completed! Showing final step. (tutorialActive was: {tutorialActive})");
        tutorialActive = false;

        DisableAllHighlights();

        // Hide regular tutorial panel
        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(false);
            Debug.Log("[TutorialManager] Tutorial panel hidden.");
        }
        else
        {
            Debug.LogWarning("[TutorialManager] tutorialPanel is null!");
        }
        
        // Hide skip button
        if (skipTutorialButton != null)
        {
            skipTutorialButton.gameObject.SetActive(false);
        }

        // Show final step panel
        if (finalStepPanel != null)
        {
            Debug.Log("[TutorialManager] Activating finalStepPanel...");
            finalStepPanel.SetActive(true);
            
            // Setup final text
            if (finalStepText != null)
            {
                LocalizedString s = new LocalizedString("Tutorial","Tutorial.FinalStep");
                string displayText = s.GetLocalizedString();
                finalStepText.text = displayText;
                Debug.Log("[TutorialManager] Final step text set.");
            }
            else
            {
                Debug.LogWarning("[TutorialManager] finalStepText is null!");
            }
            
            // Setup button
            if (goToPlaceSceneButton != null)
            {
                goToPlaceSceneButton.onClick.RemoveAllListeners();
                goToPlaceSceneButton.onClick.AddListener(GoToPlaceScene);
                Debug.Log("[TutorialManager] Return to menu button configured.");
            }
            else
            {
                Debug.LogWarning("[TutorialManager] returnToMenuButton is not assigned!");
            }
        }
        else
        {
            Debug.LogError("[TutorialManager] finalStepPanel is not assigned! Cannot show final step.");
            // Fallback: just fade out the regular panel
            if (tutorialPanel != null)
            {
                StartCoroutine(FadeOutPanel());
            }
        }
    }
    
    public void SkipTutorial()
    {
        Debug.Log("[TutorialManager] Tutorial skipped by user.");
        tutorialActive = false;
        
        DisableAllHighlights();
        
        // Hide tutorial UI
        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(false);
        }
        
        if (finalStepPanel != null)
        {
            finalStepPanel.SetActive(false);
        }
        
        if (skipTutorialButton != null)
        {
            skipTutorialButton.gameObject.SetActive(false);
        }
        
        // Return to main menu
        GoToPlaceScene();
    }
    
    private void GoToPlaceScene()
    {
        Debug.Log("[TutorialManager] Skiping to fight scene");
        
        // Use SceneLoader if available
        try
        {
            SceneLoader.Load(SceneLoader.Scene.PlaceObject);
        }
        catch (System.Exception)
        {
            // Fallback: use SceneManager directly
            try
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene("PlaceObject");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[TutorialManager] Failed to load MainMenu scene: {e.Message}");
            }
        }
    }
    
    private void CompleteTutorial()
    {
        Debug.Log("[TutorialManager] Tutorial completed!");
        tutorialActive = false;

        DisableAllHighlights();

        // Fade out panel
        if (tutorialPanel != null)
        {
            StartCoroutine(FadeOutPanel());
        }
    }

    private IEnumerator FadeOutPanel()
    {
        CanvasGroup canvasGroup = tutorialPanel.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = tutorialPanel.AddComponent<CanvasGroup>();
        }

        // Ensure blocksRaycasts is false during fade out
        canvasGroup.blocksRaycasts = false;
        canvasGroup.interactable = false;

        float elapsed = 0f;
        float startAlpha = canvasGroup.alpha;

        while (elapsed < panelFadeOutDuration)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, elapsed / panelFadeOutDuration);
            yield return null;
        }

        tutorialPanel.SetActive(false);
    }

    // Helper method to find highlight targets for steps
    private GameObject FindHighlightTargetForStep(string stepName)
    {
        switch (stepName)
        {
            case "RepairLeak":
                // Find the most recent leak
                Leak[] leaks = FindObjectsByType<Leak>(FindObjectsSortMode.None);
                if (leaks.Length > 0)
                {
                    // Return the first active leak
                    foreach (var leak in leaks)
                    {
                        if (leak.gameObject.activeInHierarchy && leak.Side == BoatSide.Player)
                        {
                            return leak.gameObject;
                        }
                    }
                }
                break;
                
            case "ExtinguishFire":
                // Find the most recent fire
                Fire[] fires = FindObjectsByType<Fire>(FindObjectsSortMode.None);
                if (fires.Length > 0)
                {
                    // Return the first active fire
                    foreach (var fire in fires)
                    {
                        if (fire.gameObject.activeInHierarchy && fire.Side == BoatSide.Player)
                        {
                            return fire.gameObject;
                        }
                    }
                }
                break;
        }
        return null;
    }

    // Public method to update highlight target for current step (useful for dynamically created objects)
    public void UpdateCurrentStepHighlightTarget(GameObject newTarget)
    {
        if (currentStepIndex >= 0 && currentStepIndex < steps.Count)
        {
            steps[currentStepIndex].highlightTarget = newTarget;
            
            // Re-enable highlight with new target
            if (steps[currentStepIndex].highlightOnStart && newTarget != null)
            {
                HighlightTarget highlight = newTarget.GetComponent<HighlightTarget>();
                if (highlight == null)
                {
                    highlight = newTarget.AddComponent<HighlightTarget>();
                }
                highlight.EnableHighlight();
            }
        }
    }

    public void ReactNotFollowingInstructions(string attemptedAction)
    {
        if (!tutorialActive) return;
        if (Time.time < nextKrabouilleReactionTime) return;

        nextKrabouilleReactionTime = Time.time + krabouilleReactionCooldown;

        string currentStep = GetCurrentStepName();
        string stepKey = $"Krabouille.WrongAction.{currentStep}";
        string genericKey = "Krabouille.WrongAction.Generic";

        string msg = GetLocalizedOrFallback(stepKey, null);
        if (string.IsNullOrEmpty(msg))
            msg = GetLocalizedOrFallback(genericKey, "Follow the current instruction.");

        ShowKrabouilleMessage(msg);
    }

    private void ShowKrabouilleMessage(string message)
    {
        if (krabouilleReactionText == null) return;
        TextMeshProUGUI target = krabouilleReactionText;

        if (target == null) return;

        if (krabouilleRoutine != null)
            StopCoroutine(krabouilleRoutine);

        krabouilleRoutine = StartCoroutine(KrabouilleMessageCoroutine(target, message));
    }

    private IEnumerator KrabouilleMessageCoroutine(TextMeshProUGUI target, string message)
    {
        target.gameObject.SetActive(true);
        target.text = message;

        yield return new WaitForSeconds(krabouilleReactionDuration);

        if (target == krabouilleReactionText)
        {
            target.gameObject.SetActive(false);
        }

        // Restore the current tutorial instruction
        ShowInstructionText();

        krabouilleRoutine = null;
    }

    private string GetLocalizedOrFallback(string key, string fallback)
    {
        try
        {
            LocalizedString s = new LocalizedString("Tutorial", key);
            string v = s.GetLocalizedString();

            if (string.IsNullOrEmpty(v) || v == key || v == key.Replace("Tutorial.", ""))
                return fallback;

            return v;
        }
        catch
        {
            return fallback;
        }
    }

    // Public method to check if a specific action should be blocked
    public bool ShouldBlockAction(string actionName)
    {
        if (!tutorialActive)
            return false;

        // Define which actions are allowed at each step
        if (currentStepIndex < 0 || currentStepIndex >= steps.Count)
            return true;

        TutorialStep currentStep = steps[currentStepIndex];
        
        // Allow actions based on current step
        switch (currentStep.stepName)
        {
            case "SelectCrew":
                return actionName != "SelectCrew";
            case "MoveCrew":
                return actionName != "MoveCrew" && actionName != "SelectCrew";
            case "PickupPlank":
                return actionName != "PickupPlank" && actionName != "SelectCrew" && actionName != "MoveCrew";
            case "RepairLeak":
                return actionName != "RepairLeak" && actionName != "SelectCrew" && actionName != "MoveCrew";
            case "PickupWater":
                return actionName != "PickupWater" && actionName != "SelectCrew" && actionName != "MoveCrew";
            case "ExtinguishFire":
                return actionName != "ExtinguishFire" && actionName != "SelectCrew" && actionName != "MoveCrew";
            case "PickupCannonball":
                return actionName != "PickupCannonball" && actionName != "SelectCrew" && actionName != "MoveCrew";
            case "FireCannon":
                return actionName != "FireCannon" && actionName != "SelectCrew" && actionName != "MoveCrew";
            default:
                return false;
        }
    }
}