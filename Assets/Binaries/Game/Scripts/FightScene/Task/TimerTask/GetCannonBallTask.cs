using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Tasks
{
    public class GetCannonBallTask : TimerTask
    {

        #region Methods

        #region Unity Life Cycle

        protected override void Start()
        {
            base.Start();

            OnTaskCompleted.AddListener(AddCannonBall);
        }

        #endregion

        protected override void CanPerformTask()
        {
            canPerformTask = !crewMember.BulletInArms;
        }

        private void AddCannonBall()
        {
            crewMember.BulletInArms = true;
        }

        #endregion
    }
}
