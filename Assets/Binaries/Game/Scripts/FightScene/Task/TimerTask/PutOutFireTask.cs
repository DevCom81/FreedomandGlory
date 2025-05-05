using Attributes;
using MyNameSpace;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.ProBuilder;

namespace Tasks
{
    public class PutOutFireTask : TimerTask
    {
        #region Fields

        private FireTaskManager fireManager;

        [SerializeField, Range(1f, 30f)] private float minimumCooldown = 15f;
        [SerializeField, Range(1f, 30f)] private float maximumCooldown = 30f;

        private float currentCooldown = 0f;
        private float endCooldown = 0f;
        private bool isOnFire = false;

        private int step = 0;
        [SerializeField] private int maxStep = 3;
        [SerializeField] private float defaultDamage = 2f;
        private float calculatedDamage = 0f;

        #endregion

        #region Properties


        public bool IsOnFire { get => isOnFire; set => isOnFire = value; }

        public float CalculatedDamage { get => calculatedDamage; }

        #endregion

        #region Methods

        #region Unity Life Cycle

        protected override void Start()
        {
            base.Start();
            fireManager = GetComponentInParent<FireTaskManager>();
            OnTaskCompleted.AddListener(StopFire);
        }

        private void Update()
        {
            if (IsOnFire)
            {
                //boatHealth.TakeDamage(5f * Time.deltaTime);

                currentCooldown += Time.deltaTime;
                // Propagate fire
                if (currentCooldown >= endCooldown)
                {
                    currentCooldown = 0f;

                    fireManager.PropagateFire(this);

                    if(step != maxStep) GrowFire();
                }
            }
        }

        #endregion

        #region State

        [Button("Start Fire")]
        public void StartFire()
        {
            gameObject.SetActive(true);
            IsOnFire = true;
            step++;
            currentCooldown = 0f;
            endCooldown = Random.Range(minimumCooldown, maximumCooldown);
        }


        [Button("Stop Fire")]
        private void StopFire()
        {
            currentCooldown = 0f;
            step = 0;
            isOnFire = false;
            gameObject.SetActive(false);
            crewMember.UseBucket();
        }

        private void GrowFire()
        {
            fireManager.CalculatedDamage -= calculatedDamage; // Remove Old Damage

            step++;

            step = Math.Clamp(step, 0, maxStep);

            calculatedDamage = defaultDamage * step;

            fireManager.CalculatedDamage += calculatedDamage; // Add New Damage


            // Change Size
        }

        #endregion

        protected override void CanPerformTask()
        {
            canPerformTask = crewMember.HasBucketInHands && crewMember.Bucket.IsFull;
        }

        #endregion
    }
}
