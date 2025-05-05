using Attributes;
using Boat;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Tasks
{
    public class FireTaskManager : MonoBehaviour
    {
        #region Fields
        [SerializeField] public BoatHealth boatHealth;
        [SerializeField] private List<PutOutFireTask> fireTasks = new List<PutOutFireTask>();
        [SerializeField] private float damagePerSecond = 1f;
        private float calculatedDamage = 0f;      
        [SerializeField] private float propagationDistance = 2f;
        [SerializeField] private int maxPropagationPerFire = 1;

        #endregion

        #region Properties

        public float CalculatedDamage { get { return calculatedDamage; } set { calculatedDamage = value; } }

        #endregion

        #region Methods

        #region Unity Life Cycle

        private void Start()
        {
            PickUpFires();
            DisableFires();
        }

        private void Update()
        {
            calculatedDamage = 0;
            foreach (PutOutFireTask fire in fireTasks)
            {
                if (fire.IsOnFire)
                    calculatedDamage += damagePerSecond * Time.deltaTime;
            }
            if (calculatedDamage > 0f)
            {
                boatHealth.TakeDamage(calculatedDamage);
            }
        }

        #endregion

        private void DisableFires()
        {
            foreach (var task in fireTasks)
            {
                task.gameObject.SetActive(false);
            }
        }

        private void EnableFires()
        {
            foreach (var task in fireTasks)
            {
                task.gameObject.SetActive(true);
            }
        }

        public void PropagateFire(PutOutFireTask _task)
        {
            int propagation_count = 0;
            foreach (var fire_task in fireTasks)
            {
                if (_task == fire_task || fire_task.IsOnFire) continue;

                if(Vector3.Distance(_task.transform.position, fire_task.transform.position) < propagationDistance)
                {
                    fire_task.StartFire();
                    propagation_count++;
                }

                if (propagation_count >= maxPropagationPerFire) break;
            }
        }


        #region Editor Buttons

        [Button("Pick Up Fires")]
        public void PickUpFires()
        {
            ClearHoles();
            fireTasks = GetComponentsInChildren<PutOutFireTask>().ToList();
        }

        [Button("Clear Fires")]
        public void ClearHoles()
        {
            fireTasks.Clear();
        }

        #endregion

        #endregion
    }
}
