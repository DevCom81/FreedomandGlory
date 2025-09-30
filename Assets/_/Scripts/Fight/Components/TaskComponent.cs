using System.Linq;
using BattleShip;
using UnityEngine;

namespace Fight
{
    public class TaskComponent : MonoBehaviour
    {
        public Task Task { get; private set; }
        public CrewComponent Crew { get; set; }
        [field: SerializeField] public TaskData DataTask { get; private set; }
        public SystemGameManager SystemGameManager { get; private set; }
        public Boat BoatOponent { get; private set; }
        [field: SerializeField] public SelectableComponent SelectableComponent { get; private set; }

        public virtual void Initialize(Task task, Second second, SystemGameManager gameManager, Boat boat)
        {
            Task = task;
            // Second = second;
            SystemGameManager = gameManager;
            BoatOponent = boat;
        }

        public void OnInterractTask()
        {
            if(Crew == null) return;
            Task.StartTask(Crew.Second);

            Crew.Animator.SetFloat(Animator.StringToHash("Blend"), 0);

            if (Task.DataTask.name.Contains("PickUp"))
            {
                Crew.Animator.Play("collect");
            }
            else if (Task.DataTask.name.Contains("ShootCanon"))
            {
                Crew.Animator.Play("ReloadingCanon");
            }
        }

        public void OnAbortInterractTask()
        {
            Task.AbortTask();
        }
    }
}