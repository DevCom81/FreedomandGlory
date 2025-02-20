using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Tasks;
using UnityEngine;

namespace MyNameSpace
{
    public class FireTaskManager : MonoBehaviour
    {
        #region Fields

        private float calculatedDamage = 0f;
       
        [SerializeField] private float propagationDistance = 100f;

        private List<PutOutFireTask> fireTasks = new List<PutOutFireTask>();

        #endregion

        #region Properties

        public float CalculatedDamage { get { return calculatedDamage; } set { calculatedDamage = value; } }

        #endregion
        private void Start()
        {
            fireTasks = GetComponentsInChildren<PutOutFireTask>().ToList();
        }

        private void Update()
        {
            if (calculatedDamage > 0f)
            {
                //boatHealth.TakeDamage(calculatedDamage * Time.deltaTime); //TODO 
            }
        }

        public void PropagateFire(PutOutFireTask _task)
        {
            foreach (var fire_task in fireTasks)
            {
                if (_task == fire_task || fire_task.IsOnFire) continue;

                if(Vector3.Distance(_task.transform.position, fire_task.transform.position) < propagationDistance)
                {
                    fire_task.StartFire();
                }
            }
        }
    }
}
