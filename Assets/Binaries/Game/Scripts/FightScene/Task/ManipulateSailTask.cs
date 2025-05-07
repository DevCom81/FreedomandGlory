using Boat.Parts;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Tasks
{
    public class ManipulateSailTask : Task
    {
        #region Fields

        [SerializeField] private Slider ropesSlider;

        [SerializeField] private Ropes ropes;

        #endregion

        #region Properties

        #endregion

        #region Events

        #endregion

        #region Methods

        #region Unity Life Cycle

        private void OnValidate()
        {
            ropes = GetComponent<Ropes>();
            if (ropesSlider == null)
            {
                //Debug.LogError("Please add the ropesSlider to this Component!");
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
            ropesSlider.value = ropes.Mast.MastData.GetSailsDeployment();
            ropesSlider.onValueChanged.AddListener(OnChangeDeployment);
        }

        private void DisableSlider()
        {
            ropesSlider.onValueChanged.RemoveListener(OnChangeDeployment);
            ropesSlider.gameObject.SetActive(false);
        }

        private void OnChangeDeployment(float _value)
        {
            ropes.Mast.MastData.SetSailsDeployment(_value);
            //Debug.Log("New Ropes Value : " + _value);
        }

        #endregion

        #endregion
    }
}
