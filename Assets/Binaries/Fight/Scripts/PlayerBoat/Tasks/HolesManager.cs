using Attributes;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Tools;
using UI;
using UnityEngine;

namespace Managers
{
    public class HolesManager : MonoBehaviour
    {
        #region Fields

        [Header("Water Progression")]
        [SerializeField] private ProgressBar waterProgressBar;
        [SerializeField, Range(1, 10)] private float slowRatio = 2f;

        [SerializeField] private List<HoleTask> holeTasks = new List<HoleTask>();
        private int countHoleAppeared = 0;

        #endregion

        #region Methods

        #region Unity Life Cycle


        private void Start()
        {
            waterProgressBar.OnProgressCompleted.AddListener(BoatSinks);
            DisableAllHoles();
        }

        #endregion

        #region Editor

        [Button("Pick Up Holes")]
        public void PickUpHoles()
        {
            holeTasks = GetComponentsInChildren<HoleTask>().ToList<HoleTask>();
        }


        [Button("Clear Holes")]
        public void ClearHoles()
        {
            holeTasks.Clear();
        }

        #endregion

        #region Enable / Disable

        public void DisableAllHoles()
        {
            foreach (var holeTask in holeTasks)
            {
                holeTask.Disable();
            }
            countHoleAppeared = 0;
        }


        public void EnableHole()
        {
            List<HoleTask> available_hole  = holeTasks.FindAll(hole => !hole.IsHoleAppeared);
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

        #endregion

        #region Hole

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

        public void HoleRepaired()
        {
            countHoleAppeared--;

            waterProgressBar.Speed = (float)countHoleAppeared / holeTasks.Count / slowRatio;

            if (countHoleAppeared == 0)
            {
                RepairingDone();
            }
        }

        #endregion

        #region Action

        public void BoatSinks()
        {
            Debug.Log("BOAT HAS SANK");
        }

        public void RepairingDone()
        {
            Debug.Log("REPAIRING DONE");
            //waterProgressBar.StartProgress(0f);
        }

        #endregion

        #endregion
    }
}
