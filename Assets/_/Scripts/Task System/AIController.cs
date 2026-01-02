using UnityEngine;
using System;
using Fight;
using Managers;

public class AIController : MonoBehaviour
{
    public event Action<Vector3> OnMoveToPosition;

    public bool isOccupied { get; private set; }

    [SerializeField] private BoatSide teamAffiliation = BoatSide.Player;
    public BoatSide TeamAffiliation => teamAffiliation;

    public AIPlacementController movement { get; private set; }
    private bool hasTaskTarget;
    private TaskClickableObject currentObject;

    [SerializeField] private Transform uiTransform;
    public CharacterInventory inventory { get; private set; }

    [SerializeField] private CharacterAnimation crewAnimation;
    [field: SerializeField] public CharacterSFX characterSFX { get; private set; }

    private void Awake()
    {
        movement = GetComponent<AIPlacementController>();

        inventory = new CharacterInventory();
        inventory.Initialize(uiTransform ? uiTransform : transform, teamAffiliation);

        movement.OnDestinationReached += HandleDestinationReached;
        movement.OnDestinationCanceled += HandleDestinationCanceled;
        movement.OnMoveStarted += HandleMoveStarted;

        crewAnimation?.SwitchToIdle();
    }

    private void Start()
    {
        float speed = BoatStateManager.Instance ? BoatStateManager.Instance.GetSpeedMultiplier(teamAffiliation) : 1f;
        Debug.Log(speed);
        movement.UpdateSpeedByMultiplier(speed);
    }

    public void OnSelected()
    {
        characterSFX?.PlayYarrrrSFX();
    }

    public void MoveTo(TaskClickableObject obj)
    {
        ReleaseContinuousTaskIfAny();

        if (isOccupied || !CanPerformTask(obj))
            return;

        SubscribeToCurrentObject(obj);
        StartMove(obj.targetPosition.position);
    }

    public void MoveTo(Vector3 position)
    {
        ReleaseContinuousTaskIfAny();

        if (isOccupied)
            return;

        hasTaskTarget = false;
        StartMove(position);
    }

    private void StartMove(Vector3 position)
    {
        OnMoveToPosition?.Invoke(position);
        movement.MoveTo(position);
    }

    private void HandleMoveStarted(Vector3 position)
    {
        crewAnimation?.SwitchToWalk();
        characterSFX?.PlayFootstepSFX();

        if (!hasTaskTarget && TeamAffiliation == BoatSide.Player && StepTriggers.Instance)
            StepTriggers.Instance.OnCrewMoved();
    }

    private void HandleDestinationReached()
    {
        characterSFX?.StopFootstepSFX();

        if (hasTaskTarget && currentObject)
            StartAction();
        else
            crewAnimation?.SwitchToIdle();
    }

    private void HandleDestinationCanceled()
    {
        characterSFX?.StopFootstepSFX();
        CancelAction();
    }

    private void CancelAction()
    {
        UnsubscribeCurrentObject();
        currentObject = null;
        hasTaskTarget = false;
        isOccupied = false;
        movement.CancelMove();
        crewAnimation?.SwitchToIdle();
    }

    private void StartAction()
    {
        if (!currentObject)
            return;

        if (currentObject.forceRotate && currentObject.targetPosition)
            transform.rotation = currentObject.targetPosition.rotation;

        currentObject.OnTaskEnd += ResetState;
        currentObject.BeginTask(this);

        if (currentObject.continuousTask)
        {
            hasTaskTarget = false;
            crewAnimation?.SwitchToIdle();
            return;
        }

        isOccupied = true;
        crewAnimation?.PlayActionAnimation(currentObject.action);
        characterSFX?.PlayActionSFX(currentObject.action);
    }

    private bool CanPerformTask(TaskClickableObject obj)
    {
        if (obj.resourceNeeded == ResourceType.None || inventory.heldType == obj.resourceNeeded)
            return true;

        FindAnyObjectByType<ResourceMissingUI>()?.OnTaskStartFailed(obj);
        return false;
    }

    private void SubscribeToCurrentObject(TaskClickableObject obj)
    {
        UnsubscribeCurrentObject();
        currentObject = obj;
        currentObject.ObjectDisabled += CancelAction;
        hasTaskTarget = true;
    }

    private void UnsubscribeCurrentObject()
    {
        if (currentObject)
        {
            currentObject.ObjectDisabled -= CancelAction;
        }
    }

    private void ResetState()
    {
        if (currentObject)
        {
            currentObject.OnTaskEnd -= ResetState;
            currentObject.ObjectDisabled -= CancelAction;
        }

        currentObject = null;
        hasTaskTarget = false;
        isOccupied = false;
        crewAnimation?.SwitchToIdle();
    }

    private void ReleaseContinuousTaskIfAny()
    {
        if (!currentObject || !currentObject.continuousTask)
            return;

        currentObject.EndTask();
    }
}
