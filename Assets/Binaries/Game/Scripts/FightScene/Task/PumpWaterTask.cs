using Boat;
using UI;
using UnityEngine;

namespace Tasks
{
    public class PumpWaterTask : Task
    {
        [SerializeField] private BoatStats boatStats;
        [SerializeField, Range(0f, 100f)] private float floodPercent = 0f;
        [SerializeField, Range(0f, 100f)] private float maxPump = 25f;
        [SerializeField] private PumpSlider pumpSlider;

        protected override void Start()
        {
            base.Start();

            if (pumpSlider.gameObject.activeSelf) pumpSlider.gameObject.SetActive(false);

            OnTaskInitialized.AddListener(PrepareSlider);
            OnTaskStopped.AddListener(DisableSlider);

            pumpSlider.OnPump.AddListener(Pump);
        }

        private void PrepareSlider()
        {
            pumpSlider.gameObject.SetActive(true);
        }

        private void DisableSlider()
        {
            pumpSlider.gameObject.SetActive(false);
        }

        private void Pump(float _value)
        {
            Debug.Log("Pump : " + _value);
            boatStats.BoatStatsData.WaterFlood -= _value * maxPump;

            boatStats.BoatStatsData.WaterFlood = Mathf.Clamp(boatStats.BoatStatsData.WaterFlood, 0f, 100f);
        }

        private void Update()
        {
            if (pumpSlider.gameObject.activeSelf && !pumpSlider.IsReloading)
            {
                pumpSlider.interactable = boatStats.BoatStatsData.WaterFlood != 0f;
            }
        }
    }
}
