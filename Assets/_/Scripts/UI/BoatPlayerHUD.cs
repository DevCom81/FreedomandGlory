using System.Collections.Generic;
using System.Linq;
using Fight;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BoatPlayerHUD : MonoBehaviour
{
    [field: SerializeField] public Slider HitPointsSlider { get; private set; }
    [field: SerializeField] public Slider FloodSlider { get; private set; }
    [field: SerializeField] public Slider FireSlider { get; private set; }
    [field: SerializeField] public IncidentData FireData { get; private set; }
    [field: SerializeField] public SerializableDictionary<Resource, TMP_Text> RessourceAmount { get; private set; }



    public Fight.Boat Boat { get; private set; }

    public void Initialize(Fight.Boat boat)
    {
        Boat = boat;

        HitPointsSlider.maxValue = boat.HitPoints.Max;
        FloodSlider.maxValue = boat.FloodPoints.Max;

        HitPointsSlider.value = boat.HitPoints.Value;
        FloodSlider.value = boat.FloodPoints.Value;

        InitializeResourceUI();
        boat.ResourceConsumed += (Resource r, int i) => UpdateResourceCounts(r,i);

        foreach (var zone in boat.Zones)
        {
            zone.IncidentAdded += OnIncidentAdded;
        }

        boat.HitPointsChanged += SetHitPoints;
        boat.HitPointsChanged += SetHitPoints;

        boat.FloodPointsChanged += SetFloodPoints;
        boat.FloodPointsChanged += SetFloodPoints;
    }

    public void InitializeResourceUI()
    {
        foreach (KeyValuePair<Resource, TMP_Text> ressourceAmount in RessourceAmount)
        {
            ressourceAmount.Value.text = Boat.GetResourceAmount(ressourceAmount.Key).ToString();
        }
        // foreach (var resource in Boat.DataBoat.Resources)
        // {
        //     TextMeshProUGUI instance = new GameObject().AddComponent<TextMeshProUGUI>();
        //     instance.transform.SetParent(ResourceLayout.transform);
        //     instance.transform.localScale = Vector3.one;
        //     instance.text = $"{resource.Name}: {Boat.GetResourceAmount(resource)}";
        //     instance.fontSize = 14;
        //     _resourceValues.Add((instance, resource));
        // }
    }


    private void OnIncidentAdded(Incident incident)
    {
        if (incident.DataIncident == FireData)
        {
            Debug.Log("Fire Added");
            incident.IncidentEnabled += () =>
            {
                if (Boat.GetIncidentAmount(FireData) > 0)
                {
                    FireSlider.value = 1;
                    Debug.Log("Fire Show");
                }
            };
            incident.IncidentCompleted += () =>
            {
                if (Boat.GetIncidentAmount(FireData) == 0)
                {
                    FireSlider.value = 0;
                    Debug.Log("Fire Hide");
                }
            };
        }
        // TaskProgressUI incidentTextInstance = InstantiateTaskProgressUI(IncidentList.transform);
        // incidentTextInstance.SetIncidentText(incidentTextInstance, incident);

            // incidentTextInstance.gameObject.SetActive(incident.Enable);

            // incident.IncidentProgressed += () => incidentTextInstance.TaskProgressSlider.value = incident.TimerEffect.NormalizedProgress();
            // incident.IntensityChanged += () => incidentTextInstance.SetIncidentText(incidentTextInstance, incident);
            // incident.IncidentCompleted += () =>
            // {
            //     incidentTextInstance.gameObject.SetActive(false);
            //     UpdateTaskCounts();
            // };
            // incident.IncidentEnabled += () =>
            // {
            //     incidentTextInstance.gameObject.SetActive(true);
            //     UpdateTaskCounts();
            // };

            // UpdateTaskCounts();
    }

    private void UpdateResourceCounts(Resource changedResource, int amount)
    {
        if (RessourceAmount.ContainsKey(changedResource))
        {
            RessourceAmount[changedResource].text = Boat.GetResourceAmount(changedResource).ToString();
        }
    }

    public void SetMaxHitPoints(float value)
    {
        HitPointsSlider.maxValue = value;
    }

    public void SetMaxFloodPoints(float value)
    {
        FloodSlider.maxValue = value;
    }

    public void SetHitPoints(float _)
    {
        HitPointsSlider.value = Boat.HitPoints.Value;
    }

    public void SetFloodPoints(float _)
    {
        FloodSlider.value = Boat.FloodPoints.Value;
    }

}
