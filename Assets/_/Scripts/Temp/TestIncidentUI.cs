using System.Linq;
using Fight;
using UnityEngine;

public class TestIncidentUI : MonoBehaviour
{
    [field: SerializeField] public ZoneComponent ZoneComponent { get; private set; }
    
    public void TestFloodIncident()
    {
        var holeIncidentComponent = ZoneComponent.IncidentComponent.FirstOrDefault(i => i is HoleIncidentComponent);
        if (holeIncidentComponent != null && holeIncidentComponent.Incident.Enable == false)
        {
            holeIncidentComponent.Incident.EnableIncident();
        }
    }
    
    public void TestFireIncident()
    {
        var fireIncidentComponent = ZoneComponent.IncidentComponent.FirstOrDefault(i => i is FireIncidentComponent);
        if (fireIncidentComponent != null && fireIncidentComponent.Incident.Enable == false)
        {
            fireIncidentComponent.Incident.EnableIncident();
        }
    }
}
