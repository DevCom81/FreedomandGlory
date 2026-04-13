using System;
using System.Collections.Generic;
using Fight;
using UnityEngine;

public class TaskClickableObject : MonoBehaviour
{
    public event Action OnTaskEnd;
    public event Action ObjectDisabled;

    [field: SerializeField] public Transform targetPosition { get; private set; }
    [field: SerializeField] public ObjectAction action { get; private set; }
    [field: SerializeField] public ResourceType resourceNeeded { get; private set; } = ResourceType.None;
    [field: SerializeField] public bool forceRotate { get; private set; }
    [field: SerializeField] public List<Stats> relevantStats { get; private set; } = new List<Stats>();
    [field: SerializeField] public bool continuousTask { get; private set; }

    [Header("Team")]
    [field: SerializeField] public BoatSide teamAffiliation { get; private set; } = BoatSide.Player;

    [Header("Hover")]
    [SerializeField] private GameObject hoverSphere;

    [Header("Task Timing")]
    [SerializeField] private float taskTime = 1f;

    [Header("Free the way")]
    [SerializeField] private float freeRadius = 1.5f;
    [SerializeField] private float moveDistance = 2f;
    [SerializeField] private float randomRadius = 0.5f;

    private float timer;
    private float speed = 1f;
    public bool isOccupied { get; private set; }

    private AIController currentAI;
    private TutorialManager tutorialManager;

    void Awake()
    {
        SetHover(false);

        if (targetPosition)
            targetPosition.gameObject.SetActive(false);
    }

    void Start()
    {
        tutorialManager = FindAnyObjectByType<TutorialManager>();
    }

    void Update()
    {
        if (!isOccupied || continuousTask)
            return;

        timer += Time.deltaTime * speed;
        if (timer >= taskTime)
            EndTask();
    }

    void OnDisable()
    {
        SetHover(false);
        ObjectDisabled?.Invoke();
        ReleaseAI();
    }

    public void OnClick()
    {
        if (isOccupied)
            return;

        if (IsBlockedByTutorial())
            return;

        MoveAIAwayIfNeeded();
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

    public void BeginTask(AIController ai, float speed = 1f)
    {
        // Enforce consistent baseline for key incident tasks (see design rules).
        if (action == ObjectAction.ExtinguishFire || action == ObjectAction.RepairShip)
            taskTime = 5f;

        timer = 0f;
        this.speed = speed;
        isOccupied = true;
        currentAI = ai;
        currentAI.OnMoveToPosition += OnAIMoved;

        if (action == ObjectAction.LoadCannon)
            GetComponent<Cannon>()?.StartReload();
    }

    public void EndTask()
    {
        timer = 0f;
        isOccupied = false;

        ExecuteAction();

        OnTaskEnd?.Invoke();
    }

    private void OnAIMoved(Vector3 newPosition)
    {
        if (!currentAI)
            return;

        if (!targetPosition)
        {
            ReleaseAI();
            return;
        }

        float distance = Vector3.Distance(newPosition, targetPosition.position);
        if (distance > freeRadius)
            ReleaseAI();
    }

    private void MoveAIAwayIfNeeded()
    {
        if (!currentAI || !targetPosition)
        {
            ReleaseAI();
            return;
        }

        Vector3 dir = (targetPosition.position - transform.position).normalized;
        Vector3 baseTarget = currentAI.transform.position + dir * moveDistance;
        Vector3 randomOffset = UnityEngine.Random.insideUnitSphere * randomRadius;

        currentAI.MoveTo(baseTarget + randomOffset);
    }

    private void ReleaseAI()
    {
        if (currentAI)
            currentAI.OnMoveToPosition -= OnAIMoved;

        currentAI = null;
        isOccupied = false;
        timer = 0f;
    }

    private bool IsBlockedByTutorial()
    {
        if (!tutorialManager || !tutorialManager.TutorialActive)
            return false;

        tutorialManager.HideInstructionTextTemporarily();

        string actionName = GetTutorialActionName(action);
        if (string.IsNullOrEmpty(actionName) || tutorialManager.ShouldBlockAction(actionName))
        {
            tutorialManager.ReactNotFollowingInstructions(actionName);
            return true;
        }

        return false;
    }

    private void SetHover(bool active)
    {
        if (hoverSphere)
            hoverSphere.SetActive(active);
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

    private void ExecuteAction()
    {
        if (!currentAI)
            return;

        var inventory = currentAI.inventory;

        switch (action)
        {
            case ObjectAction.PickCannonball:
                inventory.Acquire(ResourceType.Cannonball);
                StepTriggers.Instance?.OnCannonballPicked();
                break;

            case ObjectAction.LoadCannon:
                if (inventory.Use(ResourceType.Cannonball))
                    GetComponent<Cannon>()?.Fire();
                break;

            case ObjectAction.PickPlank:
                inventory.Acquire(ResourceType.Plank);
                StepTriggers.Instance?.OnPlankPicked();
                break;

            case ObjectAction.RepairShip:
                if (inventory.Use(ResourceType.Plank))
                {
                    GetComponent<Leak>()?.Repair();
                    BattleTaskPerformanceTracker.RegisterCompletedTask(currentAI, action);
                }
                break;

            case ObjectAction.ExtinguishFire:
                if (inventory.Use(ResourceType.WaterBucket))
                {
                    GetComponent<Fire>()?.ExtinguishOneTier();
                    BattleTaskPerformanceTracker.RegisterCompletedTask(currentAI, action);
                }
                break;

            case ObjectAction.PickWater:
                inventory.Acquire(ResourceType.WaterBucket);
                StepTriggers.Instance?.OnWaterBucketPicked();
                break;

            case ObjectAction.PumpWater:
                break;
        }
    }
}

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
