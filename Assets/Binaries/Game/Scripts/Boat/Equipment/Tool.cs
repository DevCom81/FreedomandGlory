using StateMachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Boat.Equipment
{
    public abstract class Tool : MonoBehaviour
    {
        #region Fields

        [SerializeField] protected CrewMemberComponent crewMember;
        [SerializeField] protected EquipmentManager equipmentManager;
        [SerializeField] protected bool isReusable = false;
        [SerializeField] protected Sprite logoTool;

        #endregion

        #region Properties

        public bool IsReusable { get { return isReusable; } }

        #endregion

        #region Events

        #endregion

        #region Methods


        #region Unity Life Cycle

        #endregion

        public abstract void Take(CrewMemberComponent _crewMember);

        public abstract void Drop();

        public abstract void Use();

        public void SetEquipmentManager(EquipmentManager _equipmentManager)
        {
            equipmentManager = _equipmentManager;
        }

        public void SetCrewMember(CrewMemberComponent _crewMember)
        {
            crewMember = _crewMember;
        }

        #endregion
    }
}
