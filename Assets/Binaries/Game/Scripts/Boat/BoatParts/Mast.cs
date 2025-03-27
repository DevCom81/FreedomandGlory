using Boat.Data;
using System.Collections;
using System.Collections.Generic;
using Tasks;
using UnityEngine;

namespace Boat.Parts
{
    public class Mast : Part
    {
        #region Fields

        [Header("Settings")]
        [SerializeField] private EMastRef reference = EMastRef.NONE;
        [SerializeField] private MastData mastData;

        [Header("Components")]
        [SerializeField] private Sail[] sails;
        private RepairMastTask mastTask;


        #endregion

        #region 

        public MastData MastData { get { return mastData; } } 

        #endregion

        #region Methods

        #region Unity Life Cycle

        private void OnValidate()
        {
            sails = GetComponentsInChildren<Sail>();
            mastTask = GetComponent<RepairMastTask>();
        }

        private void Start()
        {
            if (reference == EMastRef.NONE)
            {
                Debug.LogError("Mast Reference cannot be NONE");
            }
            else
            {
                mastData = boatParts.BoatStats.BoatPartsData.GetMastDataByReference(reference);
            }

            if (mastData == null)
            {
                Debug.LogError("A Mast Data is missing");
            }
        }

        #endregion

        #endregion

    }
}
