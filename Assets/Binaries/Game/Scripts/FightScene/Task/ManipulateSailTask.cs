using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Tasks
{
    public class ManipulateSailTask : Task
    {
        #region Fields

        [SerializeField, Range(0f, 1f)] private float deployment = 1f; // 0 to enrolled sail ; 1 to deployed sail

        [SerializeField] private Slider ropesSlider;

        #endregion

        #region Properties
        public float SailDeployment { get { return deployment; } }

        #endregion

        #region Methods

        #region Unity Life Cycle

        private void OnValidate()
        {
            if (ropesSlider == null)
            {
                Debug.LogError("Please add the ropesSlider to this Component!");
            }
        }

        protected override void Start()
        {
            base.Start();
            needToStopMovement = false;
            if(ropesSlider.gameObject.activeSelf) ropesSlider.gameObject.SetActive(false);

            OnTaskInitialized.AddListener(PrepareSlider);
            OnTaskStopped.AddListener(DisableSlider);
        }

        #endregion

        #region Actions

        private void PrepareSlider()
        {
            ropesSlider.gameObject.SetActive(true);
            ropesSlider.value = deployment;
            ropesSlider.onValueChanged.AddListener(OnChangeDeployment);
        }

        private void DisableSlider()
        {
            ropesSlider.onValueChanged.RemoveListener(OnChangeDeployment);
            ropesSlider.gameObject.SetActive(false);
        }

        private void OnChangeDeployment(float _value)
        {
            deployment = _value;
            Debug.Log("New Ropes Value : " +  deployment);
        }

        #endregion

        #endregion
    }
}
