using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

public enum CrewTaskPhase
{
    Idle,
    MovingToPickup,
    MovingToMain,
    Acting
}

public struct CrewTaskState
{
    public TaskClickableObject pickup;
    public TaskClickableObject main;
    public CrewTaskPhase phase;
    public float startTime;
}

public class EnemyCrewsManager : MonoBehaviour
{
    [SerializeField] private CrewSlot[] enemies;
    [SerializeField] private TaskClickableObject PickupWaterTask;
    [SerializeField] private TaskClickableObject PickupPlankTask;
    [SerializeField] private TaskClickableObject PickupCannonballTask;
    [SerializeField] private List<Cannon> cannons = new();
    [SerializeField] private float taskTimeout = 6f;
    [SerializeField] private float tickInterval = 1.5f;

    private readonly Dictionary<AIController, CrewTaskState> crewStates = new();
    private readonly HashSet<TaskClickableObject> reservedTasks = new();

    private float timer;

    private void Awake()
    {
        foreach (var slot in enemies)
        {
            var crew = slot.GetComponentInChildren<AIController>();
            if (crew != null && !crewStates.ContainsKey(crew))
            {
                crewStates.Add(crew, new CrewTaskState { phase = CrewTaskPhase.Idle });
            }
        }
    }

    private void Update()
    {
        timer -= Time.deltaTime;
        if (timer > 0f) return;
        timer = tickInterval;

        TickCrews();
        AssignTasks();
    }

    private void TickCrews()
    {
        foreach (var kvp in crewStates.ToList())
        {
            var crew = kvp.Key;
            var state = kvp.Value;

            if (crew == null)
            {
                ReleaseState(state);
                crewStates.Remove(crew);
                continue;
            }

            var agent = crew.GetComponent<NavMeshAgent>();
            if (agent == null || !agent.isOnNavMesh)
            {
                ResetCrew(crew);
                continue;
            }

            if (state.phase == CrewTaskPhase.Idle) continue;

            if (Time.time - state.startTime > taskTimeout)
            {
                ResetCrew(crew);
                continue;
            }

            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
            {
                if (state.phase == CrewTaskPhase.MovingToPickup)
                {
                    state.phase = CrewTaskPhase.MovingToMain;
                    state.startTime = Time.time;
                    crewStates[crew] = state;
                    crew.MoveTo(state.main);
                    continue;
                }

                if (state.phase == CrewTaskPhase.MovingToMain)
                {
                    state.phase = CrewTaskPhase.Acting;
                    crewStates[crew] = state;
                    continue;
                }

                if (state.phase == CrewTaskPhase.Acting && !crew.isOccupied)
                {
                    ResetCrew(crew);
                }
            }
        }
    }

    private void AssignTasks()
    {
        foreach (var crew in crewStates.Keys.ToArray())
        {
            if (crewStates[crew].phase != CrewTaskPhase.Idle) continue;
            if (!IsCrewValid(crew)) continue;

            if (TryAssignFire(crew)) continue;
            if (TryAssignLeak(crew)) continue;
            TryAssignCannon(crew);
        }
    }

    private bool TryAssignFire(AIController crew)
    {
        var fire = FindObjectsByType<Fire>(FindObjectsSortMode.None)
            .FirstOrDefault(f => f.Side == BoatSide.Enemy && f.CurrentTier > 0);

        if (fire == null) return false;

        var task = fire.GetComponent<TaskClickableObject>();
        if (task == null || task.isOccupied || reservedTasks.Contains(task)) return false;

        if (task.resourceNeeded == ResourceType.WaterBucket &&
            !crew.inventory.Has(ResourceType.WaterBucket))
        {
            if (PickupWaterTask == null ||
                PickupWaterTask.isOccupied ||
                reservedTasks.Contains(PickupWaterTask))
            {
                return false;
            }

            StartTaskChain(crew, PickupWaterTask, task);
            return true;
        }

        StartDirectTask(crew, task);
        return true;
    }

