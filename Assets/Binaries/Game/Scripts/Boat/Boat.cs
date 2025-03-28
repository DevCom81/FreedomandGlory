using Boat.Areas;
using Boat.Data;
using Boat.Equipment;
using Boat.UI;
using CrewManagement;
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

        [Header("Boat Managers")]

        [SerializeField] private EquipmentManager equipmentManager;

        [SerializeField] private BoatAreaManager areaManager;

        [SerializeField] private BotCaptain botCaptain;

        [SerializeField] private BoatUIManager boatUIManager;

        [SerializeField] private CharacterBoatUI characterBoatUI;

        #endregion

        #region Properties

        public BoatStats Stats { get { return stats; } set { stats = value; } }
        public Crew Crew { get { return crew; } set { crew = value; } }

        public BotCaptain BotCaptain { get => botCaptain; set { botCaptain = value; } }

        public BoatAreaManager BoatAreaManager { get => areaManager; }

        public BoatUIManager BoatUIManager { get => boatUIManager; }

        public CharacterBoatUI CharacterBoatUI { get => characterBoatUI; }

        public bool IsBot { get => botCaptain != null; }

        #endregion

        #region Methods

        #region Unity Life Cycle

        private void OnValidate()
        {
            equipmentManager = GetComponentInChildren<EquipmentManager>();
            areaManager = GetComponentInChildren<BoatAreaManager>();
            boatUIManager = GetComponentInChildren<BoatUIManager>();
            characterBoatUI = GetComponentInChildren<CharacterBoatUI>();

            if (EBoatType.NONE == boatType)
            {
                Debug.LogWarning("Boat type is NONE. Please use another type!");
            }
        }

        private void Start()
        {
            equipmentManager = GetComponentInChildren<EquipmentManager>();
            areaManager = GetComponentInChildren<BoatAreaManager>();
            boatUIManager = GetComponentInChildren<BoatUIManager>();
            characterBoatUI = GetComponentInChildren<CharacterBoatUI>();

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
