using System.Collections;
using System.Collections.Generic;
using Tasks;
using UnityEngine;

namespace Boat.Equipment
{
    public class WaterPump : MonoBehaviour
    {
        #region Fields

        [SerializeField] private EmptyWaterTask emptyWaterTask;

        #endregion

        #region Methods

        #region Unity Life Cycle

        private void OnValidate()
        {
            emptyWaterTask = GetComponent<EmptyWaterTask>();
        }

        #endregion

        #endregion
    }
}
