using Boat.Areas;
using Boat.Data;
using Boat.Equipment;
using Boat.Parts;
using CrewManagement;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Boat
{
    public class Boat : MonoBehaviour
    {
        #region Fields

        [Header("Boat Type")]
        [SerializeField] public EBoatType boatType = EBoatType.NONE;

        [Header("Boat Stats")]

        [SerializeField] private Crew crew;
        [SerializeField] private BoatStats stats;

        [SerializeField] private EquipmentManager equipmentManager;

        [SerializeField] private BoatAreaManager areaManager;

        [SerializeField] private BotCaptain botCaptain;

        #endregion

        #region Properties

        public BoatStats Stats { get { return stats; } set { stats = value; }  }
        public Crew Crew { get { return crew; } set { crew = value; } }

        public BotCaptain BotCaptain { get => botCaptain; set { botCaptain = value; } } 

        #endregion

            #region Methods

            #region Unity Life Cycle

        private void OnValidate()
        {
            equipmentManager = GetComponentInChildren<EquipmentManager>();
            areaManager = GetComponentInChildren<BoatAreaManager>();

            if(EBoatType.NONE == boatType)
            {
                Debug.LogWarning("Boat type is NONE. Please use another type!");
            }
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


        public void BoatData(BoatStats _stats, BotCaptain _botCaptain = null)
        {
            stats = _stats;
            botCaptain = _botCaptain;
        }

        #endregion

    }
}
