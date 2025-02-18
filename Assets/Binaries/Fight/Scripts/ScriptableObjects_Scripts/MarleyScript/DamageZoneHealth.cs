using MyNameSpace;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using Tools;
using UnityEngine;
//using FlameSpread;
using Weapons;

namespace Health
{
    public class DamageZoneHealth : MonoBehaviour
    {
        #region Champs
        //INSPECTOR 
        [Header("Events")]
        //[SerializeField] UnityEvent _damageZoneEvent;
        [SerializeField] private bool _isPLayer;
        [SerializeField] private int _touchThreshold;  // The number of touches required to trigger the action

        [Header("List of tasks")]
        [SerializeField] private List<FireTask> _fireTasks;
        [SerializeField] private List<HoleTask> _holeTasks;
        [SerializeField] private List<MastTask> _mastTasks;
        //PRIVATE
        BoatHealth _boatHealthScript;
        System.Random _random = new System.Random();
        int _touchCount = 0;  // Counter to keep track of the number of touches

        [Header("Chances")]

        [SerializeField, UnityEngine.Range(1,100)] private int fireChances = 2;
        [SerializeField, UnityEngine.Range(1, 100)] private int holeChances = 10;
        [SerializeField, UnityEngine.Range(1, 100)] private int damageMastChances = 10;

        //PUBLIC
        #endregion
        //private void Reset()
        //{
        //    _touchThreshold = 4;
        //}
        private void Start()
        {
            _boatHealthScript = gameObject.GetComponentInParent<BoatHealth>();
        }
        private void OnCollisionEnter(Collision collision)
        {
            //_damageZoneEvent.Invoke();

            BulletDirection bulletDirection = collision.collider.gameObject.GetComponent<BulletDirection>();
            if (bulletDirection != null)
            {
                //_touchCount++;  // Increment the counter each time the collider is touched
                if (_isPLayer== true)
                {
                    if (_random.Next(100) < fireChances)
                        PerformActionOnThresholdExceeded();
                    if (_random.Next(100) < holeChances)
                        DamageHole();
                    if (_random.Next(100) < damageMastChances)
                        DamageMast();
                }
                float bullet = bulletDirection.Damage;
                _boatHealthScript.TakeDamage(bullet);
                Destroy(collision.collider.gameObject);
            }
            else
            {
                Debug.LogWarning("BulletDirection component not found on the collided object.");
            }

            /*if (_isPLayer== true)
            {
                // Check if the touch count exceeds the threshold
                if (_touchCount >= _touchThreshold)
                {
                    PerformActionOnThresholdExceeded();
                    _touchCount = 0;  // Reset the counter if you want to start counting again
                }
            } */
        }

        #region 

        private void PerformActionOnThresholdExceeded()
        {
            // Perform the desired action here
            IEnumerable<int> validTaskEnum = Enumerable
                .Range(0,_fireTasks.Count)
                .Where(i =>_fireTasks[i].gameObject.activeSelf == false);
            int[] validTask = validTaskEnum.ToArray();

            if (validTask.Count() > 0)
            {
                int i = validTask[_random.Next(validTask.Count())];
                _fireTasks[i].StartFire();
            }
            // You can invoke another event, trigger an animation, or call any other method here
        }

        private void DamageHole()
        {
            List<HoleTask> available_holes = _holeTasks.FindAll(hole => !hole.IsHoleMaxStep);
            if(available_holes.Count > 0)
            {
                int random_hole_id = Random.Range(0, available_holes.Count);
                available_holes[random_hole_id].ApplyDamage();
            }

        }

        private void DamageMast()
        {

        }

        #endregion
    }
}
