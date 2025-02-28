using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using interactable;
using Managers;
using UnityEngine.Events;

namespace Tools
{
    public class RepairMastTask : MonoBehaviour, ITaskable
    {
        #region Champs

        [Header("Settings")]


        [Header("Animation")]
        [SerializeField] CoroutinesStates _coroutines;

        private UnityEvent repairMastEvent = new UnityEvent();
        #endregion

        private void Start()
        {
            repairMastEvent.AddListener(RepairingDone);
        }

        public void RepairingDone()
        {
            Debug.Log("Repairing Mast Done");
        }

        public void PerformTask(Task _task)
        {
            _task.Stage = ETaskStage.SETUP;
            StartCoroutine(_coroutines.HoleCoroutine(repairMastEvent, _task));
        }
    }
}
