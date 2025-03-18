using Health;
using Managers;
using UnityEngine;

namespace Spawner_Legacy
{
    public class BoatSpawner : MonoBehaviour
    {
        #region Fields

        [SerializeField] private GameObject[] ShipPrefabs;

        #endregion

        #region Methods

        #region Unity Life Cycle

        private void Awake()
        {
            SpawnWaves();

        }


        #endregion

        public void SpawnWaves()
        {
            //permet de faire le random
            int randomShip = Random.Range(0, ShipPrefabs.Length);

            GameObject obj = Instantiate(ShipPrefabs[randomShip], transform.position, transform.rotation);
            //permet de le spawn comme enfant de l'objet
            GameObject parent = this.gameObject;
            obj.transform.SetParent(transform, true);
            // si le prefab est desactiver
            if (!obj.activeInHierarchy)
                obj.SetActive(true);
           /* obj.GetComponent<BoatHealth>().ScriptableBoat.Position = new Vector3(75, 50, 0);
            MinimapManager.Instance.EnemyShip = obj.GetComponent<BoatHealth>().ScriptableBoat;*/
        }

        #endregion
    }
}
