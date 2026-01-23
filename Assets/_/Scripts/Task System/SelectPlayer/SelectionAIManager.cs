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

    public void SelectCharacter(AIController ai)
    {
        if (ai == null)
        {
            Debug.LogWarning("[SelectionAIManager] Tentative de sélection d'un AIController null !");
            return;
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
        
        if (StepTriggers.Instance != null)
        {
            StepTriggers.Instance.OnCrewSelected();
        }
    }

    public void SendOrder(TaskClickableObject targetObject)
    {
        if (SelectedAI == null)
        {
            Debug.LogWarning("Aucun personnage sélectionné !");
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

        TutorialManager tutorialManager = FindAnyObjectByType<TutorialManager>();
        if (tutorialManager != null && tutorialManager.TutorialActive)
        {
            tutorialManager.HideInstructionTextTemporarily();
        }

        SelectedAI.MoveTo(position);
    }
}
