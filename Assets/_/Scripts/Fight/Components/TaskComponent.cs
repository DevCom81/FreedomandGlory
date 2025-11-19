using BattleShip;
using UnityEngine;

namespace Fight
{
    public class TaskComponent : MonoBehaviour
    {
        [field: SerializeField] public TaskData DataTask { get; private set; }
        [field: SerializeField] public SelectableComponent SelectableComponent { get; private set; }
        [field: SerializeField] public TriggerCollision Trigger { get; private set; }
        [field: SerializeField] public Transform AnchorSecondStartTask { get; private set; }
        public Task Task { get; private set; }
        public CrewComponent CrewAssigned { get; set; }
        public SystemGameManager SystemGameManager { get; private set; }
        public Boat BoatOponent { get; private set; }

        public virtual void Initialize(Task task, Second second, SystemGameManager gameManager, Boat boat)
        {
            Task = task;
            SystemGameManager = gameManager;
            BoatOponent = boat;

            task.TaskCompleted += () =>
            {
                if (CrewAssigned)
                {
                    CrewAssigned.TaskAssigned = null;
                    CrewAssigned = null;
                }
            };

            if (AnchorSecondStartTask) AnchorSecondStartTask.gameObject.SetActive(false);
            SelectableComponent.Initialize();
        }

        public void OnInterractTask()
        {
            if (CrewAssigned == null) return;

            Task.StartTask(CrewAssigned.Second);

            if (Task.DataTask.name.Contains("PickUp"))
            {
                CrewAssigned.CrewAnimation.SwitchToTaskCollect();
                LookAtAnchor();
            }
            else if (Task.DataTask.name.Contains("ShootCanon"))
            {
                CrewAssigned.CrewAnimation.SwitchToTaskCanon();
                LookAtAnchor();
            }
            else
            {
                CrewAssigned.CrewAnimation.SwitchToIdle();
            }
        }

        public void OnAbortInterractTask()
        {
            Task.AbortTask();
            if (CrewAssigned)
            {
                CrewAssigned.TaskAssigned = null;
                CrewAssigned = null;
            }
        }

        public void LookAtAnchor()
        {
            if (AnchorSecondStartTask && CrewAssigned)
            {
                CrewAssigned.transform.rotation = AnchorSecondStartTask.rotation;
            }
        }

        // Conservé pour compatibilité mais non utilisé si on ne veut plus de triggers
        public void ResetCollider()
        {
            if (Trigger && Trigger.Collider)
            {
                Trigger.Collider.enabled = false;
                Trigger.Collider.enabled = true;
            }
        }
    }
}