using System.Collections.Generic;
using UnityEngine;
using UI;
using System.Linq;
using Attributes;
using Boat;
using Managers;

namespace Tasks.Manager
{
    public class HoleTaskManager : MonoBehaviour
    {
        #region Fields


        [SerializeField] private Boat.Boat boat;
        [Header("Water Progression")]
        [SerializeField] private ProgressBar waterProgressBar;
        [SerializeField, Range(1, 10)] private float slowRatio = 2f;
        [SerializeField, Range(0.1f, 10)] private float DamagePerSecond = 1f;
        private float ratio = 0;
        [SerializeField] private List<RepairHoleTask> holeTasks = new List<RepairHoleTask>();
        public int countHoleAppeared = 0;


        #endregion

        #region Properties

        public BoatStats BoatStats { get {  return boat.Stats; } }

        #endregion  

        #region Methods 

        #region Unity Life Cycle

        private void OnValidate()
        {
            boat = GetComponentInParent<Boat.Boat>();
        }

        private void Awake()
        {
            boat = GetComponentInParent<Boat.Boat>();
        }

        private void Start()
        {
            PickUpHoles();
            waterProgressBar.SetFixedProgress(BoatStats.BoatStatsData.WaterFlood / 100f);
            DisableAllHoles();
        }

        private void Update()
        {
            if (countHoleAppeared > 0)
            {
                BoatStats.BoatStatsData.WaterFlood += countHoleAppeared * Time.deltaTime * DamagePerSecond;

                if (BoatStats.BoatStatsData.HasSunk)
                {
                    BoatSinks();
                }
            }
            waterProgressBar.SetFixedProgress(BoatStats.BoatStatsData.WaterFlood / 100f);//TO CHANGE
        }

        #endregion

        #region Hole

        public void DisableAllHoles()
        {
            foreach (var holeTask in holeTasks)
            {
                holeTask.DisableHole();
            }
            countHoleAppeared = 0;
        }

        public void AddHole()
        {
            List<RepairHoleTask> available_holes = holeTasks.FindAll(hole => !hole.IsHoleMaxStep);
            if (available_holes.Count > 0)
            {
                int random_hole_id = Random.Range(0, available_holes.Count);
                available_holes[random_hole_id].ApplyDamage();
            }
        }


        public void EnableHole()
        {
            List<RepairHoleTask> available_hole = holeTasks.FindAll(hole => !hole.IsHoleAppeared);
            if (available_hole.Count > 0)
            {
                int random_hole_id = Random.Range(0, available_hole.Count);
                available_hole[random_hole_id].AppearHole();


                countHoleAppeared++;

                float ratio = (float)countHoleAppeared / holeTasks.Count / slowRatio;

                waterProgressBar.Speed = ratio;
            }

        }

        public void HoleRepaired()
        {
            countHoleAppeared--;

            ratio = (float)countHoleAppeared / holeTasks.Count / slowRatio;
            waterProgressBar.Speed = ratio;
            if (countHoleAppeared == 0)
            {
                RepairingDone();
            }
        }

        #region Editor Buttons

        [Button("Pick Up Holes")]
        public void PickUpHoles()
        {
            ClearHoles();
            holeTasks = GetComponentsInChildren<RepairHoleTask>().ToList();
        }

        [Button("Clear Holes")]
        public void ClearHoles()
        {
            holeTasks.Clear();
        }

        #endregion

        #endregion

        #region States

        public void BoatSinks()
        {
            FightManager.Instance.BoatSunk(boat);
            Debug.Log("BOAT HAS SANK");
        }

        public void RepairingDone()
        {
            Debug.Log("REPAIRING DONE");
        }

        #endregion

        #endregion
    }
}
