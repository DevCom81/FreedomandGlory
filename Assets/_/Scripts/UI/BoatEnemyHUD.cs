using System.Collections.Generic;
using System.Linq;
using Fight;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BoatEnemyHUD : MonoBehaviour
{
    [field: SerializeField] public Slider HitPointsSlider { get; private set; }



    public Fight.Boat Boat { get; private set; }

    public void Initialize(Fight.Boat boat)
    {
        Boat = boat;

        HitPointsSlider.maxValue = boat.HitPoints.Max;
        HitPointsSlider.value = boat.HitPoints.Value;

        boat.HitPointsChanged += SetHitPoints;
        boat.HitPointsChanged += SetHitPoints;
    }

    

    public void SetMaxHitPoints(float value)
    {
        HitPointsSlider.maxValue = value;
    }

    public void SetHitPoints(float _)
    {
        HitPointsSlider.value = Boat.HitPoints.Value;
    }

}
