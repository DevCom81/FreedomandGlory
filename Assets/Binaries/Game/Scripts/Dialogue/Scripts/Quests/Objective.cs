using System.Collections;
using System.Collections.Generic;
using CrewManagement;
using UnityEngine;
using UnityEngine.Events;

namespace Quests
{
    public class Objective : ScriptableObject
    {
        #region Champs
        // INSPECTOR
        [SerializeField] public int objectiveId;
        [SerializeField] protected string description;
        // PRIVATE
        [SerializeField] private bool isDone = false;
        public Crew crew;
        // PUBLIC
        public string Description { get => description; set => description = value; }
        public bool IsDone { get => isDone; set => isDone = value; }
        public UnityEvent OnObjectiveFinished = new UnityEvent();
        #endregion

        #region Methods
        public virtual void UnlockObjective(Crew _crew)
        {
            this.crew = _crew;
            TestObjective();
        }
        public virtual string Display() { return description; }
        public virtual void Reset() 
        {
            isDone = false;
        }
        public virtual void ResetInstances() 
        {
        }
        public void CompleteObjective()
        {
            if (!isDone)
            {
                isDone = true;
                OnObjectiveFinished.Invoke();
            }
        }
        protected virtual void TestObjective(){}
        #endregion
    }
}
