using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using System;

public class AIController : MonoBehaviour
{
    public event Action<Vector3> OnMoveToPosition;

    [Header("State")]
    public bool isOccupied { get; private set; } = false;

    [Header("Navigation")]
    private NavMeshAgent agent;
    private bool isMoving = false;
    private bool _hasTaskTarget = false;

    [Header("Action")]
    private TaskClickableObject currentObject;

    [Header("Inventory")]
    [SerializeField] private Transform uiTransform;
    private CharacterInventory inventory;

    [Header("Animation")]
    [Tooltip("Animation controller for this crew member.")]
    [SerializeField] private CrewAnimation crewAnimation;

    [Header("SFX")]
    [field:SerializeField] public CharacterSFX characterSFX { get; private set; }
    private Coroutine moveRoutine;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        inventory = new CharacterInventory();
        inventory.Initialize(uiTransform? uiTransform : transform);
        crewAnimation?.SwitchToIdle();
    }

    public void OnSelected()
    {
        characterSFX?.PlayYarrrrSFX();
    }

    // Moves the agent to the specified TaskClickableObject
    public void MoveTo(TaskClickableObject obj)
    {
        if (isOccupied || !obj || !obj.targetPosition)
            return;

        if (obj.resourceNeeded != ResourceType.None && inventory.heldType != obj.resourceNeeded)
            return;

        if (currentObject != null)
        {
            currentObject.ObjectDisabled -= CancelAction;
            currentObject.OnTaskEnd -= PerformAction;
        }

        currentObject = obj;
        currentObject.ObjectDisabled += CancelAction;
        _hasTaskTarget = true;

        StartMove(obj.targetPosition.position);
    }

    // Moves the agent to the specified position without a task
    public void MoveTo(Vector3 position)
    {
        if (isOccupied)
            return;

        _hasTaskTarget = false;
        StartMove(position);
    }

    // Initiates movement to the specified position
    private void StartMove(Vector3 position)
    {
        OnMoveToPosition?.Invoke(position);

        crewAnimation?.SwitchToWalk();
        agent.SetDestination(position);
        isMoving = true;

        if (moveRoutine != null)
            StopCoroutine(moveRoutine);
        moveRoutine = StartCoroutine(CheckArrival());
        characterSFX?.PlayFootstepSFX();
    }

    // Coroutine to check if the agent has arrived at the destination
    private IEnumerator CheckArrival()
    {
        while (isMoving)
        {
            // Cancel if the target object is occupied
            if (_hasTaskTarget && currentObject && currentObject.isOccupied)
            {
                characterSFX?.StopFootstepSFX();
                CancelAction();
                yield break;
            }

            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
            {
                characterSFX?.StopFootstepSFX();
                isMoving = false;
                if (_hasTaskTarget && currentObject)
                    StartAction();
                else
                    crewAnimation?.SwitchToIdle();
                yield break;
            }
            yield return null;
        }
    }

    // Cancels the current action and resets the state
    private void CancelAction()
    {
        if (currentObject)
        {
            currentObject.ObjectDisabled -= CancelAction;
            currentObject.OnTaskEnd -= PerformAction;
        }

        isMoving = false;
        isOccupied = false;
        _hasTaskTarget = false;

        agent.ResetPath();
        crewAnimation?.SwitchToIdle();

        if (moveRoutine != null)
            StopCoroutine(moveRoutine);
        currentObject = null;
    }

    // Starts the action associated with the current object
    private void StartAction()
    {
        if (!currentObject)
        {
            crewAnimation?.SwitchToIdle();
            return;
        }

        if (currentObject.forceRotate && currentObject.targetPosition)
            transform.rotation = currentObject.targetPosition.rotation;

        currentObject.BeginTask();
        currentObject.OnTaskEnd += PerformAction;
        isOccupied = true;

        if (crewAnimation)
        {
            // Play the appropriate animation based on the action
            switch (currentObject.action)
            {
                case ObjectAction.PickCannonball:
                case ObjectAction.PickPlank:
                case ObjectAction.PickWater:
                    crewAnimation.SwitchToTaskCollect();
                    break;
                case ObjectAction.LoadCannon:
                    crewAnimation.SwitchToTaskCanon();
                    break;
                case ObjectAction.RepairShip:
                    crewAnimation.SwitchToTaskRepair();
                    characterSFX?.PlayRepairSFX();
                    break;
                case ObjectAction.ExtinguishFire:
                    crewAnimation.SwitchToTaskWater();
                    break;
                case ObjectAction.PumpWater:
                default:
                    crewAnimation.SwitchToIdle();
                    break;
            }
        }
    }

    // Performs the action associated with the current object
    private void PerformAction()
    {
        if (currentObject)
        {
            currentObject.OnTaskEnd -= PerformAction;
        }

        isOccupied = false;
        crewAnimation?.SwitchToIdle();

        if (currentObject != null)
        {
            switch (currentObject.action)
            {
                // Actions "PickCannonball"
                case ObjectAction.PickCannonball:
                    if (inventory.Acquire(ResourceType.Cannonball))
                        Debug.Log(name + " prend un boulet.");
                    break;

                // Actions "LoadCannon"
                case ObjectAction.LoadCannon:
                    if (inventory.Use(ResourceType.Cannonball))
                    {
                        Debug.Log(name + " charge un canon.");
                        var cannon = currentObject.GetComponent<Cannon>();
                        if (cannon != null) cannon.Fire();
                    }
                    break;

                // Actions "PickPlank"
                case ObjectAction.PickPlank:
                    if (inventory.Acquire(ResourceType.Plank))
                        Debug.Log(name + " prend une planche.");
                    break;

                // Actions "RepairShip"
                case ObjectAction.RepairShip:
                    if (inventory.Use(ResourceType.Plank))
                    {
                        var leak = currentObject.GetComponent<Leak>();
                        if (leak != null)
                        {
                            leak.Repair();
                            Debug.Log(name + " répare une fuite.");
                        }
                    }
                    break;

                // Actions "ExtinguishFire"
                case ObjectAction.ExtinguishFire:
                    if (inventory.Use(ResourceType.WaterBucket))
                    {
                        var fire = currentObject.GetComponent<Fire>();
                        if (fire != null)
                        {
                            fire.ExtinguishOneTier();
                            Debug.Log(name + " éteint un feu (1 tier).");
                        }
                    }
                    break;

                // Actions "PickWater"
                case ObjectAction.PickWater:
                    if (inventory.Acquire(ResourceType.WaterBucket))
                        Debug.Log(name + " prend un seau d'eau.");
                    break;

                // Actions "PumpWater"
                case ObjectAction.PumpWater:
                    var pump = currentObject.GetComponent<Pump>();
                    if (pump != null && BoatStateManager.Instance != null)
                    {
                        float drained = BoatStateManager.Instance.PumpWater(pump.Side, pump.PumpedAmount);
                        Debug.Log($"{name} pompe {drained:0.#} unités d'eau du bateau {pump.Side}.");
                    }
                    break;
            }
        }

        currentObject.SetLastAI(this);
        currentObject = null;
        _hasTaskTarget = false;
    }
}