using Boat.Equipment;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Tasks
{
    public class GetCannonBallTask : TimerTask
    {
        [SerializeField] private DropCannonBallTask dropCannonBallTask;
        [SerializeField] private CannonBall cannonBall;
        #region Methods

        #region Unity Life Cycle

        protected override void Start()
        {
            base.Start();
            dropCannonBallTask = GetComponent<DropCannonBallTask>();
            OnTaskCompleted.AddListener(AddCannonBall);
        }

        #endregion

        protected override void CanPerformTask()
        {
            canPerformTask = !crewMember.HasCannonBullInHands;
        }

        private void AddCannonBall()
        {
            cannonBall.Take(scriptableCharacter);
            crewMember.SetCannonBall(cannonBall);
            dropCannonBallTask.DisplayDrop(true);
        }

        #endregion
    }
}
