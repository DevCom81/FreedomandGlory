using Attributes;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Tasks;
using Tools;
using UnityEngine;

namespace Tasks
{
    public class FireTaskManager : MonoBehaviour
    {
        #region Fields

        private float calculatedDamage = 0f;
       
        [SerializeField] private float propagationDistance = 2f;

        [SerializeField] private List<PutOutFireTask> fireTasks = new List<PutOutFireTask>();

        [SerializeField] private int maxPropagationPerFire = 1;

        #endregion

        #region Properties

        public float CalculatedDamage { get { return calculatedDamage; } set { calculatedDamage = value; } }

        #endregion

        #region Methods

        #region Unity Life Cycle

        private void Start()
        {
            if(fireTasks.Count == 0 ) fireTasks = GetComponentsInChildren<PutOutFireTask>().ToList();
            DisableFires();
        }

        private void Update()
        {
            if (calculatedDamage > 0f)
            {
                //boatHealth.TakeDamage(calculatedDamage * Time.deltaTime); //TODO 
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
            Debug.Log("Prop fire");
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
