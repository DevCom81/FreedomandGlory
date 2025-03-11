using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Tasks;
using UnityEngine;

namespace Boat.Equipment
{
    public class CannonBallStackManager : MonoBehaviour
    {
        #region Fields

        [SerializeField] private List<GetCannonBallTask> getCannonBallTasks = new List<GetCannonBallTask>();

        #endregion

        #region Methods

        #region Unity Life Cycle

        private void OnValidate()
        {
            getCannonBallTasks = GetComponentsInChildren<GetCannonBallTask>().ToList();
        }

        #endregion

        #endregion
    }
}
