using interactable;
using Managers;
using System.Collections;
using System.Collections.Generic;
using UI;
using UnityEngine;
using UnityEngine.AdaptivePerformance.VisualScripting;
using UnityEngine.Events;

namespace Tools
{
    public class HoleTask : MonoBehaviour, ITaskable
    {

        #region Champs

        private HolesManager holesManager;

        [Header("Settings")]
        [SerializeField] private bool isHoleAppeared = false;
        [SerializeField] private int step = 0;
        [SerializeField] private int maxStep = 3;
        public bool IsHoleAppeared { get {  return isHoleAppeared; } set { isHoleAppeared = value; } }

        public bool IsHoleMaxStep { get { return step == maxStep; } }

        [Header("Animation")]
        [SerializeField] CoroutinesStates _coroutines;

        private UnityEvent repaireHoleEvent = new UnityEvent();
        #endregion
   

        private void Awake()
        {
            holesManager = GetComponentInParent<HolesManager>();
            repaireHoleEvent.AddListener(RepairingDone);
        }

        public void ApplyDamage()
        {
            if(step == 0) AppearHole();

            step++;
            step = Mathf.Clamp(step, 0, 3);
            //Changer le sprite suivant le step


            if(step == 3)
            {
                holesManager.AddHole();
            }
        }


        public void AppearHole()
        {
            isHoleAppeared = true;
            gameObject.SetActive(true);
        }

        public void Disable()
        {
            step = 0;
            isHoleAppeared = false;
            gameObject.SetActive(false);
        } 
        
        public void RepairingDone()
        {
            Debug.Log("REPAIRING DONE");
            if(IsHoleMaxStep) holesManager.HoleRepaired();
            Disable();
        }
        
        
        public void PerformTask(Task _task)
        {
            _task.Stage = ETaskStage.SETUP;
            StartCoroutine(_coroutines.HoleCoroutine(repaireHoleEvent, _task));
        }
    }
}
