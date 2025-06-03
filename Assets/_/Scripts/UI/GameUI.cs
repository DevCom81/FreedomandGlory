using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Fight
{
    public class GameUI : SystemManager
    {
        [field: SerializeField] public Canvas canvas { get; private set; }
        [field: SerializeField] public TextMeshProUGUI TaskName { get; private set; }
        [field: SerializeField] public Slider SliderProgressTask { get; private set; }
        public bool IsActive { get; private set; }

        public void SetActive(bool isActive)
        {
            IsActive = isActive;
            canvas.enabled = isActive;
        }

        public void SetTaskName(string taskName)
        {
            TaskName.text = taskName;
        }

        public void SetProgressSliderTask(float value)
        {
            SliderProgressTask.value = value;
        }
    }
}
