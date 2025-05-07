using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Boat.Parts
{
    public class Sail : Part
    {
        #region Fields

        //[SerializeField, Range(0f, 1f)] private float deployment = 1f; // 1 => deployed Not used atm

        [SerializeField] private Mast mast;

        [SerializeField] private Ropes[] sideRopes;

        #endregion

        #region Methods

        private void OnValidate()
        {
            mast = GetComponentInParent<Mast>();
            if(mast != null)
            {
                sideRopes = mast.GetComponentsInChildren<Ropes>();
            }
        }


        private void Start()
        {
        }

        #endregion
    }
}
