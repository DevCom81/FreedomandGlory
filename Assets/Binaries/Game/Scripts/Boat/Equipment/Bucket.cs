using StateMachine;
using Tasks;
using UnityEngine;

namespace Boat.Equipment
{
    public class Bucket : Tool
    {
        #region Fields

        [SerializeField] private bool isFull = false;
        [SerializeField] private bool isAtEmplacement = true;
        [SerializeField] private GameObject child;

        #endregion

        #region Properties

        public bool IsFull { get { return isFull; } }

        public bool IsAtEmplacement { get { return isAtEmplacement; } }

        #endregion

        #region Events

        #endregion

        #region Methods


        #region Unity Life Cycle

        private void Start()
        {
            child = transform.GetChild(0).gameObject;
        }

        #endregion

        public override void Take(CrewMemberComponent _crewMember)
        {
            //Debug.Log("Bucket_TakeBucket");
            SetCrewMember(_crewMember);
            crewMember.playerLogo.SetObjectLogo(logoTool);
            isAtEmplacement = false;
            child.SetActive(false);

        }

        public override void Drop()
        {
            //Debug.Log("Bucket_DropBucket");
            if (crewMember)
                crewMember.playerLogo.DeleteObjectLogo();
            crewMember = null;
            isAtEmplacement = true;
            child.SetActive(true);
        }

        public override void Use()
        {
            //Debug.Log("Bucket_UseBucket");
            Empty();
        }


        public void Fill()
        {
            isFull = true;
        }

        public void Empty()
        {
            isFull = false;
        }

        #endregion
    }
}
