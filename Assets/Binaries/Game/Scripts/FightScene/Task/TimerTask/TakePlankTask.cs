using Boat.Equipment;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Tasks
{
    public class TakePlankTask : TimerTask
    {
        [SerializeField] private DropPlankTask dropPlankTask;
        [SerializeField] private Plank prefabPlank;
        protected override void Start()
        {
            base.Start();
            dropPlankTask = GetComponent<DropPlankTask>();
            prefabPlank = GetComponentInChildren<Plank>();
            OnTaskCompleted.AddListener(TakePlank);
        }

        protected override void CanPerformTask()
        {
            canPerformTask = !crewMember.HasPlankInHands;
        }

        private void TakePlank()
        {
            prefabPlank.Take(scriptableCharacter);
            crewMember.SetPlank(prefabPlank);
            dropPlankTask.DisplayDrop(true);
        }
    }
}
