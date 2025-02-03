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
        [SerializeField] protected string _description;
        // PRIVATE
        [SerializeField] private bool _isDone = false;
        [SerializeField] private bool _isUnlocked = false;
        protected Crew _crew;
        // PUBLIC
        public string Description { get => _description; set => _description = value; }
        public bool IsDone { get => _isDone; set => _isDone = value; }
        public UnityEvent OnObjectiveFinished = new UnityEvent();
        #endregion

        #region Methods
        public virtual void UnlockObjective(Crew crew)
        {
            _isUnlocked = true;
            _crew = crew;
            TestObjective();
        }
        public virtual string Display() { return _description; }
        public virtual void Reset() 
        {
            _isDone = false;
            _isUnlocked = false;
        }
        public void CompleteObjective()
        {
            if (!_isDone && _isUnlocked)
            {
                _isDone = true;
                OnObjectiveFinished.Invoke();
            }
        }
        protected virtual void TestObjective(){}
        #endregion
    }
}
