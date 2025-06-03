using UnityEngine;

namespace Fight
{
    public class TaskComponent : MonoBehaviour
    {
        public Task Task { get; private set; }
        public Second Second { get; private set; }
        [field: SerializeField] public DataTask DataTask { get; private set; }
        [field: SerializeField] public GameUI GameUI { get; private set; }

        public void Initialize(Task task, Second second)
        {
            Task = task;
            Second = second;
        }

        public void OnInterractTask()
        {
            Task.StartTask(Second);
            GameUI.SetActive(true);
            GameUI.SetTaskName(Task.Name);
            GameUI.SetProgressSliderTask(Task.Progress);
        }
    }
}