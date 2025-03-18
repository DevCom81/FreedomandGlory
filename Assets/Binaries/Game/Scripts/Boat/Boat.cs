using Boat.Areas;
using Boat.Equipment;
using Boat.Parts;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Boat
{
    public class Boat : MonoBehaviour
    {
        #region Fields

        [Header("Boat Stats")]
        [SerializeField] private BoatStats stats;

        [SerializeField] private EquipmentManager equipmentManager;

        [SerializeField] private BoatAreaManager areaManager;

        [SerializeField] private BotCaptain botCaptain;

        #endregion

        #region Properties

        public BoatStats Stats { get { return stats; } }

        #endregion

        #region Methods

        #region Unity Life Cycle

        private void OnValidate()
        {
            equipmentManager = GetComponentInChildren<EquipmentManager>();
            areaManager = GetComponentInChildren<BoatAreaManager>();
        }

        private void Start()
        {
            if (botCaptain != null)
            {
                botCaptain.OnReload.AddListener(equipmentManager.ReloadCannons);
                botCaptain.OnShoot.AddListener(equipmentManager.FireCannons);
                botCaptain.StartShooting();
            }
        }

        private void Update()
        {
            if (botCaptain != null)
            {
                botCaptain.PlayUpdate(Time.deltaTime);
            }
        }

        #endregion

        #endregion

    }
}
