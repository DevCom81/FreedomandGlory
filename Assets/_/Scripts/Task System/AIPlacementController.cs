using UnityEngine;
using UnityEngine.AI;
using System;
using System.Collections;

public class AIPlacementController : MonoBehaviour
{
    public event Action OnDestinationReached;
    public event Action OnDestinationCanceled;
    public event Action<Vector3> OnMoveStarted;

    private NavMeshAgent agent;
    private Coroutine moveRoutine;
    private bool isMoving;

    private float baseSpeed;

    public bool IsMoving => isMoving;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        baseSpeed = agent.speed;
    }

    public void MoveTo(Vector3 position)
    {
        CancelMove();

        agent.isStopped = false;
        agent.SetDestination(position);
        isMoving = true;

        OnMoveStarted?.Invoke(position);

        moveRoutine = StartCoroutine(CheckArrival());
    }

    public void CancelMove()
    {
        if (!isMoving)
            return;

        isMoving = false;

        if (moveRoutine != null)
            StopCoroutine(moveRoutine);

        agent.isStopped = true;
        agent.ResetPath();

        OnDestinationCanceled?.Invoke();
    }

    private IEnumerator CheckArrival()
    {
        while (isMoving)
        {
            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
            {
                isMoving = false;
                agent.isStopped = true;
                OnDestinationReached?.Invoke();
                yield break;
            }

            yield return null;
        }
    }

    public void UpdateSpeed(float newSpeed)
    {
        agent.speed = newSpeed;
    }

    public void UpdateSpeedByMultiplier(float multiplier)
    {
        agent.speed = baseSpeed * multiplier;
    }
}
