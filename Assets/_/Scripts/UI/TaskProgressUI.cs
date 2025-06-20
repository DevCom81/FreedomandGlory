using Fight;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TaskProgressUI : MonoBehaviour
{
    [field: SerializeField] public TMP_Text TaskNameText { get; private set; }
    [field: SerializeField] public Slider TaskProgressSlider { get; private set; }
    
    public void SetIncidentText(TaskProgressUI incidentTextInstance, Incident incident)
    {
        incidentTextInstance.TaskNameText.text = $"{incident.DataIncident.Name} level {incident.Intensity}";
    }
}
