using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Boat.Data
{
    public interface IEditor
    {
        void OnValidate();
    }

    public enum EBoatType
    {
        NONE = 0,
        GALLEON = 1,
    }

    [Serializable]
    public class BoatStatsData : IEditor
    {
        [Header("Boat Type")]
        public EBoatType type = EBoatType.GALLEON;


        [Header("Health")]
        public float currentHealth;
        public float maxHealth;

        [Header("Ammos")]
        public int currentAmmos;
        public int maxAmmos;
        public int ammunitionStorage;
        public float fireRate;

        [Header("Planks")]
        public int maxPlanks = 100;
        public int planks = 50;

        [Header("Water Flood")]
        public float waterFlood = 0f;

        [Header("BoatParts")]
        public BoatPartsData boatPartsData = new BoatPartsData();

        [Header("Settings")]
        [SerializeField, Range(0f, 1f)] private float accuracy = 0f;
        [Range(0f, 100f)] public float sailDeploymentAccuracyModifier = 25f;

        [SerializeField, Range(0f, 1f)] private float swiftness = 0f;

        public float Accuracy { get { CalculateAccuracy(); return accuracy; } }
        public float Swiftness { get { CalculateAccuracy(); return swiftness; } }

        public float WaterFlood { get { return waterFlood; } set {  waterFlood = value; waterFlood = Mathf.Clamp(waterFlood, 0f, 100f); } } 

        public bool HasSunk { get { return waterFlood == 100f; } }

        #region Plank
        public bool IsPlankEmpty { get { return planks == 0; } }
        public bool IsPlankLeft { get { return planks > 0; } }

        #endregion

        public void CalculateAccuracy()
        {
            accuracy = 0f;
            // TODO : Define a tab with a percent of accuracy per objects which can modify the accuracy
            float accuracySails = (boatPartsData.GetAverageDeploymentSails() * sailDeploymentAccuracyModifier) / 100f;

            accuracy += accuracySails;
        }

        public void CalculateSwiftness()
        {
            swiftness = 0;

            swiftness += (boatPartsData.GetAverageDeploymentSails() * sailDeploymentAccuracyModifier) / 100f;
        }

        public void UsePlank()
        {
            planks--;
        }


        public void OnValidate()
        {
            boatPartsData.OnValidate();
        }
    }
}
