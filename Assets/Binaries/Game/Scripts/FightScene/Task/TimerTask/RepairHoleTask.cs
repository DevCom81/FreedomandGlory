using Attributes;
using Boat.Parts;
using CrewManagement;
using Managers;
using System.Collections;
using System.Collections.Generic;
using Tasks.Manager;
using UnityEngine;

namespace Tasks
{
    public class RepairHoleTask : TimerTask
    {
        #region Fields

        [SerializeField] private HoleTaskManager holesManager;
        private Hole hole;
        [Header("Settings")]
        [SerializeField] private bool isHoleAppeared = false;
        [SerializeField] private int step = 0;
        [SerializeField] private int maxStep = 3;

        #endregion

        #region Properties

        public bool IsHoleAppeared { get { return isHoleAppeared; } set { isHoleAppeared = value; } }

        public bool IsHoleMaxStep { get { return step == maxStep; } }

        #endregion

        #region Methods

        #region Unity LifeCycle

        protected override void Start()
        {
            base.Start();
            holesManager = GetComponentInParent<HoleTaskManager>();
            hole = GetComponent<Hole>();
            OnTaskCompleted.AddListener(RepairingDone);
        }

        private void OnValidate()
        {
            holesManager = GetComponentInParent<HoleTaskManager>();
            hole = GetComponent<Hole>();
        }

        #endregion

        #region State

        protected override void CanPerformTask()
        {
            canPerformTask = crewMember.HasPlankInHands;
        }

        private void RepairingDone()
        {
            crewMember.UsePlank();
            if (IsHoleMaxStep) holesManager.HoleRepaired();
            DisableHole();
        }


        public void AppearHole()
        {
            isHoleAppeared = true;
            if (!holesManager)
                holesManager = GetComponentInParent<HoleTaskManager>();
            holesManager.countHoleAppeared++;
            gameObject.SetActive(true);
        }

        public void DisableHole()
        {
            step = 0;
            isHoleAppeared = false;
            if (!holesManager)
                holesManager = GetComponentInParent<HoleTaskManager>();
            holesManager.countHoleAppeared--;
            gameObject.SetActive(false);
        }

        #endregion

        #region Hole Steps

        [Button("Apply Damage")]
        public void ApplyDamage()
        {
            if (step == 0) AppearHole();

            step++;
            
            step = Mathf.Clamp(step, 0, 3);
            if (!hole)
                hole = GetComponent<Hole>();
            hole.SwitchSprite(step - 1);


            if (step == 3)
            {
                holesManager.AddHole();
            }
        }

        #endregion

        #endregion

    }
}
