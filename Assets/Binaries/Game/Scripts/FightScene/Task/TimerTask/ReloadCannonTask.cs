using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Tasks
{
    [RequireComponent(typeof(FireCannonBallTask))]
    public class ReloadCannonTask : TimerTask
    {
        #region Fields

        private FireCannonBallTask fireCannonBallTask;
        private bool isReloadDone = false;

        #endregion

        #region Properties

        public bool IsReloadDone { get { return isReloadDone; } set { isReloadDone = value; } }

        #endregion

        #region Methods

        #region Unity Life Cycle

        protected override void Start()
        {
            base.Start();
            fireCannonBallTask = GetComponent<FireCannonBallTask>();

            OnTaskCompleted.AddListener(ReloadDone);
        }

        #endregion

        #region Task

        protected override void CanPerformTask()
        {
            canPerformTask = crewMember.HasCannonBullInHands && !isReloadDone;
        }

        #endregion

        #region State

        private void ReloadDone()
        {
            foreach(var cannon in fireCannonBallTask.Cannons)
            {
                cannon.Reload(crewMember.CannonBall);
            }
            isReloadDone = true;
            crewMember.UseCannonBall();
            fireCannonBallTask.ShowButton();
            fireCannonBallTask.ShowLogo();
        }

        public void Reload()
        {
            foreach (var cannon in fireCannonBallTask.Cannons)
            {
                cannon.Reload();
            }
        }

        #endregion

        #endregion
    }
}
