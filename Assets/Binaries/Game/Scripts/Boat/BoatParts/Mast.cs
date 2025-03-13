using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Boat.Parts
{
    public class Mast : MonoBehaviour
    {
        #region Fields

        [SerializeField] private Sail[] sails;

        #endregion

        #region Methods

        #region Unity Life Cycle

        private void OnValidate()
        {
            sails = GetComponentsInChildren<Sail>();
        }

        #endregion

        #endregion

    }
}
