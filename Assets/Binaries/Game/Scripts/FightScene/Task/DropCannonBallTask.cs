using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Tasks
{
    public class DropCannonBallTask : Task
    {
        #region Fields

        [SerializeField] private Button dropButton;

        #endregion

        #region Methods

        #region Unity Life Cycle

        protected override void Start()
        {
            base.Start();

            OnTaskInitialized.AddListener(() => DisplayDrop(true));
            OnTaskStopped.AddListener(() => DisplayDrop(false));
        }

        #endregion

        #region Task

        protected override void CanPerformTask()
        {
            canPerformTask = crewMember.HasCannonBullInHands;
        }

        #endregion

        #region Action

        public void DisplayDrop(bool _state)
        {
            if ((_state))
            {
                dropButton.onClick.AddListener(Drop);
            }
            else
            {
                dropButton.onClick.RemoveListener(Drop);
            }
            dropButton.gameObject.SetActive(_state);
        }

        private void Drop()
        {
            crewMember.DropToolFromHands();
            DisplayDrop(false);
        }

        #endregion

        #endregion
    }
}
