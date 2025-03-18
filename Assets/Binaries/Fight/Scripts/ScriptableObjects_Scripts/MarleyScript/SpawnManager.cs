using System.Collections;
using System.Collections.Generic;
using Health;
using MyNameSpace;
using Stat;
using UnityEngine;

namespace Spawner_Legacy
{
    public class SpawnManager : MonoBehaviour
    {
        [SerializeField] GameObject[] ShipPrefabs;
        [SerializeField] MinimapManager _minimapManager;

        // Start is called before the first frame update
        private void Awake()
        {
            SpawnWaves();
            
        }

        public void SpawnWaves()
        {
            //permet de faire le random
            int randomShip = Random.Range(0, ShipPrefabs.Length);

            GameObject obj = Instantiate(ShipPrefabs[randomShip], transform.position  ,transform.rotation);
            //permet de le spawn comme enfant de l'objet
            GameObject parent = this.gameObject;
            obj.transform.SetParent(transform,true);
            // si le prefab est desactiver
            if(!obj.activeInHierarchy) 
            obj.SetActive(true);
            /*obj.GetComponent<BoatHealth>().ScriptableBoat.Position = new Vector3(75,50,0);
            _minimapManager.EnemyShip = obj.GetComponent<BoatHealth>().ScriptableBoat;*/
        }
        
    }
}
