using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Tasks
{
    public class GetCannonBallTask : TimerTask
    {

        protected override void Start()
        {
            base.Start();

            OnTaskCompleted.AddListener(AddCannonBall);
        }

        private void AddCannonBall()
        {
            crewMember.BulletInArms = true;
        }

        protected override void CanPerformTask()
        {
            canPerformTask = crewMember.BulletInArms;
        }
    }
}
