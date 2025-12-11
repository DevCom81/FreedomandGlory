using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using System;
using Fight;

public class AIController : MonoBehaviour
{
    [SerializeField] private Character character;
    private Levels levels;
    private float currentActionSpeed = 1f;

    public event Action<Vector3> OnMoveToPosition;

    [Header("State")]
    public bool isOccupied { get; private set; } = false;

    [Header("Team Affiliation")]
    [Tooltip("Indique si ce membre d'équipage appartient au joueur ou à l'ennemi.")]
    [SerializeField] private BoatSide teamAffiliation = BoatSide.Player;
    
    public BoatSide TeamAffiliation => teamAffiliation;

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
        // Initialiser avec le teamAffiliation actuel (peut être mis à jour plus tard par EnemyCrewsManager)
        inventory.Initialize(uiTransform? uiTransform : transform, teamAffiliation);
        crewAnimation?.SwitchToIdle();
    }

    private void Start()
    {
        if (character != Character.None)
            levels = StatsManager.GetLevels(character);
    }

    /// <summary>
    /// Met à jour le TeamAffiliation et synchronise l'inventaire.
    /// Appelé par EnemyCrewsManager pour configurer les crews ennemis.
    /// </summary>
    public void UpdateTeamAffiliation(BoatSide newAffiliation)
    {
        if (teamAffiliation == newAffiliation) return;
        
        // Utiliser la réflexion pour modifier le champ privé
        var field = typeof(AIController).GetField("teamAffiliation", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (field != null)
        {
            field.SetValue(this, newAffiliation);
        }
        
        // Mettre à jour l'inventaire
        if (inventory != null)
        {
            inventory.UpdateTeamAffiliation(newAffiliation);
        }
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
        {
            var ui = FindAnyObjectByType<ResourceMissingUI>();
            if (ui != null)
            {
                ui.OnTaskStartFailed(obj);
            }
            return;
        }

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
        
        // Tutorial trigger - only for player crew movement without task target
        if (!_hasTaskTarget && TeamAffiliation == BoatSide.Player && StepTriggers.Instance != null)
        {
            StepTriggers.Instance.OnCrewMoved();
        }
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

        if (levels != null)
            CalculateSpeed(currentObject);
        currentObject.BeginTask(currentActionSpeed);
        currentObject.OnTaskEnd += PerformAction;
        isOccupied = true;
        
        // Hide tutorial text during action
        TutorialManager tutorialManager = FindAnyObjectByType<TutorialManager>();
        if (tutorialManager != null && tutorialManager.TutorialActive)
        {
            tutorialManager.HideInstructionTextTemporarily();
        }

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
                    crewAnimation.SwitchToTaskCanon(currentActionSpeed);
                    break;
                case ObjectAction.RepairShip:
                    crewAnimation.SwitchToTaskRepair(currentActionSpeed);
                    characterSFX?.PlayRepairSFX();
                    break;
                case ObjectAction.ExtinguishFire:
                    crewAnimation.SwitchToTaskWater(currentActionSpeed);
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
        // Capture local pour eviter les courses si currentObject change pendant l'execution
        var obj = currentObject;

        // Idempotence et garde stricte si l'objet est deja nul ou detruit
        if (!obj)
        {
            isOccupied = false;
            crewAnimation?.SwitchToIdle();
            currentObject = null;
            _hasTaskTarget = false;
            return;
        }

        // Desabonner en securite
        obj.OnTaskEnd -= PerformAction;

        // Executer l'action tant que l objet est valide
        switch (obj.action)
        {
            case ObjectAction.PickCannonball:
                bool acquiredCannonball = inventory.Acquire(ResourceType.Cannonball);
                if (acquiredCannonball)
                {
                    //Debug.Log(name + " prend un boulet.");
                }
                else
                {
                    Debug.LogWarning(name + " n'a pas pu prendre un boulet (ressource non disponible).");
                }
                // Tutorial trigger - appelé même si l'acquisition échoue
                if (StepTriggers.Instance)
                {
                    StepTriggers.Instance.OnCannonballPicked();
                }
                break;

            case ObjectAction.LoadCannon:
                if (inventory.Use(ResourceType.Cannonball))
                {
                    //Debug.Log(name + " charge un canon.");
                    var cannon = obj.GetComponent<Cannon>();
                    if (cannon) cannon.Fire();
                }
                break;

            case ObjectAction.PickPlank:
                bool acquired = inventory.Acquire(ResourceType.Plank);
                if (acquired)
                {
                    //Debug.Log($"[AIController] {name} prend une planche.");
                }
                else
                {
                    Debug.LogWarning($"[AIController] {name} n'a pas pu prendre une planche (ressource non disponible).");
                }
                // Tutorial trigger - appelé même si l'acquisition échoue (pour valider l'intention du joueur)
                // Only trigger if tutorial is active
                TutorialManager tutorialManager = FindAnyObjectByType<TutorialManager>();
                if (StepTriggers.Instance != null && tutorialManager != null && tutorialManager.TutorialActive)
                {
                    int currentStep = tutorialManager.GetCurrentStepIndex();
                    string currentStepName = tutorialManager.GetCurrentStepName();
                    StepTriggers.Instance.OnPlankPicked();
                }
                break;

            case ObjectAction.RepairShip:
                if (inventory.Use(ResourceType.Plank))
                {
                    var leak = obj.GetComponent<Leak>();
                    if (leak != null)
                    {
                        leak.Repair();
                        //Debug.Log(name + " repare une fuite.");
                    }
                }
                break;

            case ObjectAction.ExtinguishFire:
                if (inventory.Use(ResourceType.WaterBucket))
                {
                    var fire = obj.GetComponent<Fire>();
                    if (fire != null)
                    {
                        fire.ExtinguishOneTier();
                        //Debug.Log(name + " eteint un feu (1 tier).");
                    }
                }
                break;

            case ObjectAction.PickWater:
                bool acquiredWater = inventory.Acquire(ResourceType.WaterBucket);
                if (acquiredWater)
                {
                }
                else
                {
                    Debug.LogWarning(name + " n'a pas pu prendre un seau d'eau (ressource non disponible).");
                }
                // Tutorial trigger - appelé même si l'acquisition échoue
                if (StepTriggers.Instance)
                {
                    StepTriggers.Instance.OnWaterBucketPicked();
                }
                break;

            case ObjectAction.PumpWater:
                var pump = obj.GetComponent<Pump>();
                if (pump)
                {
                    BoatStateManager.Instance.PumpWater(pump.Side, pump.PumpedAmount);

                    ResourceManager.Instance.AddWaterBuckets(pump.waterBucketsReward, teamAffiliation);

                    if (BoatStateManager.Instance.GetBoat(pump.Side).waterAmount > pump.minPumpRestart)
                    {
                        StartAction(); // Recommencer l'action de pompage
                        return;
                    }
                }
                break;
        }

        if (levels != null)
            AddExperience(obj);

            // Associer l IA tant que l objet est encore valide
            obj.SetLastAI(this);

        // Nettoyage d etat
        currentObject = null;
        _hasTaskTarget = false;
        isOccupied = false;
        crewAnimation?.SwitchToIdle();
    }

    private void CalculateSpeed(TaskClickableObject obj)
    {
        currentActionSpeed = 1f;
        foreach (var stat in obj.relevantStats)
        {
            var level = levels.GetStatLevel(stat);
            float speedMultiplier = 1f + (level * 0.2f);
            currentActionSpeed *= speedMultiplier;
        }
    }

    private void AddExperience(TaskClickableObject obj)
    {
        foreach (var stat in obj.relevantStats)
        {
            levels.AddExperience(stat, 100);
        }
    }
}