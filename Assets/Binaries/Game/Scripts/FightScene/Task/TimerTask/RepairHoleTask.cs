using Managers;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Tasks
{
    public class RepairHoleTask : TimerTask
    {
        #region Fields

        private HolesManager holesManager;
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
            holesManager = GetComponentInParent<HolesManager>();
            OnTaskCompleted.AddListener(RepairingDone);
        }

        #endregion

        #region Success

        private void RepairingDone()
        {
            Debug.Log("REPAIRING DONE");
            if (IsHoleMaxStep) holesManager.HoleRepaired();
            Disable();
        }

        #endregion

        #region State

        public void AppearHole()
        {
            isHoleAppeared = true;
            gameObject.SetActive(true);
        }

        private void Disable()
        {
            step = 0;
            isHoleAppeared = false;
            gameObject.SetActive(false);
        }

        #endregion

        #region Hole Steps

        public void ApplyDamage()
        {
            if (step == 0) AppearHole();

            step++;
            step = Mathf.Clamp(step, 0, 3);
            //Changer le sprite suivant le step


            if (step == 3)
            {
                holesManager.AddHole();
            }
        }

        #endregion

        #endregion

    }
}
