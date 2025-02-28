using System.Collections.Generic;
using Tools;
using UnityEngine;
using UI;
using System.Linq;
using Attributes;

namespace Tasks.Manager
{
    public class HoleTaskManager : MonoBehaviour
    {
        #region Fields

        [Header("Water Progression")]
        [SerializeField] private ProgressBar waterProgressBar;
        [SerializeField, Range(1, 10)] private float slowRatio = 2f;

        [SerializeField] private List<RepairHoleTask> holeTasks = new List<RepairHoleTask>();
        private int countHoleAppeared = 0;

        #endregion

        #region Methods 

        #region Unity Life Cycle

        private void Start()
        {
            holeTasks = GetComponentsInChildren<RepairHoleTask>().ToList();
            waterProgressBar.OnProgressCompleted.AddListener(BoatSinks);
            DisableAllHoles();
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
            if (countHoleAppeared == 0)
            {
                waterProgressBar.StartProgress();
            }
            countHoleAppeared++;

            float ratio = (float)countHoleAppeared / holeTasks.Count / slowRatio;
            Debug.Log($"Ratio : {ratio}");

            waterProgressBar.Speed = ratio;
        }


        public void EnableHole()
        {
            List<RepairHoleTask> available_hole = holeTasks.FindAll(hole => !hole.IsHoleAppeared);
            if (available_hole.Count > 0)
            {
                int random_hole_id = Random.Range(0, available_hole.Count);
                available_hole[random_hole_id].AppearHole();

                if (countHoleAppeared == 0)
                {
                    waterProgressBar.StartProgress();
                }

                countHoleAppeared++;

                float ratio = (float)countHoleAppeared / holeTasks.Count / slowRatio;
                Debug.Log($"Ratio : {ratio}");

                waterProgressBar.Speed = ratio;
            }

        }

        public void HoleRepaired()
        {
            countHoleAppeared--;

            waterProgressBar.Speed = (float)countHoleAppeared / holeTasks.Count / slowRatio;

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
