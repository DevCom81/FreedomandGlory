using UnityEngine;
using Fight;

public class SelectionAIManager : MonoBehaviour
{
    public static SelectionAIManager Instance;

    public AIController SelectedAI { get; private set; }

    [Header("Selection Visual")]
    [SerializeField] private GameObject selectionCirclePrefab;

    [Tooltip("Décalage local appliqué au cercle de sélection (par rapport au personnage)")]
    [SerializeField] private Vector3 selectionCircleOffset = new Vector3(0f, 0f, 0f);

    private GameObject currentCircle;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // Selects the given AI character
    public void SelectCharacter(AIController ai)
    {
        if (ai == null)
        {
            Debug.LogWarning("[SelectionAIManager] Tentative de sélection d'un AIController null !");
            return;
        }
        
        // Vérifier si c'est un crew ennemi (ne pas permettre la sélection)
        if (EnemyCrewsManager.Instance != null)
        {
            if (EnemyCrewsManager.Instance.IsEnemyCrew(ai))
            {
                Debug.LogWarning($"[SelectionAIManager] Tentative de sélection d'un crew ennemi bloquée: {ai.name}");
                return; // Ne pas sélectionner les crews ennemis
            }
        }
        else
        {
            Debug.LogWarning("[SelectionAIManager] EnemyCrewsManager.Instance est null ! Impossible de vérifier si c'est un crew ennemi.");
        }
        
        SelectedAI = ai;
        ai.OnSelected();
        if (currentCircle != null) Destroy(currentCircle);

        if (selectionCirclePrefab != null && ai != null)
        {
            currentCircle = Instantiate(selectionCirclePrefab, ai.transform);
            currentCircle.transform.localPosition = selectionCircleOffset;
        }

        Debug.Log("Personnage sélectionné : " + ai.name);
        
        // Tutorial trigger
        if (StepTriggers.Instance != null)
        {
            StepTriggers.Instance.OnCrewSelected();
        }
    }

    // Sends an order to the selected AI character
    public void SendOrder(TaskClickableObject targetObject)
    {
        if (SelectedAI == null)
        {
            Debug.LogWarning("Aucun personnage sélectionné !");
            return;
        }
        
        // Vérifier à nouveau que ce n'est pas un crew ennemi (sécurité supplémentaire)
        if (EnemyCrewsManager.Instance != null && EnemyCrewsManager.Instance.IsEnemyCrew(SelectedAI))
        {
            Debug.LogWarning($"[SelectionAIManager] Tentative d'ordre à un crew ennemi bloquée: {SelectedAI.name}");
            SelectedAI = null;
            return;
        }

        SelectedAI.MoveTo(targetObject);
    }

    public void SendOrder(Vector3 position)
    {
        if (SelectedAI == null)
        {
            Debug.LogWarning("Aucun personnage sélectionné !");
            return;
        }
        
        // Vérifier à nouveau que ce n'est pas un crew ennemi (sécurité supplémentaire)
        if (EnemyCrewsManager.Instance != null && EnemyCrewsManager.Instance.IsEnemyCrew(SelectedAI))
        {
            Debug.LogWarning($"[SelectionAIManager] Tentative d'ordre à un crew ennemi bloquée: {SelectedAI.name}");
            SelectedAI = null;
            return;
        }

        // Hide tutorial text when moving crew
        TutorialManager tutorialManager = FindAnyObjectByType<TutorialManager>();
        if (tutorialManager != null && tutorialManager.TutorialActive)
        {
            tutorialManager.HideInstructionTextTemporarily();
        }

        SelectedAI.MoveTo(position);
    }
}
