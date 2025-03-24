using Boat.Equipment;
using UnityEngine;
using UnityEngine.UI;

namespace Tasks
{
    public class TakeBucketTask : Task
    {
        [SerializeField] private Bucket bucket;
        [SerializeField] private Button dropButton;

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

        protected override void CanPerformTask()
        {
            //canPerformTask = !crewMember.HasBucketInHands;
        }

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
    }
}
