using System.Collections;
using System.Collections.Generic;
using Tasks;
using UnityEngine;

namespace Boat.Equipment
{
    public class CannonSide : MonoBehaviour
    {
        public enum ESide
        {
            NONE,
            LEFT,
            RIGHT,
            BOW,
            MAINDECK,
            STERN
        }

        #region Fields

        [SerializeField] private ESide side = ESide.NONE;
        private FireCannonBallTask fireTask;
        private ReloadCannonTask reloadTask;

        #endregion

        #region Properties

        public ESide Side { get { return side; } }

        public FireCannonBallTask FireCannonBallTask { get { return fireTask; } }
        public ReloadCannonTask ReloadTask { get { return reloadTask; } }

        #endregion

        #region Methods

        #region Unity Life Cycle

        private void Start()
        {
            fireTask = GetComponent<FireCannonBallTask>();
            reloadTask = GetComponent<ReloadCannonTask>();
        }

        private void OnValidate()
        {
            if(side == ESide.NONE)
            {
                Debug.LogError("You should choose a side");
            }
        }

        #endregion

        #endregion
    }
}
