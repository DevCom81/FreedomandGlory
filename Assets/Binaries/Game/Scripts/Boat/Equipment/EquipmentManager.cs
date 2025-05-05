using Managers;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Boat.Equipment
{
    public class EquipmentManager : MonoBehaviour
    {
        #region Fields

        [SerializeField] private Boat boat;
        [SerializeField] private List<CannonSide> cannonSides = new List<CannonSide>();
        [SerializeField] private CannonBallStackManager cannonBallStackManager;
        [SerializeField] private WaterPump waterPump;

        [SerializeField] private List<Tool> tools = new List<Tool>();

        #endregion

        #region Properties

        public BoatStats BoatStats { get { return boat.Stats; } }

        #endregion

        #region Methods

        #region Unity Life Cycle

        private void Awake()
        {
            boat = GetComponentInParent<Boat>();
        }

        private void OnValidate()
        {
            boat = GetComponentInParent<Boat>();
            cannonSides = GetComponentsInChildren<CannonSide>().ToList();
            cannonBallStackManager = GetComponentInChildren<CannonBallStackManager>();
            waterPump = GetComponentInChildren<WaterPump>();

            tools = GetComponentsInChildren<Tool>().ToList();

            foreach (var tool in tools)
            {
                tool.SetEquipmentManager(this);
            }
        }

        private void Start()
        {
            foreach (var cannon_side in cannonSides)
            {
                if (cannon_side.Side == CannonSide.ESide.LEFT)
                {
                    if (boat.IsBot)
                    {
                        cannon_side.Enable();
                    }
                    else
                    {
                        cannon_side.Disable();
                    }
                }
                else if (cannon_side.Side == CannonSide.ESide.RIGHT)
                {
                    if (boat.IsBot)
                    {
                        cannon_side.Disable();
                    }
                    else
                    {
                        cannon_side.Enable();
                    }
                }
            }
        }

        #endregion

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
                if (cannon_side.Side == CannonSide.ESide.LEFT)
                    cannon_side.FireCannonBallTask.FireCannons(FightManager.Instance.PlayerBoat.transform, false);
            }
        }

        #endregion
    }
}
