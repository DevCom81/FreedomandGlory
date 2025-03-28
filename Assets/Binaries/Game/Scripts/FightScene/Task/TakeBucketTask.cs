using Boat.Equipment;
using UnityEngine;
using UnityEngine.UI;

namespace Tasks
{
    public class TakeBucketTask : Task
    {
        #region Fields

        [SerializeField] private Bucket bucket;
        [SerializeField] private Button dropButton;

        #endregion

        #region Methods

        #region Unity Life Cycle


        protected override void Start()
        {
            base.Start();
            DisplayButton(false);
            bucket = GetComponentInChildren<Bucket>();
            OnTaskInitialized.AddListener(TakeBucket);
            OnTaskStopped.AddListener(() =>
            {
                dropButton.onClick.RemoveListener(DropBucket);
                DisplayButton(false);
            }
            );
            needToStopMovement = false;
        }

        #endregion

        #region Task

        protected override void CanPerformTask()
        {
            //canPerformTask = !crewMember.HasBucketInHands;
        }

        #endregion

        #region Action

        private void TakeBucket()
        {
            if (bucket.IsAtEmplacement)
            {
                bucket.Take(scriptableCharacter);
                bucket.Fill();
                crewMember.SetBucket(bucket);
                scriptableCharacter.playerLogo.SetObjectLogo(logoTask);
            }
            DisplayButton(true);
            dropButton.onClick.RemoveAllListeners();
            dropButton.onClick.AddListener(DropBucket);
        }

        private void DropBucket()
        {
            crewMember.DropToolFromHands();
            scriptableCharacter.playerLogo.DeleteObjectLogo();
            DisplayButton(false);
        }

        private void DisplayButton(bool _state)
        {
            dropButton.gameObject.SetActive(_state);
        }

        #endregion

        #endregion
    }
}
