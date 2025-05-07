using Attributes;
using Managers;
using System.Collections;
using System.Collections.Generic;
using Tasks.Manager;
using UnityEngine;

namespace Tasks
{
    public class RepairMastTask : TimerTask
    {
        #region Fields

        [Header("Settings")]
        [SerializeField] private bool isMastBroken = false;
        [SerializeField] private int step = 0;
        [SerializeField] private int maxStep = 3;

        #endregion

        #region Properties

        public bool IsMastBroken { get { return isMastBroken; } set { isMastBroken = value; } }

        public bool IsMastBrokenMaxStep { get { return step == maxStep; } }

        #endregion

        #region Methods

        #region Unity LifeCycle

        protected override void Start()
        {
            base.Start();
            OnTaskCompleted.AddListener(RepairingDone);
        }

        #endregion

        protected override void CanPerformTask()
        {
            canPerformTask = isMastBroken && crewMember.HasPlankInHands;
        }

        #region State

        private void BreakMast()
        {
            isMastBroken = true;
        }

        private void RepairingDone()
        {
            crewMember.UsePlank();
            //Debug.Log("REPAIRING DONE");
            isMastBroken = false;
        }


        #endregion

        #region Hole Steps

        [Button("Apply Damage")]
        public void ApplyDamage()
        {
            if (step == 0) BreakMast();

            step++;
            step = Mathf.Clamp(step, 0, 3);
            timer = defaultTimer * step;

            //Changer le sprite suivant le step


            if (step == 3)
            {
                
            }
        }

        #endregion

        #endregion

    }
}
