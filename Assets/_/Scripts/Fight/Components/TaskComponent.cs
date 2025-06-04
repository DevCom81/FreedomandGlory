using UnityEngine;

namespace Fight
{
    public class TaskComponent : MonoBehaviour
    {
        public Task Task { get; private set; }
        public Second Second { get; private set; }
        [field: SerializeField] public DataTask DataTask { get; private set; }
        // public GameUI GameUI { get; private set; }
        public SystemGameManager SystemGameManager { get; private set; }
        public Boat BoatOponent { get; private set; }

        public virtual void Initialize(Task task, Second second, GameUI gameUI, SystemGameManager gameManager, Boat boat)
        {
            Task = task;
            Second = second;
            // GameUI = gameUI;
            SystemGameManager = gameManager;
            BoatOponent = boat;
        }

        public void OnInterractTask()
        {
            Task.StartTask(Second);
            // GameUI.SetActive(true);
            // GameUI.SetTaskName(Task.Name);
            // GameUI.SetProgressSliderTask(Task.Progress);
        }
    }
}