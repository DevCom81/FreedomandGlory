using Attributes;
using Health;
using MyNameSpace;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Tasks;
using Tools;
using UnityEngine;
using Weapons;

namespace Boat.Parts
{
    public class DamageZone : MonoBehaviour
    {
        #region Fields

        [Header("Settings")]
        //[SerializeField] UnityEvent _damageZoneEvent;
        [SerializeField] private bool isPlayer = false;

        [Header("List of tasks")]
        [SerializeField] private List<PutOutFireTask> fireTasks = new List<PutOutFireTask>();
        [SerializeField] private List<RepairHoleTask> holeTasks = new List<RepairHoleTask>();
        [SerializeField] private List<MastTask> mastTasks = new List<MastTask>();

        private BoatHealth boatHealthScript;
        private int touchCount = 0;  // Counter to keep track of the number of touches
        private BoxCollider boxCollider;

        [Header("Chances")]

        [SerializeField, UnityEngine.Range(1, 100)] private int fireChances = 2;
        [SerializeField, UnityEngine.Range(1, 100)] private int holeChances = 10;
        [SerializeField, UnityEngine.Range(1, 100)] private int damageMastChances = 10;

        #endregion

        #region Methods

        #region Unity Life Cycle

        private void Start()
        {
            boatHealthScript = gameObject.GetComponentInParent<BoatHealth>();
            boxCollider = GetComponent<BoxCollider>();
        }
        private void OnCollisionEnter(Collision collision)
        {
            BulletDirection bulletDirection = collision.collider.gameObject.GetComponent<BulletDirection>();
            if (bulletDirection != null)
            {
                touchCount++;  // Increment the counter each time the collider is touched
                if (isPlayer)
                {
                    if (Random.Range(0,100) < fireChances)
                        CreateFire();
                    if (Random.Range(0, 100) < holeChances)
                        CreateHole();
                    if (Random.Range(0, 100) < damageMastChances)
                        DamageMast();
                }
                float bullet = bulletDirection.Damage;
                boatHealthScript.TakeDamage(bullet);
                Destroy(collision.collider.gameObject);
            }
            else
            {
                Debug.LogWarning("BulletDirection component not found on the collided object.");
            }
        }

        private void OnValidate()
        {
            boxCollider = GetComponent<BoxCollider>();
        }

        #endregion

        #region Actions

        private void CreateFire()
        {
            List<PutOutFireTask> available_fires = fireTasks.FindAll(fire => !fire.IsOnFire);
            if (available_fires.Count > 0)
            {
                int random_hole_id = Random.Range(0, available_fires.Count);
                available_fires[random_hole_id].StartFire();
            }
            // You can invoke another event, trigger an animation, or call any other method here
        }

        private void CreateHole()
        {
            List<RepairHoleTask> available_holes = holeTasks.FindAll(hole => !hole.IsHoleMaxStep);
            if (available_holes.Count > 0)
            {
                int random_hole_id = Random.Range(0, available_holes.Count);
                available_holes[random_hole_id].ApplyDamage();
            }

        }

        private void DamageMast()
        {

        }

        #endregion

        #region Editor Methods

        [Button("Get All Tasks")]
        public void PickUpTasks()
        {
            ClearTasks();
            // Obtenir le centre et la taille du BoxCollider en world space
            Vector3 center = boxCollider.bounds.center;
            Vector3 size = boxCollider.bounds.extents;

            // Récupérer tous les colliders dans la box
            Collider[] colliders = Physics.OverlapBox(center, size, Quaternion.identity);
            foreach (var col in colliders)
            {
                RepairHoleTask hole_task = col.GetComponent<RepairHoleTask>();
                if (hole_task != null)
                {
                    if(!holeTasks.Contains(hole_task)) holeTasks.Add(hole_task);
                    continue;
                }

                PutOutFireTask fire_task = col.GetComponent<PutOutFireTask>();
                if (fire_task != null)
                {
                    if(!fireTasks.Contains(fire_task)) fireTasks.Add(fire_task);
                    continue;
                }
            }
        }

        [Button("Clear All Tasks")]
        public void ClearTasks()
        {
            holeTasks.Clear();
            fireTasks.Clear();
            mastTasks.Clear();
        }

        #endregion

        #endregion
    }
}
