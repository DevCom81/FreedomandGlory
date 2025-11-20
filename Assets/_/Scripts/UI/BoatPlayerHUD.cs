using System;
using System.Collections.Generic;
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
    [field: SerializeField] public TMP_Text BoatNameText { get; private set; }
    [field: SerializeField] public SerializableDictionary<Resource, TMP_Text> RessourceAmount { get; private set; }
    public Fight.Boat Boat { get; private set; }
    private int CurrentFireEnabledCount = 0;

    public void Initialize(Fight.Boat boat)
    {
        Boat = boat;

        if (BoatNameText != null && boat.Seconds.Length > 0)
        {
            string firstCrewName = boat.Seconds[0].Data.Name;
            BoatNameText.text = $"{firstCrewName}'s Boat";
        }

        HitPointsSlider.maxValue = boat.HitPoints.Max;
        FloodSlider.maxValue = boat.FloodPoints.Max;

        HitPointsSlider.value = boat.HitPoints.Value;
        FloodSlider.value = boat.FloodPoints.Value;

        InitializeResourceUI();
        boat.ResourceConsumed += (Resource r, int i) => UpdateResourceCounts(r, i);

        foreach (var zone in boat.Zones)
        {
            foreach (Incident incident in zone.Incidents)
            {
                if (incident.DataIncident == FireData)
                {
                    incident.IncidentEnabled += () =>
                    {
                        CurrentFireEnabledCount++;
                        FireSlider.value = 1;
                    };
                    incident.IncidentCompleted += () =>
                    {
                        CurrentFireEnabledCount = Math.Max(0, CurrentFireEnabledCount - 1);
                        if (CurrentFireEnabledCount == 0)
                        {
                            FireSlider.value = 0;
                        }
                    };
                }
            }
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
    }

    private void OnIncidentAdded(Incident incident)
    {
        if (incident.DataIncident == FireData)
        {
            Debug.Log("Please be this simple ! ");
            incident.IncidentEnabled += () =>
            {
                CurrentFireEnabledCount++;
                FireSlider.value = 1;
            };
            incident.IncidentCompleted += () =>
            {
                CurrentFireEnabledCount = Math.Max(0, CurrentFireEnabledCount - 1);
                if (CurrentFireEnabledCount == 0)
                {
                    FireSlider.value = 0;
                }
            };
        }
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
