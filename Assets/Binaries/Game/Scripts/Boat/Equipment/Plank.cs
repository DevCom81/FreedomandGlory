using StateMachine;
using System.Collections;
using System.Collections.Generic;
using UI;
using UnityEngine;

namespace Boat.Equipment
{
    public class Plank : Tool
    {
        public override void Drop()
        {
            crewMember.playerLogo.DeleteObjectLogo();
            //Debug.Log("Drop Plank");
        }

        public override void Take(CrewMemberComponent _crewMember)
        {
            SetCrewMember(_crewMember);
            //Debug.Log("Take Plank");
            crewMember.playerLogo.SetObjectLogo(logoTool);
        }

        public override void Use()
        {
            crewMember.playerLogo.DeleteObjectLogo();
            equipmentManager.BoatStats.BoatStatsData.UsePlank();
        }

        // Start is called before the first frame update
        void Start()
        {
        
        }

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
