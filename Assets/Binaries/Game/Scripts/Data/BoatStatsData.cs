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

    [Serializable]
    public class BoatStatsData : IEditor
    {
        [Header("Health")]
        public float currentHealth;
        public float maxHealth;

        [Header("Ammos")]
        public int currentAmmos;
        public int maxAmmos;
        public int ammunitionStorage;
        public float fireRate;

        [Header("BoatParts")]
        public BoatPartsData boatPartsData = new BoatPartsData();

        [Header("Settings")]
        [SerializeField, Range(0f, 1f)] private float accuracy = 0f;
        [Range(0f, 100f)] public float sailDeploymentAccuracyModifier = 25f;

        [SerializeField, Range(0f, 1f)] private float swiftness = 0f;

        public float Accuracy { get { CalculateAccuracy(); return accuracy; } }
        public float Swiftness { get { CalculateAccuracy(); return swiftness; } }

        public void CalculateAccuracy()
        {
            accuracy = 0f;
            // TODO : Define a tab with a percent of accuracy per objects which can modify the accuracy
            float accuracySails = boatPartsData.GetAverageDeploymentSails() * sailDeploymentAccuracyModifier;

            accuracy += accuracySails;
        }

        public void CalculateSwiftness()
        {
            swiftness = 0;

            swiftness += boatPartsData.GetAverageDeploymentSails() * sailDeploymentAccuracyModifier;
        }

        public void OnValidate()
        {
            boatPartsData.OnValidate();
        }
    }
}
