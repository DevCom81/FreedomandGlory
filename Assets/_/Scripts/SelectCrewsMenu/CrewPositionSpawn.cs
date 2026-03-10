using UnityEngine;

public class CrewPositionSpawn : MonoBehaviour
{
    [SerializeField] private Transform spawnPoint;

    public GameObject Spawn(GameObject prefab)
    {
        if (prefab == null || spawnPoint == null) return null;

        return Instantiate(prefab, spawnPoint.position, spawnPoint.rotation, transform);
    }
}