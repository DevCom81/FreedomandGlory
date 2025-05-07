using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Tasks
{
    public class ManipulateRudderTask : Task
    {
        #region Fields

        [SerializeField, Range(-1f, 1f)] private float deployment = 1f; // 0 stable; 1 right; -1 left

        [SerializeField] private Slider rudderSlider;

        #endregion

        #region Properties
        public float SailDeployment { get { return deployment; } }

        #endregion

        #region Methods

        #region Unity Life Cycle

        private void OnValidate()
        {
            if (rudderSlider == null)
            {
                //Debug.LogError("Please add the rudderSlider to this Component!");
            }
        }

        protected override void Start()
        {
            base.Start();
            needToStopMovement = false;
            if (rudderSlider.gameObject.activeSelf) rudderSlider.gameObject.SetActive(false);

            OnTaskInitialized.AddListener(PrepareSlider);
            OnTaskStopped.AddListener(DisableSlider);
        }

        #endregion

        #region Actions

        private void PrepareSlider()
        {
            rudderSlider.gameObject.SetActive(true);
            rudderSlider.value = deployment;
            rudderSlider.onValueChanged.AddListener(OnChangeDeployment);
        }

        private void DisableSlider()
        {
            rudderSlider.onValueChanged.RemoveListener(OnChangeDeployment);
            rudderSlider.gameObject.SetActive(false);
        }

        private void OnChangeDeployment(float _value)
        {
            deployment = _value;
            //Debug.Log("New Ropes Value : " + deployment);
        }

        #endregion

        #endregion
    }
}
