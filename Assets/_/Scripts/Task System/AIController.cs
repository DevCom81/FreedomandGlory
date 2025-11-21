using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class AIController : MonoBehaviour
{
    [Header("State")]
    public bool isOccupied { get; private set; } = false;

    [Header("Navigation")]
    private NavMeshAgent agent;
    private bool isMoving = false;

    [Header("Action")]
    private TaskClickableObject currentObject;

    [Header("Inventory")]
    private CharacterInventory inventory;

    [Header("Animation")]
    [Tooltip("Animation controller for this crew member.")]
    [SerializeField] private CrewAnimation crewAnimation;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        inventory = new CharacterInventory();
        inventory.Initialize(transform);
        if (crewAnimation)
            crewAnimation.SwitchToIdle();
    }

    // Initiates movement to the specified destination and sets the action to perform upon arrival
    public void MoveTo(TaskClickableObject obj)
    {
        if (isOccupied)
            return;

        if (obj.resourceNeeded != ResourceType.None && inventory.heldType != obj.resourceNeeded)
            return;

        currentObject = obj;

        if (obj)
        {
            currentObject.ObjectDisabled += CancelAction;
        }

        MoveTo(obj.targetPosition.position);
    }

    public void MoveTo(Vector3 position)
    {
        if (isOccupied)
            return;

        if (crewAnimation)
            crewAnimation.SwitchToWalk();
        
        agent.SetDestination(position);
        isMoving = true;
        StopAllCoroutines();
        StartCoroutine(CheckArrival());
    }

    // Coroutine to check if the agent has arrived at the destination
    private IEnumerator CheckArrival()
    {
        while (isMoving)
        {
            if (currentObject && currentObject.isOccupied)
            {
                CancelAction();
            }

            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
            {
                isMoving = false;
                StartAction();
            }
            yield return null;
        }
    }

    private void CancelAction()
    {
        currentObject.ObjectDisabled -= CancelAction;
        isMoving = false;
        agent.ResetPath();
        if (crewAnimation)
            crewAnimation.SwitchToIdle();
        StopAllCoroutines();
    }

    private void StartAction()
    {
        if (!currentObject)
        {
            crewAnimation?.SwitchToIdle();
            return;
        }

        // Rotate the character if required

        if (currentObject.forceRotate)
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
                    break;
                case ObjectAction.ExtinguishFire:
                    crewAnimation.SwitchToTaskWater();
                    break;
                default:
                    crewAnimation.SwitchToIdle();
                    break;
            }
        }
    }

    // Performs the action associated with the current object
    private void PerformAction()
    {
        currentObject.OnTaskEnd -= PerformAction;
        isOccupied = false;

        if (crewAnimation)
            crewAnimation.SwitchToIdle();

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
                    Cannon cannon = currentObject ? currentObject.GetComponent<Cannon>() : null;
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
                    Leak leak = currentObject != null ? currentObject.GetComponent<Leak>() : null;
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
                    Fire fire = currentObject != null ? currentObject.GetComponent<Fire>() : null;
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
        }

        currentObject = null;
    }
}