    private bool TryAssignLeak(AIController crew)
    {
        var leak = FindObjectsByType<Leak>(FindObjectsSortMode.None)
            .FirstOrDefault(l => l.Side == BoatSide.Enemy && l.CurrentTier > 0);

        if (leak == null) return false;

        var task = leak.GetComponent<TaskClickableObject>();
        if (task == null || task.isOccupied || reservedTasks.Contains(task)) return false;

        if (task.resourceNeeded == ResourceType.Plank &&
            !crew.inventory.Has(ResourceType.Plank))
        {
            if (PickupPlankTask == null ||
                PickupPlankTask.isOccupied ||
                reservedTasks.Contains(PickupPlankTask))
            {
                return false;
            }

            StartTaskChain(crew, PickupPlankTask, task);
            return true;
        }

        StartDirectTask(crew, task);
        return true;
    }

    private bool TryAssignCannon(AIController crew)
    {
        foreach (var cannon in cannons)
        {
            if (cannon == null || !cannon.gameObject.activeInHierarchy)
                continue;

            var task = cannon.GetComponent<TaskClickableObject>();
            if (task == null ||
                !task.gameObject.activeInHierarchy ||
                task.isOccupied ||
                reservedTasks.Contains(task))
                continue;

            if (task.resourceNeeded == ResourceType.Cannonball &&
                !crew.inventory.Has(ResourceType.Cannonball))
            {
                if (PickupCannonballTask == null ||
                    PickupCannonballTask.isOccupied ||
                    reservedTasks.Contains(PickupCannonballTask))
                {
                    continue;
                }

                StartTaskChain(crew, PickupCannonballTask, task);
                return true;
            }

            StartDirectTask(crew, task);
            return true;
        }

        return false;
    }

    private void StartTaskChain(AIController crew, TaskClickableObject pickup, TaskClickableObject main)
    {
        reservedTasks.Add(pickup);
        reservedTasks.Add(main);

        crewStates[crew] = new CrewTaskState
        {
            pickup = pickup,
            main = main,
            phase = CrewTaskPhase.MovingToPickup,
            startTime = Time.time
        };

        crew.MoveTo(pickup);
    }

    private void StartDirectTask(AIController crew, TaskClickableObject task)
    {
        reservedTasks.Add(task);

        crewStates[crew] = new CrewTaskState
        {
            pickup = null,
            main = task,
            phase = CrewTaskPhase.MovingToMain,
            startTime = Time.time
        };

        crew.MoveTo(task);
    }

    private void ResetCrew(AIController crew)
    {
        ReleaseState(crewStates[crew]);
        crewStates[crew] = new CrewTaskState { phase = CrewTaskPhase.Idle };
    }

    private void ReleaseState(CrewTaskState state)
    {
        if (state.pickup != null)
        {
            reservedTasks.Remove(state.pickup);
        }

        if (state.main != null)
        {
            reservedTasks.Remove(state.main);
        }
    }

    private bool IsCrewValid(AIController crew)
    {
        if (crew == null || !crew.gameObject.activeInHierarchy)
            return false;

        var agent = crew.GetComponent<NavMeshAgent>();
        return !crew.isOccupied && agent != null && agent.isOnNavMesh;
    }

    /// <summary>
    /// Applies BattleTag scaling by enabling only the first N crew slots and cannons.
    /// Uses active/inactive filtering so disabled objects won't get tasks.
    /// </summary>
    public void ApplyEncounterScaling(int crewCount, int cannonCount)
    {
        if (crewCount >= 0 && enemies != null)
        {
            for (int i = 0; i < enemies.Length; i++)
            {
                var slot = enemies[i];
                if (slot == null) continue;
                slot.gameObject.SetActive(i < crewCount);
            }
        }

        if (cannonCount >= 0 && cannons != null)
        {
            for (int i = 0; i < cannons.Count; i++)
            {
                var cannon = cannons[i];
                if (cannon == null) continue;
                cannon.gameObject.SetActive(i < cannonCount);
            }
        }
    }
}
