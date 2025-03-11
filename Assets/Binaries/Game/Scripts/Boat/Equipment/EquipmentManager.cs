using Managers;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Boat.Equipment
{
    public class EquipmentManager : MonoBehaviour
    {
        [SerializeField] private List<CannonSide> cannonSides = new List<CannonSide>();
        [SerializeField] private CannonBallStackManager cannonBallStackManager;
        [SerializeField] private WaterPump waterPump;

        private void OnValidate()
        {
            cannonSides = GetComponentsInChildren<CannonSide>().ToList();
            cannonBallStackManager = GetComponentInChildren<CannonBallStackManager>();
            waterPump = GetComponentInChildren<WaterPump>();
        }

        public void ReloadCannons()
        {
            foreach (var cannon_side in cannonSides)
            {
                if (cannon_side.Side == CannonSide.ESide.LEFT)
                    cannon_side.ReloadTask.Reload();
            }
        }

        public void FireCannons()
        {
            foreach (var cannon_side in cannonSides)
            {
                if(cannon_side.Side == CannonSide.ESide.LEFT)
                    cannon_side.FireCannonBallTask.FireCannons(FightManager.Instance.PlayerBoat.transform);
            }
        }
    }
}
