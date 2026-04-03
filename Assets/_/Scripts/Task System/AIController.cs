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

    [Header("Stats Identity")]
    [SerializeField] private Character statsCharacter = Character.None;
    public Character StatsCharacter => statsCharacter;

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
        // Intentionally do NOT modify movement speed based on stats/skills.
        // Characters must always move at their base NavMeshAgent speed.
    }

    public void SetStatsCharacter(Character character)
    {
        statsCharacter = character;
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

        float taskSpeed = 1f;

        // Task speed is based on character stat levels:
        // - Fire extinguish: Stats.Firefighter
        // - Leak repair: Stats.Carpenter
        // Levels range 1..Levels.MAX_LEVEL (5).
        //
        // Rules:
        // - Base task duration: 5.0s at level 1
        // - Max level duration: 0.5s at level 5 (NOT instant so the animation can play)
        if (currentObject.action == ObjectAction.ExtinguishFire || currentObject.action == ObjectAction.RepairShip)
        {
            Stats stat = currentObject.action == ObjectAction.ExtinguishFire ? Stats.Firefighter : Stats.Carpenter;

            int level = 1;
            if (statsCharacter != Character.None)
            {
                Levels levels = StatsManager.GetLevels(statsCharacter);
                if (levels != null)
                    level = levels.GetStatLevel(stat);
            }

            level = Mathf.Clamp(level, 1, Levels.MAX_LEVEL);

            const float baseDurationSeconds = 5f;
            const float minDurationSeconds = 0.5f;
            float t = (level - 1) / (float)(Levels.MAX_LEVEL - 1); // 0..1
            float desiredDuration = Mathf.Lerp(baseDurationSeconds, minDurationSeconds, t);
            taskSpeed = baseDurationSeconds / Mathf.Max(0.0001f, desiredDuration);
        }

        currentObject.BeginTask(this, taskSpeed);

        if (currentObject.continuousTask)
        {
            hasTaskTarget = false;
            isOccupied = true;

            crewAnimation?.PlayActionAnimation(currentObject.action);
            characterSFX?.PlayActionSFX(currentObject.action);

            return;
        }

        isOccupied = true;

        // Speed up animations for the accelerated tasks (fire/leak).
        if (crewAnimation != null &&
            (currentObject.action == ObjectAction.RepairShip || currentObject.action == ObjectAction.ExtinguishFire))
        {
            float animSpeed = taskSpeed;
            if (currentObject.action == ObjectAction.RepairShip)
                crewAnimation.SwitchToTaskRepair(animSpeed);
            else
                crewAnimation.SwitchToTaskWater(animSpeed);
        }
        else
        {
            crewAnimation?.PlayActionAnimation(currentObject.action);
        }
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
