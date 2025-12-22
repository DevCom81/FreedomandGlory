using System;
using UnityEngine;
using Fight;
using System.Collections.Generic;

public class TaskClickableObject : MonoBehaviour
{
    public event Action OnTaskEnd;
    [field : SerializeField] public Transform targetPosition { get; private set; }

    [field : SerializeField] public ObjectAction action { get; private set; }

    [field : SerializeField] public List<Stats> relevantStats { get; private set; } = new List<Stats>();

    [field : SerializeField] public bool forceRotate { get; private set; } = false;

    [field : SerializeField] public ResourceType resourceNeeded { get; private set; } = ResourceType.None;

    [field: SerializeField] public bool nonBlockingTask { get; private set; } = false;

    [Header("Team Affiliation")]
    [Tooltip("Indique si cette tâche/objet cliquable appartient au joueur ou à l'ennemi.")]
    [SerializeField] private BoatSide teamAffiliation = BoatSide.Player;
    
    public BoatSide TeamAffiliation => teamAffiliation;

    [Header("Hover")]
    [SerializeField] private GameObject hoverSphere;
    [SerializeField] private float hoverSphereScale = 1.2f;
    [SerializeField] private Vector3 hoverSphereOffset = new Vector3(0f, 0.5f, 0f);
    [SerializeField] private float taskTime;

    private float timer = 0f;
    private float speed = 1f;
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
        // Garder: targetPosition peut être non assigné ou détruit
        if (targetPosition != null && targetPosition.gameObject != null)
            targetPosition.gameObject.SetActive(false);
    }

    void OnDisable()
    {
        SetHover(false);
        ObjectDisabled?.Invoke();
        // Libérer l'abonnement pour éviter des callbacks sur objet désactivé
        FreeLastAI();
    }

    private void Update()
    {
        if (isOccupied && !nonBlockingTask)
        {
            timer += Time.deltaTime * speed;
            if (timer >= taskTime)
            {
                EndTask();
            }
        }
    }

    public void OnClick()
    {
        TutorialManager tutorialManager = FindAnyObjectByType<TutorialManager>();
        if (tutorialManager != null && tutorialManager.TutorialActive)
        {
            tutorialManager.HideInstructionTextTemporarily();

            // Convert this object's action into the tutorial "actionName"
            string actionName = GetTutorialActionName(action);

            // If this click is not allowed for the current step, react + BLOCK the order
            if (string.IsNullOrEmpty(actionName) || tutorialManager.ShouldBlockAction(actionName))
            {
                tutorialManager.ReactNotFollowingInstructions(actionName);
                return; // ✅ important: prevents softlock by preventing wrong orders
            }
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

    public void BeginTask(float speed = 1f)
    {
        timer = 0f;
        this.speed = speed;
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
        if (hoverSphere) hoverSphere.SetActive(active);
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
        // Gardes: lastAIController ou targetPosition peuvent etre detruits
        if (!lastAIController) return;
        if (!targetPosition) { FreeLastAI(); return; }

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
        if (!targetPosition) { FreeLastAI(); return; }

        Vector3 direction = (targetPosition.position - transform.position).normalized;
        Vector3 newTarget = lastAIController.transform.position + direction * moveDistance;
        Vector3 newRandomPosition = newTarget + UnityEngine.Random.insideUnitSphere * randomRadius;

        lastAIController.MoveTo(newRandomPosition);
    }

    // Ensures the hover sphere exists
    private void EnsureHoverSphere()
    {
        if (!hoverSphere)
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
            if (renderer)
            {
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows = false;
            }

            hoverSphere = go;
            hoverSphere.SetActive(false);
        }
    }

    private string GetTutorialActionName(ObjectAction a)
    {
        switch (a)
        {
            case ObjectAction.PickPlank: return "PickupPlank";
            case ObjectAction.RepairShip: return "RepairLeak";
            case ObjectAction.PumpWater: return "PumpWater";
            case ObjectAction.PickWater: return "PickupWater";
            case ObjectAction.ExtinguishFire: return "ExtinguishFire";
            case ObjectAction.PickCannonball: return "PickupCannonball";
            case ObjectAction.LoadCannon: return "FireCannon";
            case ObjectAction.UseRudder: return "UseRudder";
            default: return null;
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
    PumpWater,
    UseRudder
}
