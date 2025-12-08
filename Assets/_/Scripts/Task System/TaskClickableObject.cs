using System;
using UnityEngine;
using Fight;

public class TaskClickableObject : MonoBehaviour
{
    public event Action OnTaskEnd;
    [field : SerializeField] public Transform targetPosition { get; private set; }

    [field : SerializeField] public ObjectAction action { get; private set; }

    [field : SerializeField] public bool forceRotate { get; private set; } = false;

    [field : SerializeField] public ResourceType resourceNeeded { get; private set; } = ResourceType.None;

    [Header("Team Affiliation")]
    [Tooltip("Indique si cette tâche/objet cliquable appartient au joueur ou à l'ennemi.")]
    [SerializeField] private TeamAffiliation teamAffiliation = TeamAffiliation.Player;
    
    public TeamAffiliation TeamAffiliation => teamAffiliation;

    [Header("Hover")]
    [SerializeField] private GameObject hoverSphere;
    [SerializeField] private float hoverSphereScale = 1.2f;
    [SerializeField] private Vector3 hoverSphereOffset = new Vector3(0f, 0.5f, 0f);
    [SerializeField] private float taskTime;

    private float timer = 0f;
    public event Action ObjectDisabled;
    public bool isOccupied { get; private set; } = false;

    [Header("Free the way")]
    [SerializeField] private float freeRadius = 1.5f;
    [SerializeField] private float moveDistance = 2f;
    [SerializeField] private float randomRadius = 0.5f;
    private AIController lastAIController = null;

    void Awake()
    {
        EnsureHoverSphere();
        SetHover(false);
        // Garder: targetPosition peut �tre non assign� ou d�truit
        if (targetPosition != null && targetPosition.gameObject != null)
            targetPosition.gameObject.SetActive(false);
    }

    void OnDisable()
    {
        SetHover(false);
        ObjectDisabled?.Invoke();
        // Lib�rer l�abonnement pour �viter des callbacks sur objet d�sactiv�
        FreeLastAI();
    }

    private void Update()
    {
        if (isOccupied)
        {
            timer += Time.deltaTime;
            if (timer >= taskTime)
            {
                EndTask();
            }
        }
    }

    public void OnClick()
    {
        // Hide tutorial text when clicking on a task
        TutorialManager tutorialManager = FindObjectOfType<TutorialManager>();
        if (tutorialManager != null && tutorialManager.TutorialActive)
        {
            tutorialManager.HideInstructionTextTemporarily();
        }
        
        // Send order to AI Manager
        MoveLastAIAWay();
        SelectionAIManager.Instance.SendOrder(this);
    }

    public void OnHoverEnter()
    {
        SetHover(true);
    }

    public void OnHoverExit()
    {
        SetHover(false);
    }

    public void BeginTask()
    {
        timer = 0f;
        isOccupied = true;
    }

    public void EndTask()
    {
        timer = 0f;
        isOccupied = false;
        OnTaskEnd?.Invoke();
    }

    // Sets the hover sphere active state
    private void SetHover(bool active)
    {
        if (hoverSphere != null) hoverSphere.SetActive(active);
    }

    public void SetLastAI(AIController controller)
    {
        if (lastAIController)
            lastAIController.OnMoveToPosition -= CheckDistance;

        lastAIController = controller;
        controller.OnMoveToPosition += CheckDistance;
    }

    private void CheckDistance(Vector3 newPos)
    {
        // Gardes: lastAIController ou targetPosition peuvent �tre d�truits
        if (lastAIController == null) return;
        if (targetPosition == null) { FreeLastAI(); return; }

        float d = Vector3.Distance(newPos, targetPosition.position);
        if (d > freeRadius)
        {
            FreeLastAI();
        }
    }

    private void FreeLastAI()
    {
        if (lastAIController)
            lastAIController.OnMoveToPosition -= CheckDistance;

        lastAIController = null;
    }

    private void MoveLastAIAWay()
    {
        if (!lastAIController) return;
        if (targetPosition == null) { FreeLastAI(); return; }

        Vector3 direction = (targetPosition.position - transform.position).normalized;
        Vector3 newTarget = lastAIController.transform.position + direction * moveDistance;
        Vector3 newRandomPosition = newTarget + UnityEngine.Random.insideUnitSphere * randomRadius;

        lastAIController.MoveTo(newRandomPosition);
    }

    // Ensures the hover sphere exists
    private void EnsureHoverSphere()
    {
        if (hoverSphere == null)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "HoverSphere";
            go.transform.SetParent(transform, false);
            go.transform.localPosition = hoverSphereOffset;
            go.transform.localScale = Vector3.one * hoverSphereScale;

            var col = go.GetComponent<Collider>();
            if (col != null) col.enabled = false;
            go.layer = LayerMask.NameToLayer("Ignore Raycast");

            var renderer = go.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows = false;
            }

            hoverSphere = go;
            hoverSphere.SetActive(false);
        }
    }
}

// Enum defining possible actions on clickable objects
public enum ObjectAction
{
    None,
    PickCannonball,
    LoadCannon,
    PickPlank,
    RepairShip,
    PickWater,
    ExtinguishFire,
    PumpWater
}
