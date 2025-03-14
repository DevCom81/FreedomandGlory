using System.Collections;
using UnityEngine;
using Weapons;
using Tools;
using UnityEngine.Events;
using Effects_Legacy;

namespace Managers
{
    public class CoroutinesStates : MonoBehaviour
    {
        #region Fields
        #endregion
        #region Coroutines

        // ------------------------------ FIRE ZONE SELECTION ------------------------
        public IEnumerator GetBulletInArmsCoroutines(Task task)
        {
            task.UpdateSelectionManager(true);
            yield return new WaitForSeconds(task.Timer);
            task.CrewMember.HasBulletInHands = true;
            task.TaskCompleted();
        }

        public IEnumerator ReloadingCoroutine(FireZoneSelection fireZoneSelection, Task task)
        {
            task.UpdateSelectionManager(true);
            yield return new WaitForSeconds(task.Timer);
            task.TaskCompleted();
            task.CrewMember.HasBulletInHands = false;
            fireZoneSelection.Isready = true;
            fireZoneSelection.ChangeCamera.OnClick(true);
        }

        public IEnumerator ShootCoroutine(FireZoneSelection fireZoneSelection, Transform aimCursor)
        {
            var waiter = new WaitForSeconds(fireZoneSelection.ShipStatScriptable.FireRate);

            while (true)
            {
                //Debug.Log("j'ai encore = " + fire.ShipStatScriptable.CurrentAmmos);
                //Debug.Log("j\'utilise max = " + fire.ShipStatScriptable.MaxFireAmmos);
                //Debug.Log("je stock = " + fire.ShipStatScriptable.AmmunitionStorage);

                // Calcul de la distance entre le canon et la cible
                float distance = Vector3.Distance(fireZoneSelection.Spawner.position, aimCursor.position);

                // Calcul de l'offset maximal en fonction de la distance et de la précision
                // Si Accuracy = 1.0 => (1 - Accuracy) = 0 => pas d'offset
                // Si Accuracy = 0.5 => (1 - 0.5) = 0.5 => offset plus important
                float maxOffset = distance * (1f - fireZoneSelection.Accuracy) * fireZoneSelection.OffsetModifier;
                Debug.Log($"Accuracy {fireZoneSelection.Accuracy}");
                for (int i = 0; i < fireZoneSelection.ShipStatScriptable.MaxFireAmmos; i++)
                {
                    // Application de l'offset en fonction du maxOffset
                    float randomY = Random.Range(-maxOffset, maxOffset);
                    float randomZ = Random.Range(-maxOffset, maxOffset);

                    // Création d'un vecteur 3 avec l'offset aléatoire
                    Vector3 offset = new Vector3(0f, randomY, randomZ);

                    // Instantiation de la balle avec offset
                    Instantiate(fireZoneSelection.BulletPrefab,
                                fireZoneSelection.Spawner.position + offset,
                                Quaternion.LookRotation(aimCursor.position - fireZoneSelection.Spawner.position))
                                .SetDirection(aimCursor);
                }

                // Utilisation d'une munition
                fireZoneSelection.UseAmmo();

                // Attendre avant de recommencer la boucle
                yield return waiter;
            }
        }

        public IEnumerator CannonCoroutine(BulletDirection bulletDirection, float time)
        {
            yield return new WaitForSeconds(time);
            bulletDirection.Damage = bulletDirection.InitDamage;
        }

        public IEnumerator ReturnPlayerCameraCoroutine(FireZoneSelection fireZoneSelection, Task task)
        {
            yield return new WaitForSeconds(task.ScriptableTasks.Timer);
            fireZoneSelection.ChangeCamera.OnClick(false);
        }
        //------------------------------ Enemy Fire ---------------------------

        public IEnumerator ShootEnemyRoutine(EnemyFire enemyFire)
        {
            while (true)
            {
                if (!enemyFire.IsReloading)
                {
                    // Random Player Damage Zones
                    if (enemyFire.DamageZones.Count > 0)
                    {
                        Transform targetZone = enemyFire.DamageZones[Random.Range(0, enemyFire.DamageZones.Count)].transform;

                        // CannonBall instantiate
                        Collider collider = targetZone.GetComponent<BoxCollider>();
                        if (collider is BoxCollider boxCollider)
                        {
                            // targetzone collier is BoxCollider
                            Vector3 size = boxCollider.size;
                            var targetHeight = size.y; // height (axe Y)
                            var targetWidth = size.z; // width (axe Z)
                            var targetDepth = size.x; // width (axe X)

                            for (int i = 0; i < enemyFire.NumberOfBullets; i++)
                            {
                                // Random targetZone Scale
                                float randomY = Random.Range(-(targetHeight + 1), targetHeight + 2);
                                float randomZ = Random.Range(-(targetWidth + 1), targetWidth + 2);
                                float randomX = Random.Range(-(targetDepth + 1), targetDepth + 2);

                                // New Offeset for Bullets instantiate
                                Vector3 offset = new Vector3(randomX, randomY, randomZ);

                                enemyFire.FireEvent.Invoke();

                                GameObject cannonBall = Instantiate(enemyFire.CannonBallPrefab, enemyFire.CannonMuzzle.position + offset, Quaternion.identity);
                                enemyFire.ShootCannonBall(cannonBall, targetZone.position);
                            }
                        }

                        // Wait before next Fire
                        float waitTime = Random.Range(
                            enemyFire.MinShootInterval, enemyFire.MaxShootInterval);
                        yield return new WaitForSeconds(waitTime);

                        // Reloading after some fire
                        enemyFire.IsReloading = true;
                        float ReloadTime = Random.Range(enemyFire.ReloadTimeMin, enemyFire.ReloadTimeMax);
                        yield return new WaitForSeconds(ReloadTime);
                        enemyFire.IsReloading = false;
                    }
                }      
            }
        }

        //------------------------------ Fire ---------------------------
        public IEnumerator FireCoroutine(UnityEvent stopFireEvent, Task task)
        {
            task.UpdateSelectionManager(true);
            yield return new WaitForSeconds(task.ScriptableTasks.Timer);
            task.TaskCompleted();
            stopFireEvent.Invoke();
        }

        //------------------------------ Hole ---------------------------

        public IEnumerator HoleCoroutine(UnityEvent repairHoleEvent, Task task)
        {
            task.UpdateSelectionManager(true);
            yield return new WaitForSeconds(task.ScriptableTasks.Timer);
            task.TaskCompleted();
            repairHoleEvent.Invoke();
        }

        //------------------------------ Hole ---------------------------

        public IEnumerator EmptyWaterCoroutine(UnityEvent emptyWaterEvent, Task task)
        {
            task.UpdateSelectionManager(true);
            yield return new WaitForSeconds(task.ScriptableTasks.Timer);
            task.TaskCompleted();
            emptyWaterEvent.Invoke();
        }

        //------------------------------ Victory ---------------------------
        public IEnumerator FireworksCoroutine(FireWorks fireworks)
        {
            float randomDelay = Random.Range(fireworks.MinTimer, fireworks.MaxTimer);
            // Boucle sur chaque GameObject de la liste "Fireworks"
            foreach (GameObject firework in fireworks.Fireworks)
            {
                // Activer le GameObject (cela déclenche l'effet visuel)
                firework.SetActive(true);

                float randomSet = Random.Range(5f, 8f);
                // Attendre 1.5 secondes pour que l'effet visuel se termine
                yield return new WaitForSeconds(randomSet);

                // Désactiver le GameObject
                firework.SetActive(false);
            }
            yield return new WaitForSeconds(randomDelay);
        }
        #endregion
    }
}