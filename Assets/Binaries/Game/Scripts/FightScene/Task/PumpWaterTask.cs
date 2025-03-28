using Boat;
using Boat.Equipment;
using UI;
using UnityEngine;

namespace Tasks
{
    public class PumpWaterTask : Task
    {
        #region Fields

        [SerializeField] private EquipmentManager equipmentManager;
         private BoatStats boatStats;
        [SerializeField, Range(0f, 100f)] private float floodPercent = 0f;
        [SerializeField, Range(0f, 100f)] private float maxPump = 25f;
        [SerializeField] private PumpSlider pumpSlider;

        #endregion

        #region Methods

        #region Unity Life Cycle

        private void OnValidate()
        {
            equipmentManager = GetComponentInParent<EquipmentManager>();
        }

        private void Awake()
        {
            equipmentManager = GetComponentInParent<EquipmentManager>();
        }

        protected override void Start()
        {
            base.Start();

            if (pumpSlider.gameObject.activeSelf) pumpSlider.gameObject.SetActive(false);

            OnTaskInitialized.AddListener(PrepareSlider);
            OnTaskStopped.AddListener(DisableSlider);

            pumpSlider.OnPump.AddListener(Pump);

            boatStats = equipmentManager.BoatStats;
        }

        private void Update()
        {
            if (pumpSlider.gameObject.activeSelf && !pumpSlider.IsReloading)
            {
                pumpSlider.interactable = boatStats.BoatStatsData.WaterFlood != 0f;
            }
        }

        #endregion

        #region Slider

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

        #endregion

        #endregion
    }
}
