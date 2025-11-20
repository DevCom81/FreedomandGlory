using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class AIController : MonoBehaviour
{
    public bool isOccupied { get; private set; } = false;
    private NavMeshAgent agent;
    private ObjectAction currentAction;
    private bool isMoving = false;

    private TaskClickableObject currentObject;
    private CharacterInventory inventory;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        inventory = new CharacterInventory();
        inventory.Initialize(transform);
    }

    // Initiates movement to the specified destination and sets the action to perform upon arrival
    public void MoveTo(Vector3 destination, ObjectAction action, TaskClickableObject obj)
    {
        if (isOccupied)
            return;

        currentAction = action;
        currentObject = obj;
        agent.SetDestination(destination);
        isMoving = true;

        if (currentObject)
        {
            currentObject.ObjectDisabled += CancelAction;
        }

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
        StopAllCoroutines();
    }

    private void StartAction()
    {
        if (ObjectAction.None == currentAction) return;

        // Rotate the character if required
        if (currentObject)
        {
            if (currentObject.forceRotate)
                transform.rotation = currentObject.targetPosition.rotation;

            currentObject.BeginTask();
            currentObject.OnTaskEnd += PerformAction;
            isOccupied = true;
        }
    }

    // Performs the action associated with the current object
    private void PerformAction()
    {
        currentObject.OnTaskEnd -= PerformAction;
        isOccupied = false;

        switch (currentAction)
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
    }
}