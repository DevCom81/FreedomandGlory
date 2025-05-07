using System.Collections;
using UnityEngine;

namespace Managers
{
    public class Calculating : MonoBehaviour
    {
        #region Fields

        [Header("COMPONENTS")]
        [SerializeField] private float coroutineTime;
        [SerializeField] private float xpMultiplier;
 
        private Coroutine coroutine;

        #endregion

        #region Properties

        #endregion

        #region Unity LifeCycle

        #endregion

        #region Methods

        public void DamageCalculating(string objectName, float xp)
        {
            switch (objectName)
            {
                case "Sidestarboard":
                    HandleCannonDamage(xp);
                    break;
                case "SidePort":
                    HandleCannonDamage(xp);
                    break;
                case "Reload":
                    HandleCannonReloading();
                    break;
                case "Mast":
                    HandleShipSpeed(xp);
                    break;
                case "WheelBar":
                    HandleShipNavigation(xp);
                    break;
                default:
                    HandleDefaultExperience(xp); // Passer uniquement l'XP ici
                    break;
            }
        }

        private void HandleCannonDamage(float xp)
        {
            // Your logic for Cannon damage to BulletDirection
        }

        private void HandleCannonReloading()
        {
            // Your logic for Cannon Reloading to 
            //Debug.Log("Set Cannon raloadind: " + 0);
        }

        private void HandleShipSpeed(float xp)
        {
            //// Improve the precision of the X or Z axis by 10%
            //GameObject tempDirectionObject = new GameObject("TempDirection");
            //tempDirectionObject.transform.position = bulletDirection.transform.position;
            ////tempDirectionObject.transform.rotation = bulletDirection.transform.rotation;

            //Vector3 newPosition = tempDirectionObject.transform.position + bulletDirection.transform.forward;
            //newPosition.x *= 1.1f; // Increase the X axis precision by 10%
            //tempDirectionObject.transform.position = newPosition;

            //bulletDirection.SetDirection(tempDirectionObject.transform);
            //Destroy(tempDirectionObject);
            //Debug.Log("Ship speed precision improved by 10% with XP: " + xp);
        }

        private void HandleShipNavigation(float xp)
        {
            //// Improve the precision of the Y axis by 10%
            //GameObject tempDirectionObject = new GameObject("TempDirection");
            //tempDirectionObject.transform.position = bulletDirection.transform.position;
            //tempDirectionObject.transform.rotation = bulletDirection.transform.rotation;

            //Vector3 newPosition = tempDirectionObject.transform.position + bulletDirection.transform.forward; 
            //newPosition.y *= 1.1f; // Increase the Y axis precision by 10%
            //tempDirectionObject.transform.position = newPosition;

            //bulletDirection.SetDirection(tempDirectionObject.transform);
            //Destroy(tempDirectionObject);
            //Debug.Log("Ship navigation precision improved by 10% with XP: " + xp);
        }

        private void HandleDefaultExperience(float xp)
        {
            

            float adjustedXP = Mathf.CeilToInt(xp * xpMultiplier); // Calculer l'XP ajust�e
            Debug.Log($"Default damage with XP: {adjustedXP}");
        }
        #endregion

        #region Coroutines


        #endregion
    }
}
