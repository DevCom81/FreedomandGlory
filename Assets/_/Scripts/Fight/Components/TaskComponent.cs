using UnityEngine;

namespace Fight
{
    public class TaskComponent : MonoBehaviour
    {
        public Zone zone { get; private set; }
        public Task Task { get; private set; }
        public DataTask DataTask { get; private set; }

        public void OnInterractTask()
        {
            // Task.StartTask()
        }
    }
}